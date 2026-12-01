using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// Whether one student qualifies for one scholarship, as saved by the last matching run.
/// </summary>
[Serializable]
public record ScholarshipQualificationV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The scholarship's stored ID.
    /// </summary>
    [JsonPropertyName("scholarship_id")]
    public string? ScholarshipId { get; set; }

    /// <summary>
    /// The scholarship's name.
    /// </summary>
    [JsonPropertyName("scholarship_name")]
    public string? ScholarshipName { get; set; }

    [JsonPropertyName("verdict")]
    public QualificationVerdictV1? Verdict { get; set; }

    /// <summary>
    /// The qualifications the student misses today. Empty unless the verdict is not_qualified.
    /// </summary>
    [JsonPropertyName("missed_rules")]
    public IEnumerable<MissedRuleV1>? MissedRules { get; set; }

    /// <summary>
    /// A plain-language explanation when the rules alone do not explain the verdict, otherwise null.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; set; }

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
