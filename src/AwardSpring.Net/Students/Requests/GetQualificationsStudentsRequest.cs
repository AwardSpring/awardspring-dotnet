using AwardSpring.Net.Core;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record GetQualificationsStudentsRequest
{
    [JsonIgnore]
    public required string Id { get; set; }

    [JsonIgnore]
    public string? AwardCycleId { get; set; }

    [JsonIgnore]
    public string? Verdict { get; set; }

    [JsonIgnore]
    public string? ScholarshipId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
