namespace Slb.Prism.RO.Service.Fuse.WebApi;

public static class WellKnownPluginTypes
{
    public const string Plugin = "Plugin";
    public const string PluginPack = "PluginPack";
}

public static class WellKnownPluginRegistrationStatus
{
    public const string New = "New";
    public const string PendingBusinessReview = "PendingBusinessReview";
    public const string PendingTechnicalReview = "PendingTechnicalReview";
    public const string Rejected = "Rejected";
    public const string Accepted = "Accepted";
}

public static class WellKnownApprovalActionType
{
    public const string Accepted = "Accepted";
    public const string Rejected = "Rejected";

    public static string[] Actions = new[] { Accepted, Rejected };
}

public static class WellKnownPluginApprovalType
{
    public const string Business = "Business";
    public const string Technical = "Technical";

    public static string[] Types = new[] { Business, Technical };
}

public static class WellKnownBuildApprovalType
{
    public const string QualityAssurance = "QA";
    public const string Architect = "Architect";

    public static string[] Types = new[] { QualityAssurance, Architect };
}

public class WellKnownReleaseStatus
{
    public const string New = "New";
    public const string PendingQaValidation = "Pending QA Validation";
    public const string QaValidationFailed = "QA Validation Failed";
    public const string PendingArchitectValidation = "Pending Architect Validation";
    public const string ArchitectValidationFailed = "Architect Validation Failed";
    public const string PendingRelease = "Pending Release";
    public const string AvailableInStore = "Available in store";
}

public class WellKnownBuildTypes
{
    public const string New = "New";
    public const string ReleaseCandidate = "ReleaseCandidate";
    public const string Production = "Production";
}

public class WellKnownPlatforms
{
    public const string ConnectBHA = "heisenberg";
    public const string DrillOps = "drillops";
}
