using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One of the institution's gift custom fields, with this gift's or pledge's answer.
/// </summary>
[Serializable]
public record GiftCustomFieldAnswerV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The field's name. Fields are identified by name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The kind of answer the field takes: `text`, `number`, `date`, `single_select`,
    /// `multiple_select`, or `other` for a kind the settings screen no longer offers.
    /// </summary>
    [JsonPropertyName("kind")]
    public string? Kind { get; set; }

    /// <summary>
    /// The answer to a field that is not a `single_select` or `multiple_select`, or `null` when there is
    /// no answer or the field takes choices. A date answer is written `yyyy-MM-dd`. Several answers to one field
    /// are joined with a comma and a space.
    /// </summary>
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    /// <summary>
    /// The chosen options of a `single_select` or `multiple_select` field, in the order the field lists them.
    /// Empty when none is chosen or the field does not take choices.
    /// </summary>
    [JsonPropertyName("selected")]
    public IEnumerable<string>? Selected { get; set; }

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
