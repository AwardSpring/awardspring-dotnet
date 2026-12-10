using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// A fund as it appears in the `GET /api/v1/funds` list. Carries `"object": "fund"`.
/// </summary>
[Serializable]
public record FundListItemV1 : IJsonOnDeserialized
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
    /// The fund's stored ID. Example: `"7HQ2KW9XR"`. Send it back exactly as you received it.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The fund's name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Deprecated: read `name` instead. This field holds the fund's name, the same value as
    /// `name`, and keeps holding it until it is removed 90 days after the release that
    /// introduced `name`.
    /// </summary>
    [JsonPropertyName("fund_id")]
    public string? FundId { get; set; }

    /// <summary>
    /// The money left in the fund, in dollars, rounded to two decimal places: every deposit and gift into it, less
    /// every disbursement and every award payment already made from it, over the fund's whole history. An award
    /// decided but not yet paid is not taken off.
    /// `0` when the fund has had no money in or out. Example: `1500.25`. Empty for a signed-in person
    /// without the Funds permission.
    /// </summary>
    [JsonPropertyName("remaining_balance")]
    public double? RemainingBalance { get; set; }

    [JsonPropertyName("fund_type")]
    public string? FundType { get; set; }

    [JsonPropertyName("is_endowed")]
    public bool? IsEndowed { get; set; }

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
