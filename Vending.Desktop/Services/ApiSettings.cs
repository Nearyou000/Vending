namespace Vending.Desktop.Services;

public static class ApiSettings
{
    public static string BaseUrl = "https://localhost:7273/api/";
    public static string? JwtToken { get; set; }
    public static string? FullName { get; set; }
    public static string? Role { get; set; }
}