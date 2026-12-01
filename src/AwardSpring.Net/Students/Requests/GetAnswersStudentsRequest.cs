using AwardSpring.Net.Core;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record GetAnswersStudentsRequest
{
    [JsonIgnore]
    public required string Id { get; set; }

    [JsonIgnore]
    public required string Q { get; set; }

    [JsonIgnore]
    public string? AwardCycleId { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
