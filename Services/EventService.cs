using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<Event> _events = new()
        {
            new Event { Id = 1, Name = "Corporate Gala", Date = DateTime.Today.AddDays(10), Location = "Paris", Description = "An elegant evening for networking and celebration." },
            new Event { Id = 2, Name = "Tech Conference", Date = DateTime.Today.AddDays(20), Location = "Lyon", Description = "A gathering of tech enthusiasts and professionals." }
        };

        public List<Event> GetAllEvents() => _events;

        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);
    }
}
