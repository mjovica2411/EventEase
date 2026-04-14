namespace EventEase.Services
{
    public class SessionStateService
    {
        public string UserName { get; set; } = string.Empty;

        public bool IsLoggedIn => !string.IsNullOrWhiteSpace(UserName);
    }
}