using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// How far each reviewer of one review group has got. Carries `"object": "review_progress"`.
/// </summary>
[Serializable]
public record ReviewProgressV1 : IJsonOnDeserialized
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
    /// The stored ID of the review group.
    /// </summary>
    [JsonPropertyName("review_group_id")]
    public string? ReviewGroupId { get; set; }

    [JsonPropertyName("review_group_name")]
    public string? ReviewGroupName { get; set; }

    [JsonPropertyName("award_cycle_id")]
    public string? AwardCycleId { get; set; }

    [JsonPropertyName("award_cycle_name")]
    public string? AwardCycleName { get; set; }

    /// <summary>
    /// True when the group reviews in two panels, numbered 1 and 2.
    /// </summary>
    [JsonPropertyName("has_two_panels")]
    public bool? HasTwoPanels { get; set; }

    /// <summary>
    /// Finished reviews across the reviewers listed.
    /// </summary>
    [JsonPropertyName("reviews_completed")]
    public int? ReviewsCompleted { get; set; }

    /// <summary>
    /// Assigned reviews across the reviewers listed.
    /// </summary>
    [JsonPropertyName("reviews_assigned")]
    public int? ReviewsAssigned { get; set; }

    /// <summary>
    /// One entry per reviewer per panel, by panel then name.
    /// </summary>
    [JsonPropertyName("reviewers")]
    public IEnumerable<ReviewProgressReviewerV1>? Reviewers { get; set; }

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
