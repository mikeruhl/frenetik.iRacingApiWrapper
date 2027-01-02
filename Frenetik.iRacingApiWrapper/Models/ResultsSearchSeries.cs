namespace Frenetik.iRacingApiWrapper.Models;

/// <summary>
/// ResultsSearchSeries
/// </summary>
public class ResultsSearchSeries : IChunkInfo<ResultsSearchSeriesChunkInfoData>
{
    /// <summary>
    /// Type
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Data
    /// </summary>
    [JsonPropertyName("data")]
    public ResultsSearchSeriesData Data { get; set; } = new ResultsSearchSeriesData();

    /// <summary>
    /// Chunk info
    /// </summary>
    public ChunkInfo ChunkInfo => Data.ChunkInfo;
}

/// <summary>
/// ResultsSearchSeriesData
/// </summary>
public class ResultsSearchSeriesData
{
    /// <summary>
    /// Success
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Chunk Info
    /// </summary>
    [JsonPropertyName("chunk_info")]
    public ChunkInfo ChunkInfo { get; set; } = new ChunkInfo();

    /// <summary>
    /// Params
    /// </summary>
    [JsonPropertyName("params")]
    public ResultsSearchSeriesDataParameters Parameters { get; set; } = new ResultsSearchSeriesDataParameters();
}

/// <summary>
/// ResultsSearchSeriesDataParameters
/// </summary>
public class ResultsSearchSeriesDataParameters
{
    /// <summary>
    /// Category Ids
    /// </summary>
    [JsonPropertyName("category_ids")]
    public List<int> CategoryIds { get; set; } = new List<int>();

    /// <summary>
    /// Season Year
    /// </summary>
    [JsonPropertyName("season_year")]
    public int SeasonYear { get; set; }

    /// <summary>
    /// Season Quarter
    /// </summary>
    [JsonPropertyName("season_quarter")]
    public int SeasonQuarter { get; set; }

    /// <summary>
    /// Official Only
    /// </summary>
    [JsonPropertyName("official_only")]
    public bool OfficialOnly { get; set; }

    /// <summary>
    /// Event Types
    /// </summary>
    [JsonPropertyName("event_types")]
    public List<int> EventTypes { get; set; } = new List<int>();

    /// <summary>
    /// Customer Id
    /// </summary>
    [JsonPropertyName("cust_id")]
    public int CustId { get; set; }

    /// <summary>
    /// Team Id
    /// </summary>
    [JsonPropertyName("team_id")]
    public int TeamId { get; set; }

    /// <summary>
    /// Start Range Begin
    /// </summary>
    [JsonPropertyName("start_range_begin")]
    public string StartRangeBegin { get; set; } = string.Empty;

    /// <summary>
    /// Start Range End
    /// </summary>
    [JsonPropertyName("start_range_end")]
    public string StartRangeEnd { get; set; } = string.Empty;

    /// <summary>
    /// Series Id
    /// </summary>
    [JsonPropertyName("series_id")]
    public int SeriesId { get; set; }

    /// <summary>
    /// Race Week Num
    /// </summary>
    [JsonPropertyName("race_week_num")]
    public int RaceWeekNum { get; set; }

    /// <summary>
    /// Season License Groups
    /// </summary>
    [JsonPropertyName("season_license_groups")]
    public List<int> SeasonLicenseGroups { get; set; } = new List<int>();

    /// <summary>
    /// Finish Range Begin. Only returned when used as a filter.
    /// </summary>
    [JsonPropertyName("finish_range_begin")]
    public string? FinishRangeBegin { get; set; }

    /// <summary>
    /// Finish Range End. Only returned when used as a filter.
    /// </summary>
    [JsonPropertyName("finish_range_end")]
    public string? FinishRangeEnd { get; set; }
}
/// <summary>
/// ResultsSearchSeriesChunkInfoData
/// </summary>
public class ResultsSearchSeriesChunkInfoData
{
    /// <summary>
    /// Session Id
    /// </summary>
    [JsonPropertyName("session_id")]
    public int SessionId { get; set; }

    /// <summary>
    /// Subsession Id
    /// </summary>
    [JsonPropertyName("subsession_id")]
    public int SubsessionId { get; set; }

    /// <summary>
    /// Start Time
    /// </summary>
    [JsonPropertyName("start_time")]
    public string StartTime { get; set; } = string.Empty;

    /// <summary>
    /// End Time
    /// </summary>
    [JsonPropertyName("end_time")]
    public string EndTime { get; set; } = string.Empty;

    /// <summary>
    /// License Category Id
    /// </summary>
    [JsonPropertyName("license_category_id")]
    public int LicenseCategoryId { get; set; }

    /// <summary>
    /// License Category
    /// </summary>
    [JsonPropertyName("license_category")]
    public string LicenseCategory { get; set; } = string.Empty;

    /// <summary>
    /// Num Drivers
    /// </summary>
    [JsonPropertyName("num_drivers")]
    public int NumDrivers { get; set; }

    /// <summary>
    /// Num Cautions
    /// </summary>
    [JsonPropertyName("num_cautions")]
    public int NumCautions { get; set; }

    /// <summary>
    /// Num Caution Laps
    /// </summary>
    [JsonPropertyName("num_caution_laps")]
    public int NumCautionLaps { get; set; }

    /// <summary>
    /// Num Lead Changes
    /// </summary>
    [JsonPropertyName("num_lead_changes")]
    public int NumLeadChanges { get; set; }

    /// <summary>
    /// Event Laps Complete
    /// </summary>
    [JsonPropertyName("event_laps_complete")]
    public int EventLapsComplete { get; set; }

    /// <summary>
    /// Driver Changes
    /// </summary>
    [JsonPropertyName("driver_changes")]
    public bool DriverChanges { get; set; }

    /// <summary>
    /// Winner Group Id
    /// </summary>
    [JsonPropertyName("winner_group_id")]
    public int WinnerGroupId { get; set; }

    /// <summary>
    /// Winner Name
    /// </summary>
    [JsonPropertyName("winner_name")]
    public string WinnerName { get; set; } = string.Empty;

    /// <summary>
    /// Winner Ai
    /// </summary>
    [JsonPropertyName("winner_ai")]
    public bool WinnerAi { get; set; }

    /// <summary>
    /// Track
    /// </summary>
    [JsonPropertyName("track")]
    public Track Track { get; set; } = new Track();

    /// <summary>
    /// Official Session
    /// </summary>
    [JsonPropertyName("official_session")]
    public bool OfficialSession { get; set; }

    /// <summary>
    /// Season Id
    /// </summary>
    [JsonPropertyName("season_id")]
    public int SeasonId { get; set; }

    /// <summary>
    /// Season Year
    /// </summary>
    [JsonPropertyName("season_year")]
    public int SeasonYear { get; set; }

    /// <summary>
    /// Season Quarter
    /// </summary>
    [JsonPropertyName("season_quarter")]
    public int SeasonQuarter { get; set; }

    /// <summary>
    /// Event Type
    /// </summary>
    [JsonPropertyName("event_type")]
    public int EventType { get; set; }

    /// <summary>
    /// Event Type Name
    /// </summary>
    [JsonPropertyName("event_type_name")]
    public string EventTypeName { get; set; } = string.Empty;

    /// <summary>
    /// Series Id
    /// </summary>
    [JsonPropertyName("series_id")]
    public int SeriesId { get; set; }

    /// <summary>
    /// Series Name
    /// </summary>
    [JsonPropertyName("series_name")]
    public string SeriesName { get; set; } = string.Empty;

    /// <summary>
    /// Series Short Name
    /// </summary>
    [JsonPropertyName("series_short_name")]
    public string SeriesShortName { get; set; } = string.Empty;

    /// <summary>
    /// Race Week Num
    /// </summary>
    [JsonPropertyName("race_week_num")]
    public int RaceWeekNum { get; set; }

    /// <summary>
    /// Event Strength Of Field
    /// </summary>
    [JsonPropertyName("event_strength_of_field")]
    public int EventStrengthOfField { get; set; }

    /// <summary>
    /// Event Average Lap
    /// </summary>
    [JsonPropertyName("event_average_lap")]
    public int EventAverageLap { get; set; }

    /// <summary>
    /// Event Best Lap Time
    /// </summary>
    [JsonPropertyName("event_best_lap_time")]
    public int EventBestLapTime { get; set; }

    /// <summary>
    /// Customer Id of the driver searched for. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("cust_id")]
    public int? CustId { get; set; }

    /// <summary>
    /// Overall starting position, 0 = 1st. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("starting_position")]
    public int? StartingPosition { get; set; }

    /// <summary>
    /// In-class starting position, 0 = 1st. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("starting_position_in_class")]
    public int? StartingPositionInClass { get; set; }

    /// <summary>
    /// Overall finish position, 0 = 1st. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("finish_position")]
    public int? FinishPosition { get; set; }

    /// <summary>
    /// In-class finish position, 0 = 1st. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("finish_position_in_class")]
    public int? FinishPositionInClass { get; set; }

    /// <summary>
    /// Laps completed by the driver. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("laps_complete")]
    public int? LapsComplete { get; set; }

    /// <summary>
    /// Laps led by the driver. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("laps_led")]
    public int? LapsLed { get; set; }

    /// <summary>
    /// Incident points of the driver. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("incidents")]
    public int? Incidents { get; set; }

    /// <summary>
    /// Car Id. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_id")]
    public int? CarId { get; set; }

    /// <summary>
    /// Car Name. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_name")]
    public string? CarName { get; set; }

    /// <summary>
    /// Car Name Abbreviated. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_name_abbreviated")]
    public string? CarNameAbbreviated { get; set; }

    /// <summary>
    /// Car Class Id. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_class_id")]
    public int? CarClassId { get; set; }

    /// <summary>
    /// Car Class Name. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_class_name")]
    public string? CarClassName { get; set; }

    /// <summary>
    /// Car Class Short Name. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("car_class_short_name")]
    public string? CarClassShortName { get; set; }

    /// <summary>
    /// Championship points, can be -1. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("champ_points")]
    public int? ChampPoints { get; set; }

    /// <summary>
    /// Drop Race. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("drop_race")]
    public bool? DropRace { get; set; }

    /// <summary>
    /// Season License Group. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("season_license_group")]
    public int? SeasonLicenseGroup { get; set; }

    /// <summary>
    /// Season License Group Name. Only returned when searching by customer id.
    /// </summary>
    [JsonPropertyName("season_license_group_name")]
    public string? SeasonLicenseGroupName { get; set; }
}

