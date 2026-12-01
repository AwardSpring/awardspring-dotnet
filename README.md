# Awardspring C# Library

[![fern shield](https://img.shields.io/badge/%F0%9F%8C%BF-Built%20with%20Fern-brightgreen)](https://buildwithfern.com?utm_source=github&utm_medium=github&utm_campaign=readme&utm_source=https%3A%2F%2Fgithub.com%2FAwardSpring%2Fawardspring-dotnet)
[![nuget shield](https://img.shields.io/nuget/v/AwardSpring.Net)](https://nuget.org/packages/AwardSpring.Net)

The Awardspring C# library provides convenient access to the Awardspring APIs from C#.

## Table of Contents

- [Documentation](#documentation)
- [Requirements](#requirements)
- [Installation](#installation)
- [Reference](#reference)
- [Usage](#usage)
- [Environments](#environments)
- [Exception Handling](#exception-handling)
- [Pagination](#pagination)
- [Advanced](#advanced)
  - [Retries](#retries)
  - [Timeouts](#timeouts)
  - [Raw Response](#raw-response)
  - [Additional Headers](#additional-headers)
  - [Additional Query Parameters](#additional-query-parameters)
  - [Additional Body Properties](#additional-body-properties)
  - [Forward Compatible Enums](#forward-compatible-enums)
- [Contributing](#contributing)

## Documentation

API reference documentation is available [here](https://docs.awardspring.com).

## Requirements

This SDK requires:

## Installation

```sh
dotnet add package AwardSpring.Net
```

## Reference

A full reference for this library is available [here](https://github.com/AwardSpring/awardspring-dotnet/blob/HEAD/./reference.md).

## Usage

Instantiate and use the client with the following:

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Donors.ListAsync(new ListDonorsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Donors.GetAsync(new GetDonorsRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.DonorActivities.ListAsync(new ListDonorActivitiesRequest { DonorId = "donorId" });

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.DonorActivities.GetAsync(
    new GetDonorActivitiesRequest { DonorId = "donorId", ActivityId = "activityId" }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Gifts.ListAsync(new ListGiftsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Gifts.GetAsync(new GetGiftsRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.GiftImports.ListAsync(new ListGiftImportsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Scholarships.ListAsync(new ListScholarshipsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Scholarships.GetAsync(new GetScholarshipsRequest { ScholarshipId = "scholarshipId" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Scholarships.ListAvailableDollarsAsync(
    new ListAvailableDollarsScholarshipsRequest { AwardCycleId = "award_cycle_id" }
);

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Scholarships.GetAvailableDollarsAsync(
    new GetAvailableDollarsScholarshipsRequest
    {
        ScholarshipId = "scholarshipId",
        AwardCycleId = "award_cycle_id",
    }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Scholarships.ListAwardedStudentsAsync(
    new ListAwardedStudentsScholarshipsRequest { AwardCycleId = "award_cycle_id" }
);

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Scholarships.ListReviewResultsAsync(
    new ListReviewResultsScholarshipsRequest { ScholarshipId = "scholarshipId" }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Scholarships.GetQualifiedStudentsAsync(
    new GetQualifiedStudentsScholarshipsRequest { ScholarshipId = "scholarshipId" }
);

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Students.ListAsync(new ListStudentsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Students.GetAsync(new GetStudentsRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Students.GetQualificationsAsync(new GetQualificationsStudentsRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Students.GetAnswersAsync(new GetAnswersStudentsRequest { Id = "id", Q = "q" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.StudentImports.GetAsync(new GetStudentImportsRequest { ImportId = "importId" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.StudentImports.ListProblemsAsync(new ListProblemsStudentImportsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Applications.ListAsync(new ListApplicationsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Awards.ListAsync(new ListAwardsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Funds.ListAsync(new ListFundsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Campaigns.ListAsync(new ListCampaignsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.AwardCycles.ListAsync(new ListAwardCyclesRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.AwardCycles.GetCurrentAsync();
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.AwardCycles.GetAvailableDollarsSummaryAsync(
    new GetAvailableDollarsSummaryAwardCyclesRequest { AwardCycleId = "awardCycleId" }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.PaymentSchedules.ListAsync(new ListPaymentSchedulesRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.People.ListAsync(new ListPeopleRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Departments.ListAsync(new ListDepartmentsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.ReviewGroups.ListAsync(
    new ListReviewGroupsRequest { AwardCycleId = "award_cycle_id" }
);

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.ReviewerAssignments.ListAsync(new ListReviewerAssignmentsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.ReviewerAssignments.GetJobAsync(
    new GetJobReviewerAssignmentsRequest { JobId = "job_id" }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.ReviewerAssignments.ListJobRowsAsync(new ListJobRowsReviewerAssignmentsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.ReviewerAssignments.ListProgressAsync(new ListProgressReviewerAssignmentsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Donors.CreateAsync(new CreateDonorV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Donors.UpdateAsync(new UpdateDonorV1Request { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Donors.UpdateNotesAsync(new UpdateDonorNotesV1Request { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.DonorActivities.CreateAsync(new CreateDonorActivityV1Request { DonorId = "donorId" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Gifts.CreateAsync(new CreateGiftV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Gifts.UpdateAsync(new UpdateGiftV1Request { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Scholarships.CreateAsync(new CreateScholarshipV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Scholarships.UpdateAsync(
    new UpdateScholarshipV1Request { ScholarshipId = "scholarshipId" }
);
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Departments.CreateAsync(new CreateDepartmentV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Students.CreateAsync(new CreateStudentV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.StudentImports.CreateAsync(new CreateStudentImportsRequest());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Students.UpdateAsync(new UpdateStudentV1Request { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.Reviewers.CreateAsync(new CreateReviewerV1Request());
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.People.ArchiveAsync(new ArchivePeopleRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.People.RestoreAsync(new RestorePeopleRequest { Id = "id" });
```

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
await client.ReviewerAssignments.ChangeAsync(new ChangeReviewerAssignmentsV1Request());
```

## Environments

This SDK allows you to configure different environments for API requests.

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient(clientOptions: new ClientOptions
{
    BaseUrl = AwardspringApiEnvironment.UnitedStates
});
```

## Exception Handling

When the API returns a non-success status code (4xx or 5xx response), a subclass of the following error
will be thrown.

```csharp
using AwardSpring.Net;

try {
    var response = await client.Donors.ListAsync(...);
} catch (AwardspringApiApiException e) {
    System.Console.WriteLine(e.Body);
    System.Console.WriteLine(e.StatusCode);

    // Access the raw HTTP response (status code, URL, headers) off the exception
    var rawResponse = e.RawResponse;
    if (rawResponse != null)
    {
        System.Console.WriteLine(rawResponse.Url);
        if (rawResponse.Headers.TryGetValue("X-Request-Id", out var requestId))
        {
            System.Console.WriteLine($"Request ID: {requestId}");
        }
    }
}
```

## Pagination

List endpoints are paginated. The SDK provides an async enumerable so that you can simply loop over the items:

```csharp
using AwardSpring.Net;

var client = new AwardspringApiClient("API_KEY");
var items = await client.Applications.ListAsync(new ListApplicationsRequest());

await foreach (var item in items)
{
    // do something with item
}
```

## Advanced

### Retries

The SDK is instrumented with automatic retries with exponential backoff. A request will be retried as long
as the request is deemed retryable and the number of retry attempts has not grown larger than the configured
retry limit (default: 2).

Which status codes are retried depends on the `retryStatusCodes` generator configuration:

**`legacy`** (current default): retries on
- [408](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/408) (Timeout)
- [429](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/429) (Too Many Requests)
- [5XX](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status#server_error_responses) (All server errors, including 500)

**`recommended`**: retries on
- [408](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/408) (Timeout)
- [429](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/429) (Too Many Requests)
- [502](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/502) (Bad Gateway)
- [503](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/503) (Service Unavailable)
- [504](https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/504) (Gateway Timeout)

Use the `MaxRetries` request option to configure this behavior.

```csharp
var response = await client.Donors.ListAsync(
    ...,
    new RequestOptions {
        MaxRetries: 0 // Override MaxRetries at the request level
    }
);
```

### Timeouts

The SDK defaults to a 30 second timeout. Use the `Timeout` option to configure this behavior.

```csharp
var response = await client.Donors.ListAsync(
    ...,
    new RequestOptions {
        Timeout: TimeSpan.FromSeconds(3) // Override timeout to 3s
    }
);
```

### Raw Response

Access raw HTTP response data (status code, headers, URL) alongside parsed response data using the `.WithRawResponse()` method.

```csharp
using AwardSpring.Net;

// Access raw response data (status code, headers, etc.) alongside the parsed response
var result = await client.Donors.ListAsync(...).WithRawResponse();

// Access the parsed data
var data = result.Data;

// Access raw response metadata
var statusCode = result.RawResponse.StatusCode;
var headers = result.RawResponse.Headers;
var url = result.RawResponse.Url;

// Access specific headers (case-insensitive)
if (headers.TryGetValue("X-Request-Id", out var requestId))
{
    System.Console.WriteLine($"Request ID: {requestId}");
}

// For the default behavior, simply await without .WithRawResponse()
var data = await client.Donors.ListAsync(...);

// .WithRawResponse() also works on streaming endpoints (returns IAsyncEnumerable<T> + RawResponse)
// and on endpoints with no response body (returns RawResponse only).
```

### Additional Headers

If you would like to send additional headers as part of the request, use the `AdditionalHeaders` request option.

```csharp
var response = await client.Donors.ListAsync(
    ...,
    new RequestOptions {
        AdditionalHeaders = new Dictionary<string, string?>
        {
            { "X-Custom-Header", "custom-value" }
        }
    }
);
```

### Additional Query Parameters

If you would like to send additional query parameters as part of the request, use the `AdditionalQueryParameters` request option.

```csharp
var response = await client.Donors.ListAsync(
    ...,
    new RequestOptions {
        AdditionalQueryParameters = new Dictionary<string, string>
        {
            { "custom_param", "custom-value" }
        }
    }
);
```

### Additional Body Properties

If you would like to send additional body properties as part of the request, use the `AdditionalBodyProperties` request option.
This is only applied to JSON requests.

```csharp
var response = await client.Donors.ListAsync(
    ...,
    new RequestOptions {
        AdditionalBodyProperties = new Dictionary<string, object>
        {
            { "custom_field", "custom-value" }
        }
    }
);
```

### Forward Compatible Enums

This SDK uses forward-compatible enums that can handle unknown values gracefully.

```csharp
using AwardSpring.Net;

// Using a built-in value
var listApplicationsRequestIncludeItem = ListApplicationsRequestIncludeItem.TotalCount;

// Using a custom value
var customListApplicationsRequestIncludeItem = ListApplicationsRequestIncludeItem.FromCustom("custom-value");

// Using in a switch statement
switch (listApplicationsRequestIncludeItem.Value)
{
    case ListApplicationsRequestIncludeItem.Values.TotalCount:
        Console.WriteLine("TotalCount");
        break;
    default:
        Console.WriteLine($"Unknown value: {listApplicationsRequestIncludeItem.Value}");
        break;
}

// Explicit casting
string listApplicationsRequestIncludeItemString = (string)ListApplicationsRequestIncludeItem.TotalCount;
ListApplicationsRequestIncludeItem listApplicationsRequestIncludeItemFromString = (ListApplicationsRequestIncludeItem)"total_count";
```

## Contributing

While we value open-source contributions to this SDK, this library is generated programmatically.
Additions made directly to this library would have to be moved over to our generation code,
otherwise they would be overwritten upon the next generated release. Feel free to open a PR as
a proof of concept, but know that we will not be able to merge it as-is. We suggest opening
an issue first to discuss with us!

On the other hand, contributions to the README are always very welcome!
