namespace EFCore02
{
    internal class Register
    {
        public int Id { get; set; }
        public string? ShortNote { get; set; }
        public DateTime DateTime { get; set; }

        public int EventId { get; set; }
        public Event? Event { get; set; }
        public int AttendeeId { get; set; }
        public Attendee? Attendee { get; set; }
    }
}