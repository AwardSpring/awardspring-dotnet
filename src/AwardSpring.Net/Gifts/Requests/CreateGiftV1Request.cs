using AwardSpring.Net.Core;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

[Serializable]
public record CreateGiftV1Request
{
    /// <summary>
    /// The stored ID of the donor (or donor organization) the gift is attributed to. Required.
    /// </summary>
    [JsonPropertyName("donor_id")]
    public string? DonorId { get; set; }

    /// <summary>
    /// `gift` or `pledge`. Defaults to `gift` when omitted. Soft credits are only
    ///             honored on gifts.
    /// </summary>
    [JsonPropertyName("type")]
    public CreateGiftV1RequestType? Type { get; set; }

    /// <summary>
    /// Gift instrument — one of `Cash`, `Check`, `CreditOrDebit`, `BankTransfer`,
    /// `StockOrProperty`, `InKind`, `PayrollDeduction`, `Online`, `Other`.
    /// Optional; defaults to `None`. Ignored for pledges.
    /// </summary>
    [JsonPropertyName("gift_type")]
    public CreateGiftV1RequestGiftType? GiftType { get; set; }

    /// <summary>
    /// Monetary amount. Required for both gifts and pledges and must be greater than zero;
    /// a zero amount is allowed only when GiftType is `InKind`.
    /// </summary>
    [JsonPropertyName("amount")]
    public double? Amount { get; set; }

    /// <summary>
    /// Short human-readable title. Required, non-whitespace.
    /// </summary>
    [JsonPropertyName("subject")]
    public string? Subject { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// ISO 8601 date the gift/pledge occurred (e.g. `"2026-04-03"` or `"2026-04-03T10:00:00Z"`).
    /// Required. A time with a zone (`Z` or an offset such as `-05:00`) is that exact moment; a date or time without a zone is the institution's own clock. Persisted in UTC. When the gift is read back, its date is the institution's own clock time (see the gift's `date` field), not a true UTC moment.
    /// </summary>
    [JsonPropertyName("gift_date")]
    public string? GiftDate { get; set; }

    /// <summary>
    /// Fund the gift is directed toward. When the tenant has Funds Management enabled, except at an
    /// institution using Fund Management, the value must match an existing fund's identifier; otherwise
    /// it is stored as a free-form label. At an institution using Fund Management, a name no fund carries
    /// creates that fund as Active when this is a gift that is not in-kind, because the gift is its
    /// first deposit. For a pledge or an in-kind gift the new fund is a Draft instead, for its owner
    /// to finish setting up. A Closed fund returns a
    /// `validation_failed` error.
    /// At an institution using Fund Management, if another request is creating the same fund at that moment and this one cannot wait for it, the answer is `409 fund_busy`; send the request again.
    /// </summary>
    [JsonPropertyName("fund_id")]
    public string? FundId { get; set; }

    /// <summary>
    /// The stored ID of a campaign at this institution to attribute the gift to. Optional.
    /// </summary>
    [JsonPropertyName("campaign_id")]
    public string? CampaignId { get; set; }

    /// <summary>
    /// Only meaningful for pledges — marks the pledge fulfilled. Ignored for gifts.
    /// </summary>
    [JsonPropertyName("is_completed")]
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// The stored ID of the officer the record is assigned to. Must be a person at this institution when
    /// supplied.
    /// </summary>
    [JsonPropertyName("assigned_to_user_id")]
    public string? AssignedToUserId { get; set; }

    /// <summary>
    /// Up to three soft-credit recipients. Honored on gifts only; ignored for pledges.
    /// </summary>
    [JsonPropertyName("soft_credits")]
    public IEnumerable<SoftCreditV1Input>? SoftCredits { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
