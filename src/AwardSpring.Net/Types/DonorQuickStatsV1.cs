using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record DonorQuickStatsV1 : IJsonOnDeserialized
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

    [JsonPropertyName("lifetime_total")]
    public double? LifetimeTotal { get; set; }

    [JsonPropertyName("lifetime_gift_count")]
    public int? LifetimeGiftCount { get; set; }

    /// <summary>
    /// The donor's giving from January 1 of the current calendar year. For the school's fiscal year, read `fiscal_year_total`.
    /// </summary>
    [JsonPropertyName("year_total")]
    public double? YearTotal { get; set; }

    /// <summary>
    /// The number of gifts since January 1 of the current calendar year. For the school's fiscal year, read `fiscal_year_gift_count`.
    /// </summary>
    [JsonPropertyName("year_gift_count")]
    public int? YearGiftCount { get; set; }

    /// <summary>
    /// The donor's giving in the school's current fiscal year, in the school's time zone. The fiscal year starts on the date set in the school's
    /// impact timeline settings, July 1 when none is set, and a gift on that first day counts in the new year. Refunded and reversed gifts are left out.
    /// </summary>
    [JsonPropertyName("fiscal_year_total")]
    public double? FiscalYearTotal { get; set; }

    /// <summary>
    /// The number of gifts in the school's current fiscal year, counted on the same basis as `fiscal_year_total`. Refunded and reversed gifts are not counted.
    /// </summary>
    [JsonPropertyName("fiscal_year_gift_count")]
    public int? FiscalYearGiftCount { get; set; }

    [JsonPropertyName("last_gift")]
    public double? LastGift { get; set; }

    /// <summary>
    /// When the donor's most recent gift was made, as the institution's own wall-clock time sent as epoch seconds, the same as a gift's `date`.
    /// The number is not a true UTC moment: read it as UTC and show it as is; do not convert it to the viewer's time zone.
    /// </summary>
    [JsonPropertyName("last_gift_date")]
    public int? LastGiftDate { get; set; }

    [JsonPropertyName("include_soft_credits")]
    public bool? IncludeSoftCredits { get; set; }

    /// <summary>
    /// What the gifts other donors made that credit this donor add up to, less anything refunded. Separate from
    /// `lifetime_total`, which takes in soft credits only when `include_soft_credits` is on.
    /// </summary>
    [JsonPropertyName("soft_credit_total")]
    public double? SoftCreditTotal { get; set; }

    /// <summary>
    /// The number of gifts other donors made that credit this donor, refunded ones included.
    /// </summary>
    [JsonPropertyName("soft_credit_count")]
    public int? SoftCreditCount { get; set; }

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
