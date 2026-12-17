using AwardSpring.Net;
using AwardSpring.Net.Test.Unit.MockServer;
using AwardSpring.Net.Test.Utils;
using NUnit.Framework;

namespace AwardSpring.Net.Test.Unit.MockServer.Gifts;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "id": "id",
              "donor_id": "donor_id",
              "donor_name": "donor_name",
              "type": "type",
              "gift_type": "gift_type",
              "amount": 1.1,
              "subject": "subject",
              "description": "description",
              "fund_id": "fund_id",
              "campaign_id": "campaign_id",
              "campaign_name": "campaign_name",
              "is_completed": true,
              "gift_acknowledgement_sent": true,
              "date": 1,
              "soft_credits": [
                {
                  "name": "name",
                  "user_id": "user_id"
                }
              ],
              "last_changed_at": 1,
              "custom_fields": [
                {
                  "name": "name",
                  "kind": "kind",
                  "value": "value",
                  "selected": [
                    "selected"
                  ]
                }
              ],
              "deleted": true,
              "removed_at": 1
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/api/v1/gifts/id")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Gifts.UpdateAsync(new UpdateGiftV1Request { Id = "id" });
        JsonAssert.AreEqual(response, mockResponse);
    }
}
