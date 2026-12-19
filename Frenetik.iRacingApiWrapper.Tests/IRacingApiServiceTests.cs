using System.IO.Pipelines;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Frenetik.iRacingApiWrapper.Config;
using Frenetik.iRacingApiWrapper.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;

namespace Frenetik.iRacingApiWrapper.Tests;

public class IRacingApiServiceTests
{
    private readonly Mock<ILogger<IRacingApiService>> _loggerMock;
    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly HttpClient _httpClient;

    public IRacingApiServiceTests()
    {
        _loggerMock = new Mock<ILogger<IRacingApiService>>();
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_httpMessageHandlerMock.Object)
        {
            BaseAddress = new Uri("https://members-ng.iracing.com")
        };

        _httpClientFactoryMock = new Mock<IHttpClientFactory>();
        _httpClientFactoryMock
            .Setup(f => f.CreateClient(IRacingApiService.HttpClientName))
            .Returns(_httpClient);
    }

    [Theory]
    [InlineData("{\"error\":\"Site Maintenance\",\"message\":\"Service is in maintenance.\",\"note\":\"Try later.\"}", true, "Service is in maintenance.", "Try later.")]
    [InlineData("{\"error\":\"Other\",\"message\":\"Down.\"}", false, "Down.", null)]
    public async Task ServiceUnavailable_ThrowsServiceUnavailableException(string body, bool isMaintenance, string message, string? note)
    {
        var settings = Options.Create(new IRacingDataSettings
        {
            RetryPolicy = new RetryPolicySettings { ServerErrorRetryCount = 0 }
        });
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent(body)
                };
                response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(120));
                return response;
            });

        var getMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var task = (Task<Stream>)getMethod!.Invoke(service, new object[] { "https://members-ng.iracing.com/data/test" })!;

        var ex = await Assert.ThrowsAsync<ServiceUnavailableException>(() => task);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ex.ResultCode);
        Assert.Equal(isMaintenance, ex.IsMaintenance);
        Assert.Equal(message, ex.Message);
        Assert.Equal(note, ex.Note);
        Assert.Equal(TimeSpan.FromSeconds(120), ex.RetryAfter);
    }

    [Fact]
    public async Task ServiceUnavailable_WithFutureRetryAfterDate_ExposesRemainingDelay()
    {
        var ex = await GetServiceUnavailableException(new StringContent("{}"),
            new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddMinutes(10)));

        Assert.NotNull(ex.RetryAfter);
        Assert.InRange(ex.RetryAfter.Value, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
    }

    [Fact]
    public async Task ServiceUnavailable_WithPastRetryAfterDate_ClampsRetryAfterToZero()
    {
        var ex = await GetServiceUnavailableException(new StringContent("{}"),
            new RetryConditionHeaderValue(DateTimeOffset.UtcNow.AddMinutes(-10)));

        Assert.Equal(TimeSpan.Zero, ex.RetryAfter);
    }

    [Fact]
    public async Task ServiceUnavailable_WithoutRetryAfterHeader_HasNullRetryAfter()
    {
        var ex = await GetServiceUnavailableException(new StringContent("{}"), retryAfter: null);

        Assert.Null(ex.RetryAfter);
    }

    [Fact]
    public async Task ServiceUnavailable_WithStreamedNonJsonBody_IncludesBodyInMessage()
    {
        const string html = "<html>down</html>";
        var pipe = new Pipe();
        await pipe.Writer.WriteAsync(Encoding.UTF8.GetBytes(html));
        await pipe.Writer.CompleteAsync();

        var ex = await GetServiceUnavailableException(new StreamContent(pipe.Reader.AsStream()), retryAfter: null);

        Assert.Contains(html, ex.Message);
        Assert.False(ex.IsMaintenance);
        Assert.Null(ex.Note);
    }

    private async Task<ServiceUnavailableException> GetServiceUnavailableException(HttpContent content, RetryConditionHeaderValue? retryAfter)
    {
        var settings = Options.Create(new IRacingDataSettings
        {
            RetryPolicy = new RetryPolicySettings { ServerErrorRetryCount = 0 }
        });
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = content };
        response.Headers.RetryAfter = retryAfter;

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var getMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var task = (Task<Stream>)getMethod!.Invoke(service, new object[] { "https://members-ng.iracing.com/data/test" })!;

        return await Assert.ThrowsAsync<ServiceUnavailableException>(() => task);
    }

    [Fact]
    public async Task NotFound_ThrowsErrorResponseExceptionWithNote()
    {
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("{\"error\":\"Not Found\",\"message\":\"Missing.\",\"note\":\"n\"}")
            });

        var getMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var task = (Task<Stream>)getMethod!.Invoke(service, new object[] { "https://members-ng.iracing.com/data/test" })!;

        var ex = await Assert.ThrowsAsync<ErrorResponseException>(() => task);
        Assert.IsNotType<ServiceUnavailableException>(ex);
        Assert.Equal("n", ex.Note);
    }

    [Fact]
    public async Task GetAssets_RespectsMaxParallelAssetRequests()
    {
        // Arrange
        const int maxParallel = 3;
        const int totalAssets = 10;
        var settings = Options.Create(new IRacingDataSettings
        {
            MaxParallelAssetRequests = maxParallel
        });

        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        // Track concurrent requests
        var currentConcurrent = 0;
        var maxConcurrent = 0;
        var lockObject = new object();

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Returns(async (HttpRequestMessage request, CancellationToken token) =>
            {
                // Increment concurrent counter
                lock (lockObject)
                {
                    currentConcurrent++;
                    if (currentConcurrent > maxConcurrent)
                    {
                        maxConcurrent = currentConcurrent;
                    }
                }

                // Simulate some work
                await Task.Delay(50, token);

                // Return a successful response with mock data
                var responseContent = JsonSerializer.Serialize(new TestAssetResponse { Id = 1, Name = "Test" });
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(responseContent)
                };

                // Decrement concurrent counter
                lock (lockObject)
                {
                    currentConcurrent--;
                }

                return response;
            });

        // Create a list of asset URLs to fetch
        var assets = Enumerable.Range(1, totalAssets).Select(i => $"asset{i}.json").ToList();

        // Act
        // Using reflection to call the private generic GetAssets<T> method
        var getAssetsMethod = typeof(IRacingApiService).GetMethod("GetAssets",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var genericMethod = getAssetsMethod!.MakeGenericMethod(typeof(TestAssetResponse));

        var task = (Task<List<TestAssetResponse>>)genericMethod.Invoke(
            service,
            new object[] { "https://example.com/assets", assets })!;

        var results = await task;

        // Assert
        Assert.Equal(totalAssets, results.Count);
        Assert.True(maxConcurrent <= maxParallel,
            $"Expected max concurrent requests to be <= {maxParallel}, but was {maxConcurrent}");
    }

    [Fact]
    public async Task GetAssets_WithEmptyList_ReturnsEmptyList()
    {
        // Arrange
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        // Act
        var getAssetsMethod = typeof(IRacingApiService).GetMethod("GetAssets",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var genericMethod = getAssetsMethod!.MakeGenericMethod(typeof(TestAssetResponse));

        var task = (Task<List<TestAssetResponse>>)genericMethod.Invoke(
            service,
            new object[] { "https://example.com/assets", new List<string>() })!;

        var results = await task;

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task GetAssets_WithCustomMaxParallel_RespectsLimit()
    {
        // Arrange
        const int maxParallel = 5;
        const int totalAssets = 20;
        var settings = Options.Create(new IRacingDataSettings
        {
            MaxParallelAssetRequests = maxParallel
        });

        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        var currentConcurrent = 0;
        var maxConcurrent = 0;
        var lockObject = new object();

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Returns(async (HttpRequestMessage request, CancellationToken token) =>
            {
                lock (lockObject)
                {
                    currentConcurrent++;
                    maxConcurrent = Math.Max(maxConcurrent, currentConcurrent);
                }

                await Task.Delay(30, token);

                var responseContent = JsonSerializer.Serialize(new TestAssetResponse { Id = 1, Name = "Test" });
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(responseContent)
                };

                lock (lockObject)
                {
                    currentConcurrent--;
                }

                return response;
            });

        var assets = Enumerable.Range(1, totalAssets).Select(i => $"asset{i}.json").ToList();

        // Act
        var getAssetsMethod = typeof(IRacingApiService).GetMethod("GetAssets",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var genericMethod = getAssetsMethod!.MakeGenericMethod(typeof(TestAssetResponse));

        var task = (Task<List<TestAssetResponse>>)genericMethod.Invoke(
            service,
            new object[] { "https://example.com/assets", assets })!;

        var results = await task;

        // Assert
        Assert.Equal(totalAssets, results.Count);
        Assert.True(maxConcurrent <= maxParallel,
            $"Expected max concurrent requests to be <= {maxParallel}, but was {maxConcurrent}");
        // Also verify we actually hit some concurrency (not just serial execution)
        Assert.True(maxConcurrent > 1, "Expected some concurrent execution");
    }

    [Fact]
    public async Task GetStreamFromApi_ReturnsCsvStream()
    {
        // Arrange
        var csvData = "header1,header2\nvalue1,value2";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csvData)
            });

        // Act
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object[] { "https://members-ng.iracing.com/data/stats/test" })!;

        await using var stream = await task;

        // Assert
        Assert.NotNull(stream);
        Assert.True(stream.CanRead);
        Assert.False(stream.CanSeek);
        Assert.False(stream.CanWrite);

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        Assert.Equal(csvData, content);
    }

    [Fact]
    public async Task GetStreamFromApi_UsesResponseHeadersRead()
    {
        // Arrange
        var csvData = "id,name\n1,test";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csvData)
            });

        // Act
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object[] { "https://members-ng.iracing.com/data/stats/test" })!;

        await using var stream = await task;

        // Assert - Verify stream is returned without full buffering
        // The stream should be readable immediately without waiting for full response
        Assert.NotNull(stream);
        Assert.IsType<HttpResponseStream>(stream);
    }

    [Fact]
    public async Task GetStreamFromApi_StreamDisposal_DisposesHttpResponseMessage()
    {
        // Arrange
        var csvData = "col1,col2\ndata1,data2";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csvData)
            });

        // Act
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object[] { "https://members-ng.iracing.com/data/stats/test" })!;

        var stream = await task;

        // Read some data to verify stream works
        using var reader = new StreamReader(stream);
        var line = await reader.ReadLineAsync();
        Assert.Equal("col1,col2", line);

        // Dispose the stream (which should dispose the HttpResponseMessage)
        await stream.DisposeAsync();

        // Assert - Stream should not be readable after disposal
        Assert.False(stream.CanRead);
    }

    [Fact]
    public async Task GetDriverStatsByCategoryOval_ReturnsStream()
    {
        // Arrange
        var csvData = "driver_id,category,stats\n123,oval,test_data";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        // Mock the link retrieval and then the CSV content
        var setupCount = 0;
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(() =>
            {
                setupCount++;
                if (setupCount == 1)
                {
                    // First call returns the link
                    var linkResponse = JsonSerializer.Serialize(new { link = "https://example.com/data.csv" });
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(linkResponse)
                    };
                }
                else
                {
                    // Second call returns the CSV data
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(csvData)
                    };
                }
            });

        // Act
        await using var stream = await service.GetDriverStatsByCategoryOval();

        // Assert
        Assert.NotNull(stream);
        Assert.False(stream.CanSeek);

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        Assert.Equal(csvData, content);
    }

    [Fact]
    public async Task GetStreamFromResources_WithFollowLinkFalse_ReturnsCsvStreamDirectly()
    {
        // Arrange
        var csvData = "header1,header2\ndata1,data2";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csvData)
            });

        // Act - Use reflection to test the private method with followLink = false
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromResources",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object?[] { "/test/path", false, null })!;

        await using var stream = await task;

        // Assert
        Assert.NotNull(stream);
        Assert.False(stream.CanSeek);

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        Assert.Equal(csvData, content);
    }

    [Fact]
    public async Task GetStreamFromResources_WithFollowLinkTrue_RetrievesLinkThenCsv()
    {
        // Arrange
        var csvData = "col1,col2\nval1,val2";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        var requestCount = 0;
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(() =>
            {
                requestCount++;
                if (requestCount == 1)
                {
                    // First request returns the resource link
                    var linkResponse = JsonSerializer.Serialize(new { link = "https://example.com/actual-data.csv" });
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(linkResponse)
                    };
                }
                else
                {
                    // Second request returns the actual CSV data
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(csvData)
                    };
                }
            });

        // Act - Use reflection to test the private method with followLink = true
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromResources",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object?[] { "/test/path", true, null })!;

        await using var stream = await task;

        // Assert
        Assert.NotNull(stream);
        Assert.False(stream.CanSeek);

        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        Assert.Equal(csvData, content);
        Assert.Equal(2, requestCount); // Verify both requests were made
    }

    [Fact]
    public async Task GetStreamFromApi_LargeCsvData_StreamsWithoutBuffering()
    {
        // Arrange
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        // Create large CSV data (simulate a large response)
        var largeData = new System.Text.StringBuilder();
        largeData.AppendLine("id,name,value");
        for (int i = 0; i < 10000; i++)
        {
            largeData.AppendLine($"{i},item{i},value{i}");
        }
        var csvData = largeData.ToString();

        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csvData)
            });

        // Act
        var getStreamMethod = typeof(IRacingApiService).GetMethod("GetStreamFromApi",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var task = (Task<Stream>)getStreamMethod!.Invoke(
            service,
            new object[] { "https://members-ng.iracing.com/data/stats/test" })!;

        await using var stream = await task;

        // Assert - Read line by line to verify streaming works
        using var reader = new StreamReader(stream);
        var header = await reader.ReadLineAsync();
        Assert.Equal("id,name,value", header);

        var lineCount = 0;
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            lineCount++;
        }

        Assert.Equal(10000, lineCount);
    }

    [Fact]
    public async Task GetRawApiResponse_WithFollowLinkFalse_ReturnsRawBodyDirectly()
    {
        // Arrange
        const string rawBody = "{\"cust_id\":123,\"display_name\":\"Test Driver\"}";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        HttpRequestMessage? capturedRequest = null;
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(rawBody)
            });

        // Act
        var result = await service.GetRawApiResponse("/member/info");

        // Assert
        Assert.Equal(rawBody, result);
        Assert.NotNull(capturedRequest);
        Assert.Equal("https://members-ng.iracing.com/data/member/info", capturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetRawApiResponse_BuildsUrlWithDataPrefixAndQueryParameters()
    {
        // Arrange
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        HttpRequestMessage? capturedRequest = null;
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            });

        var parameters = new List<KeyValuePair<string, string>>
        {
            new("cust_id", "123"),
            new("include_licenses", "true"),
        };

        // Act
        await service.GetRawApiResponse("/member/get", false, parameters);

        // Assert - path gets the "/data" prefix exactly once, and query parameters are appended
        Assert.NotNull(capturedRequest);
        Assert.Equal(
            "https://members-ng.iracing.com/data/member/get?cust_id=123&include_licenses=true",
            capturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetRawApiResponse_WithFollowLinkTrue_MakesTwoRequestsAndReturnsFinalBody()
    {
        // Arrange
        const string finalBody = "{\"actual\":\"data\"}";
        var settings = Options.Create(new IRacingDataSettings());
        var service = new IRacingApiService(_httpClientFactoryMock.Object, settings, _loggerMock.Object);

        var requestCount = 0;
        var capturedRequests = new List<HttpRequestMessage>();
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequests.Add(req))
            .ReturnsAsync(() =>
            {
                requestCount++;
                if (requestCount == 1)
                {
                    var linkResponse = JsonSerializer.Serialize(new { link = "https://example.com/actual-data.json" });
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(linkResponse)
                    };
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(finalBody)
                };
            });

        // Act
        var result = await service.GetRawApiResponse("/test/path", true);

        // Assert
        Assert.Equal(finalBody, result);
        Assert.Equal(2, capturedRequests.Count);
        Assert.Equal("https://members-ng.iracing.com/data/test/path", capturedRequests[0].RequestUri!.ToString());
        Assert.Equal("https://example.com/actual-data.json", capturedRequests[1].RequestUri!.ToString());
    }

    private class TestAssetResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
