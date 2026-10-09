namespace PortfolioBuilder.Core.Enums
{
    public enum UserRole
    {
        SuperAdmin = 1,
        Admin      = 2,
        User       = 3
    }

    public enum SkillLevel
    {
        Beginner     = 10,
        Elementary   = 25,
        Intermediate = 50,
        Advanced     = 75,
        Expert       = 90,
        Master       = 100
    }

    public enum PortfolioTemplate
    {
        Modern,
        Classic,
        Minimal,
        Bold
    }

    public enum PermissionAction
    {
        View,
        Create,
        Edit,
        Delete
    }

    public enum ApiResponseStatus
    {
        Success,
        Error,
        Unauthorized,
        NotFound,
        ValidationError
    }
}
