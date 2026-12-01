using AwardSpring.Net.Core;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record ListReviewResultsScholarshipsRequest
{
    /// <summary>
    /// The scholarship's stored ID.
    /// </summary>
    [JsonIgnore]
    public required string ScholarshipId { get; set; }

    /// <summary>
    /// How many top applicants to list (`?limit=`). Defaults to 25 and is capped at 100.
    /// </summary>
    [JsonIgnore]
    public int? Limit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
