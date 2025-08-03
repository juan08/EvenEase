public class UserSessionService
{
    public DateTime SessionStart { get; } = DateTime.Now;
    public string? UserName { get; set; }
    public string? Email { get; set; }

    public List<int> RegisteredEventIds { get; } = new();
    public HashSet<int> AttendedEventIds { get; } = new();

    public void RegisterEvent(int eventId)
    {
        if (!RegisteredEventIds.Contains(eventId))
            RegisteredEventIds.Add(eventId);
    }

    public void MarkAttendance(int eventId)
    {
        if (RegisteredEventIds.Contains(eventId))
            AttendedEventIds.Add(eventId);
    }

    public bool IsRegistered(int eventId) => RegisteredEventIds.Contains(eventId);
    public bool HasAttended(int eventId) => AttendedEventIds.Contains(eventId);
}
