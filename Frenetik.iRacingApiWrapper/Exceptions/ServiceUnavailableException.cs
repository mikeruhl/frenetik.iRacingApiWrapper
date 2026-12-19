using System.Net;

namespace Frenetik.iRacingApiWrapper.Exceptions;

/// <summary>
/// Exception thrown when the iRacing API returns 503 Service Unavailable.
/// </summary>
public class ServiceUnavailableException : ErrorResponseException
{
    private const string MaintenanceError = "Site Maintenance";

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class.
    /// </summary>
    /// <param name="error">The error code or type from the API response</param>
    /// <param name="message">The error message describing what went wrong</param>
    /// <param name="note">The additional note from the API response, if any</param>
    /// <param name="retryAfter">The delay requested by the Retry-After header, if any</param>
    public ServiceUnavailableException(string error, string message, string? note = null, TimeSpan? retryAfter = null)
        : base(HttpStatusCode.ServiceUnavailable, error, message, note)
    {
        RetryAfter = retryAfter;
    }

    /// <summary>
    /// Gets a value indicating whether iRacing reported the outage as site maintenance.
    /// </summary>
    public bool IsMaintenance => string.Equals(Error, MaintenanceError, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the delay requested by the Retry-After header, if one was sent.
    /// </summary>
    public TimeSpan? RetryAfter { get; }
}
