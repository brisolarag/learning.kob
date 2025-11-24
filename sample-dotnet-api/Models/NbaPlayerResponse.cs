using System.Text.Json.Serialization;

namespace sample_dotnet_api.Models;
public class NbaPlayerResponse
{

    [JsonPropertyName("errors")]
    public List<object>? Errors { get; set; }

    [JsonPropertyName("results")]
    public int Results { get; set; }

    [JsonPropertyName("response")]
    public List<NbaPlayer>? Response { get; set; }
}

public class NbaPlayer {
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("firstname")]
    public string? Firstname { get; set; }

    [JsonPropertyName("lastname")]
    public string? Lastname { get; set; }

    [JsonPropertyName("height")]
    public Height? Height { get; set; }

    [JsonPropertyName("weight")]
    public Weight? Weight { get; set; }

    [JsonPropertyName("college")]
    public string? College { get; set; }

    [JsonPropertyName("leagues")]
    public Dictionary<string, LeagueInfo>? Leagues { get; set; }
}


public class Height
{
    [JsonPropertyName("feets")]
    public string? Feets { get; set; }

    [JsonPropertyName("inches")]
    public string? Inches { get; set; }

    [JsonPropertyName("meters")]
    public string? Meters { get; set; }
}

public class Weight
{
    [JsonPropertyName("pounds")]
    public string? Pounds { get; set; }

    [JsonPropertyName("kilograms")]
    public string? Kilograms { get; set; }
}

public class LeagueInfo
{
    [JsonPropertyName("jersey")]
    public int? Jersey { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; }

    [JsonPropertyName("pos")]
    public string? Pos { get; set; }
}