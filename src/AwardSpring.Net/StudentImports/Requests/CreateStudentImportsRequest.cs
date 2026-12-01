using AwardSpring.Net.Core;

namespace AwardSpring.Net;

[Serializable]
public record CreateStudentImportsRequest
{
    public FileParameter? File { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
