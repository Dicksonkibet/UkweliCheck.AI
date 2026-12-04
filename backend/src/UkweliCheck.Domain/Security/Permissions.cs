namespace UkweliCheck.Domain.Security;

public static class Permissions
{
    public const string UsersView = "Users.View";
    public const string UsersCreate = "Users.Create";
    public const string SourcesView = "Sources.View";
    public const string SourcesCreate = "Sources.Create";
    public const string ArticlesView = "Articles.View";
    public const string ClaimsView = "Claims.View";
    public const string ClaimsCreate = "Claims.Create";
    public const string ClaimsAssign = "Claims.Assign";
    public const string ClaimsInvestigate = "Claims.Investigate";
    public const string EvidenceView = "Evidence.View";
    public const string EvidenceCreate = "Evidence.Create";
    public const string FactChecksCreate = "FactChecks.Create";
    public const string FactChecksSubmit = "FactChecks.Submit";
    public const string FactChecksReview = "FactChecks.Review";
    public const string FactChecksApprove = "FactChecks.Approve";
    public const string FactChecksPublish = "FactChecks.Publish";
    public const string AnalyticsView = "Analytics.View";
    public const string AuditView = "Audit.View";
    public const string SettingsManage = "Settings.Manage";

    public static readonly string[] All =
    {
        UsersView, UsersCreate, SourcesView, SourcesCreate, ArticlesView,
        ClaimsView, ClaimsCreate, ClaimsAssign, ClaimsInvestigate,
        EvidenceView, EvidenceCreate,
        FactChecksCreate, FactChecksSubmit, FactChecksReview, FactChecksApprove, FactChecksPublish,
        AnalyticsView, AuditView, SettingsManage
    };
}

public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string SystemAdmin = "SystemAdmin";
    public const string SourceManager = "SourceManager";
    public const string Researcher = "Researcher";
    public const string FactChecker = "FactChecker";
    public const string SeniorReviewer = "SeniorReviewer";
    public const string Publisher = "Publisher";
    public const string Analyst = "Analyst";
    public const string PublicUser = "PublicUser";

    /// <summary>Role → permissions map used by the seeder.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> DefaultPermissions =
        new Dictionary<string, string[]>
        {
            [SuperAdmin] = Permissions.All,
            [SystemAdmin] = new[] { Permissions.UsersView, Permissions.UsersCreate, Permissions.SettingsManage, Permissions.AuditView },
            [SourceManager] = new[] { Permissions.SourcesView, Permissions.SourcesCreate, Permissions.ArticlesView },
            [Researcher] = new[] { Permissions.ArticlesView, Permissions.ClaimsView, Permissions.ClaimsCreate, Permissions.ClaimsInvestigate, Permissions.EvidenceView, Permissions.EvidenceCreate },
            [FactChecker] = new[] { Permissions.ClaimsView, Permissions.EvidenceView, Permissions.FactChecksCreate, Permissions.FactChecksSubmit },
            [SeniorReviewer] = new[] { Permissions.ClaimsView, Permissions.EvidenceView, Permissions.ClaimsAssign, Permissions.FactChecksReview, Permissions.FactChecksApprove },
            [Publisher] = new[] { Permissions.FactChecksPublish },
            [Analyst] = new[] { Permissions.AnalyticsView },
            [PublicUser] = Array.Empty<string>()
        };
}
