using AwardSpring.Net.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace AwardSpring.Net;

/// <summary>
/// A link from this donor to another donor, as the donor's page lists it on this donor's side.
/// </summary>
[Serializable]
public record DonorRelationshipV1 : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The other donor's id.
    /// </summary>
    [JsonPropertyName("donor_id")]
    public string? DonorId { get; set; }

    /// <summary>
    /// The other donor's name: the organization's name for an organization, otherwise first and last name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the other donor is to this donor, such as Spouse, Employer or Board Member. Pat's link to Acme Corp
    /// reads Employer, and Acme Corp's link to Pat reads Employee. Other is listed only on the donor it was added to.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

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
