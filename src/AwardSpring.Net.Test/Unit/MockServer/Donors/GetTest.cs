using AwardSpring.Net;
using AwardSpring.Net.Test.Unit.MockServer;
using AwardSpring.Net.Test.Utils;
using NUnit.Framework;

namespace AwardSpring.Net.Test.Unit.MockServer.Donors;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "quick_stats": {
                "lifetime_total": 1.1,
                "lifetime_gift_count": 1,
                "year_total": 1.1,
                "year_gift_count": 1,
                "fiscal_year_total": 1.1,
                "fiscal_year_gift_count": 1,
                "last_gift": 1.1,
                "last_gift_date": 1,
                "include_soft_credits": true,
                "soft_credit_total": 1.1,
                "soft_credit_count": 1
              },
              "tags": [
                "tags"
              ],
              "custom_fields": [
                {
                  "value": "value",
                  "selected": [
                    "selected"
                  ],
                  "name": "name",
                  "kind": "text",
                  "choices": [
                    "choices"
                  ]
                }
              ],
              "email_opt_outs": [
                "email_opt_outs"
              ],
              "additional_emails": [
                {
                  "email": "email",
                  "type": "type"
                }
              ],
              "relationships": [
                {
                  "donor_id": "donor_id",
                  "name": "name",
                  "type": "type"
                }
              ],
              "id": "id",
              "first_name": "first_name",
              "last_name": "last_name",
              "email": "email",
              "phone": "phone",
              "external_id": "external_id",
              "role": "Individual",
              "archived": true,
              "date_of_birth": 1,
              "birth_month": "birth_month",
              "birth_day": 1,
              "birth_year": 1,
              "address1": "address1",
              "address2": "address2",
              "city": "city",
              "state": "state",
              "county": "county",
              "zip_code": "zip_code",
              "country": 1,
              "job_title": "job_title",
              "work_email": "work_email",
              "work_phone": "work_phone",
              "company_name": "company_name",
              "organization_name": "organization_name",
              "public_organization_name": "public_organization_name",
              "make_profile_private": true,
              "public_first_name": "public_first_name",
              "public_last_name": "public_last_name",
              "website": "website",
              "facebook_url": "facebook_url",
              "twitter_url": "twitter_url",
              "linked_in_url": "linked_in_url",
              "photo_url": "photo_url",
              "description": "description",
              "notes": "notes",
              "include_soft_credits": true,
              "level": "Annual",
              "giving_status": "Recurring",
              "last_changed_at": 1
            }
            """;

        Server
            .Given(
                WireMock.RequestBuilders.Request.Create().WithPath("/api/v1/donors/id").UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Donors.GetAsync(new GetDonorsRequest { Id = "id" });
        JsonAssert.AreEqual(response, mockResponse);
    }
}
