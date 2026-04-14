namespace EventEase.Models
{
    public class EventModel
    {
        public string Title { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public int Attendees { get; set; }
    }
}