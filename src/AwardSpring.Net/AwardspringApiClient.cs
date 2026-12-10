using AwardSpring.Net.Core;

namespace AwardSpring.Net;

public partial class AwardspringApiClient : IAwardspringApiClient
{
    private readonly RawClient _client;

    public AwardspringApiClient(string? apiKey = null, ClientOptions? clientOptions = null)
    {
        clientOptions ??= new ClientOptions();
        var platformHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "X-Fern-Language", "C#" },
                { "X-Fern-SDK-Name", "AwardSpring.Net" },
                { "X-Fern-SDK-Version", Version.Current },
                { "User-Agent", "AwardSpring.Net/0.2.2" },
            }
        );
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        var authHeaders = new Headers(
            new Dictionary<string, string>() { { "X-Spring-API-Key", apiKey ?? "" } }
        );
        foreach (var header in authHeaders)
        {
            clientOptionsWithAuth.Headers[header.Key] = header.Value;
        }
        _client = new RawClient(clientOptionsWithAuth);
        Applications = new ApplicationsClient(_client);
        AwardCycles = new AwardCyclesClient(_client);
        Awards = new AwardsClient(_client);
        Campaigns = new CampaignsClient(_client);
        Departments = new DepartmentsClient(_client);
        DonorActivities = new DonorActivitiesClient(_client);
        Donors = new DonorsClient(_client);
        Funds = new FundsClient(_client);
        GiftImports = new GiftImportsClient(_client);
        Gifts = new GiftsClient(_client);
        PaymentSchedules = new PaymentSchedulesClient(_client);
        People = new PeopleClient(_client);
        ReviewGroups = new ReviewGroupsClient(_client);
        ReviewerAssignments = new ReviewerAssignmentsClient(_client);
        Reviewers = new ReviewersClient(_client);
        Scholarships = new ScholarshipsClient(_client);
        StudentImports = new StudentImportsClient(_client);
        Students = new StudentsClient(_client);
    }

    public IApplicationsClient Applications { get; }

    public IAwardCyclesClient AwardCycles { get; }

    public IAwardsClient Awards { get; }

    public ICampaignsClient Campaigns { get; }

    public IDepartmentsClient Departments { get; }

    public IDonorActivitiesClient DonorActivities { get; }

    public IDonorsClient Donors { get; }

    public IFundsClient Funds { get; }

    public IGiftImportsClient GiftImports { get; }

    public IGiftsClient Gifts { get; }

    public IPaymentSchedulesClient PaymentSchedules { get; }

    public IPeopleClient People { get; }

    public IReviewGroupsClient ReviewGroups { get; }

    public IReviewerAssignmentsClient ReviewerAssignments { get; }

    public IReviewersClient Reviewers { get; }

    public IScholarshipsClient Scholarships { get; }

    public IStudentImportsClient StudentImports { get; }

    public IStudentsClient Students { get; }
}
