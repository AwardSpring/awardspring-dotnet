using AwardSpring.Net;
using AwardSpring.Net.Test.Unit.MockServer;
using AwardSpring.Net.Test.Utils;
using NUnit.Framework;

namespace AwardSpring.Net.Test.Unit.MockServer.StudentImports;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "id": "id",
              "status": "status",
              "started_at": 1,
              "finished_at": 1,
              "suggested_wait_seconds": 1,
              "created": 1,
              "updated": 1,
              "did_not_import": 1,
              "email_conflicts": 1,
              "other": 1,
              "missing_answer_choices": 1,
              "archived_matches": 1,
              "student_roles_added": 1,
              "followed_merges": 1,
              "details_cleared": true,
              "failure_reason": "failure_reason"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/v1/student-imports/importId")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.StudentImports.GetAsync(
            new GetStudentImportsRequest { ImportId = "importId" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
