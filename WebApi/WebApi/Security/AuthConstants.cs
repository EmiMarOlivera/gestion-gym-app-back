namespace WebApi.Security;

public static class AuthConstants
{
    public const string AccessAsUserScope = "access_as_user";
    public const string RequireAccessAsUserPolicy = "RequireAccessAsUser";
    public const string AzureAdSection = "AzureAd";
    public const string CorsPolicy = "Spa";
    public const string CorsSection = "Cors:AllowedOrigins";

    public static class Claims
    {
        public const string ObjectId = "oid";
        public const string ObjectIdLong = "http://schemas.microsoft.com/identity/claims/objectidentifier";
        public const string Scope = "scp";
        public const string ScopeLong = "http://schemas.microsoft.com/identity/claims/scope";
        public const string Email = "email";
        public const string Emails = "emails";
        public const string IdentityProvider = "idp";
    }
}
