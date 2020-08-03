namespace MoneyBackend.Services.Options
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = "secretkey";
        public string Issuer { get; set; } = "issuer";
    }
}
