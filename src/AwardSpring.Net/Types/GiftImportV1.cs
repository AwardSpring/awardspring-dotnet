using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One gift import that created gifts at the institution. Only imports run after gifts began recording the import that
/// created them are listed; an older import created gifts that carry no link to it and never appears. An import that is
/// still running is listed once it finishes.
/// </summary>
[Serializable]
public record GiftImportV1 : IJsonOnDeserialized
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
    /// The import's stored ID. Pass it as `import_id` where a tool takes one.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// When the import was run, in UTC epoch seconds.
    /// </summary>
    [JsonPropertyName("created_at")]
    public int? CreatedAt { get; set; }

    /// <summary>
    /// The name of the person who ran the import, or `AwardSpring staff` when AwardSpring staff ran it for the school. `null` when that person is no longer on file.
    /// </summary>
    [JsonPropertyName("ran_by_name")]
    public string? RanByName { get; set; }

    /// <summary>
    /// How many gifts (not pledges) the import created and that still exist.
    /// </summary>
    [JsonPropertyName("gifts_created")]
    public int? GiftsCreated { get; set; }

    /// <summary>
    /// How many of those gifts already count as acknowledged: the gift or another line of the same payment has an acknowledgement sent or recorded. A resend is the one case that sends to exactly these; without resend_acknowledged they are skipped.
    /// </summary>
    [JsonPropertyName("gifts_acknowledged")]
    public int? GiftsAcknowledged { get; set; }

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
