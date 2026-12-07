namespace Entities.Enums
{
    public enum AuthenticationType
    {
        NoAuth = 0,           // No authentication
        ApiKey = 1,
        UserNamePassword = 2,
        OAuth = 3,
        Basic = 4
    }
}