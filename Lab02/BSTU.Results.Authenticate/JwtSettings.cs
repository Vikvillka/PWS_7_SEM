namespace BSTU.Results.Authenticate;

public class JwtSettings
{
    public string Secret { get; set; } = "super_puper_duper_and_cool_secret_key_123!";
    public int ExpMinutes { get; set; } = 60;
    public string Issuer { get; set; } = "BSTU";
    public string Audience { get; set; } = "BSTU.Results";
}

 