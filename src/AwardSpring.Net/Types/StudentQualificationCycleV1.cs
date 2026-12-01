using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One award cycle's qualification results for one student.
/// </summary>
[Serializable]
public record StudentQualificationCycleV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The award cycle's stored ID.
    /// </summary>
    [JsonPropertyName("award_cycle_id")]
    public string? AwardCycleId { get; set; }

    /// <summary>
    /// The award cycle's name.
    /// </summary>
    [JsonPropertyName("award_cycle_name")]
    public string? AwardCycleName { get; set; }

    /// <summary>
    /// One result per scholarship in the cycle that the caller can see.
    /// </summary>
    [JsonPropertyName("scholarships")]
    public IEnumerable<ScholarshipQualificationV1>? Scholarships { get; set; }

    /// <summary>
    /// How many scholarships in the cycle were left out because they are outside the caller's departments.
    /// </summary>
    [JsonPropertyName("scholarships_left_out")]
    public int? ScholarshipsLeftOut { get; set; }

    /// <summary>
    /// The student's answers to the questions whose wording matched the question asked for. Filled only when the assistant asks about specific questions; always null on `GET /api/v1/students/{id}/qualifications`, which takes no question wording. `GET /api/v1/students/{id}/answers` is how to read answers.
    /// </summary>
    [JsonPropertyName("answers")]
    public IEnumerable<StudentAnswerV1>? Answers { get; set; }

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
