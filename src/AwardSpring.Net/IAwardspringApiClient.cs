namespace AwardSpring.Net;

public partial interface IAwardspringApiClient
{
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
