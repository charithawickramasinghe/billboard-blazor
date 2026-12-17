namespace billboard_app.Security;

public static class ApplicationRoles
{
    public const string PlatformAdmin = "PlatformAdmin";
    public const string CompanyAdmin = "CompanyAdmin";
    public const string CompanyUser = "CompanyUser";

    public static readonly string[] All =
    {
        PlatformAdmin,
        CompanyAdmin,
        CompanyUser
    };
}