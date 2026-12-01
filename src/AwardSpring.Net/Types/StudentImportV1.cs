using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// One student import the institution started through the API. Carries `"object": "student_import"`.
/// It is the body of the `202` that accepts a file and of every read of the import.
/// </summary>
[Serializable]
public record StudentImportV1 : IJsonOnDeserialized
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
    /// The import's stored ID. Use it to read the import and to list its problems.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// `queued` (waiting to start), `running`, `finished` or `failed`. A `failed` import
    ///             stopped as a whole, and `failure_reason` says why. A `finished` import can still have rows that
    ///             did not import; list them with `GET /api/v1/student-import-problems`.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    /// <summary>
    /// When the import was accepted, as UTC epoch seconds.
    /// </summary>
    [JsonPropertyName("started_at")]
    public int? StartedAt { get; set; }

    /// <summary>
    /// When the import finished or failed, as UTC epoch seconds. Null while it is queued or running.
    /// </summary>
    [JsonPropertyName("finished_at")]
    public int? FinishedAt { get; set; }

    /// <summary>
    /// How many seconds to wait before reading the import again. Present while the import is `queued` or
    /// `running`; null once it has finished or failed.
    /// </summary>
    [JsonPropertyName("suggested_wait_seconds")]
    public int? SuggestedWaitSeconds { get; set; }

    /// <summary>
    /// Students added. While the import runs this is the count so far, as the Import page shows it.
    /// </summary>
    [JsonPropertyName("created")]
    public int? Created { get; set; }

    /// <summary>
    /// Students updated.
    /// </summary>
    [JsonPropertyName("updated")]
    public int? Updated { get; set; }

    /// <summary>
    /// Rows that did not import, for any reason. It is the sum of `email_conflicts`, `other` and `missing_answer_choices` while the import runs.
    /// </summary>
    [JsonPropertyName("did_not_import")]
    public int? DidNotImport { get; set; }

    /// <summary>
    /// Rows whose email belongs to an existing account that has no student ID.
    /// </summary>
    [JsonPropertyName("email_conflicts")]
    public int? EmailConflicts { get; set; }

    /// <summary>
    /// Rows that did not import for any reason other than an email conflict or a missing answer choice.
    /// </summary>
    [JsonPropertyName("other")]
    public int? Other { get; set; }

    /// <summary>
    /// Rows that did not import because an answer is not one of its question's choices.
    /// </summary>
    [JsonPropertyName("missing_answer_choices")]
    public int? MissingAnswerChoices { get; set; }

    /// <summary>
    /// Rows that did not import because they matched an archived account. A part of `other`.
    /// </summary>
    [JsonPropertyName("archived_matches")]
    public int? ArchivedMatches { get; set; }

    /// <summary>
    /// Rows that added the Student role to an existing account.
    /// </summary>
    [JsonPropertyName("student_roles_added")]
    public int? StudentRolesAdded { get; set; }

    /// <summary>
    /// Rows that matched a merged account and updated the account it was merged into.
    /// </summary>
    [JsonPropertyName("followed_merges")]
    public int? FollowedMerges { get; set; }

    /// <summary>
    /// True when the rows that did not import were counted but their details have since been removed, because a
    /// newer import started (only the latest import keeps its problem rows). When true, an empty or short list from
    /// `GET /api/v1/student-import-problems` for this import does not mean there were no problems: read the
    /// counts above instead. False otherwise, including while the import is queued or running.
    /// </summary>
    [JsonPropertyName("details_cleared")]
    public bool? DetailsCleared { get; set; }

    /// <summary>
    /// Why a `failed` import failed, in words written for the institution's administrator. Null otherwise.
    /// </summary>
    [JsonPropertyName("failure_reason")]
    public string? FailureReason { get; set; }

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
