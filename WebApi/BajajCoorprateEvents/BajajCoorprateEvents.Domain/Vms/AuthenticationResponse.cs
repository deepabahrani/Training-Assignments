namespace Bajaj.Events.Domain.Vms;

public class AuthenticationResponse
{
    public bool IsAuthenciated { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string AuthToken { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
