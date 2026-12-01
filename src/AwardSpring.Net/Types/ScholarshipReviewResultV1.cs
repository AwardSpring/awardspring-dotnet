using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One applicant's review result for a scholarship, as the Award & Deny grid shows it. Carries
/// `"object": "scholarship_review_result"`.
/// </summary>
[Serializable]
public record ScholarshipReviewResultV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Stripe-style resource discriminator. Stable, snake_case string naming the resource type.
    /// Serialized first so it reads as the leading field of every V1 resource body.
    /// </summary>
    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("object")]
    public string? Object { get; set; }

    /// <summary>
    /// The stored ID of the scholarship.
    /// </summary>
    [JsonPropertyName("scholarship_id")]
    public string? ScholarshipId { get; set; }

    [JsonPropertyName("scholarship_name")]
    public string? ScholarshipName { get; set; }

    [JsonPropertyName("applicant")]
    public ReviewerAssignmentPersonV1? Applicant { get; set; }

    /// <summary>
    /// The application status: `applied`, `awarded` or `denied`.
    /// </summary>
    [JsonPropertyName("application_status")]
    public string? ApplicationStatus { get; set; }

    /// <summary>
    /// The score the grid shows. Null when the applicant has no score yet, never a number standing for that.
    /// </summary>
    [JsonPropertyName("score")]
    public int? Score { get; set; }

    /// <summary>
    /// The panel 2 score, only on a scholarship whose review group has two panels. Null when none yet.
    /// </summary>
    [JsonPropertyName("panel2_score")]
    public int? Panel2Score { get; set; }

    [JsonPropertyName("reviews_completed")]
    public int? ReviewsCompleted { get; set; }

    [JsonPropertyName("reviews_assigned")]
    public int? ReviewsAssigned { get; set; }

    /// <summary>
    /// Finished reviews on panel 2. Null unless the review group has two panels.
    /// </summary>
    [JsonPropertyName("panel2_reviews_completed")]
    public int? Panel2ReviewsCompleted { get; set; }

    /// <summary>
    /// Assigned reviews on panel 2. Null unless the review group has two panels.
    /// </summary>
    [JsonPropertyName("panel2_reviews_assigned")]
    public int? Panel2ReviewsAssigned { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
