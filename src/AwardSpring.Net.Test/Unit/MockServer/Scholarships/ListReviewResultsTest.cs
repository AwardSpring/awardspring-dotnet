using AwardSpring.Net;
using AwardSpring.Net.Test.Unit.MockServer;
using AwardSpring.Net.Test.Utils;
using NUnit.Framework;

namespace AwardSpring.Net.Test.Unit.MockServer.Scholarships;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListReviewResultsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "url": "url",
              "has_more": true,
              "next_cursor": "next_cursor",
              "previous_cursor": "previous_cursor",
              "total_count": 1,
              "complete_up_to": 1,
              "data": [
                {
                  "scholarship_id": "scholarship_id",
                  "scholarship_name": "scholarship_name",
                  "application_status": "application_status",
                  "score": 1,
                  "panel2_score": 1,
                  "reviews_completed": 1,
                  "reviews_assigned": 1,
                  "panel2_reviews_completed": 1,
                  "panel2_reviews_assigned": 1
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/v1/scholarships/scholarshipId/review-results")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Scholarships.ListReviewResultsAsync(
            new ListReviewResultsScholarshipsRequest { ScholarshipId = "scholarshipId" }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
