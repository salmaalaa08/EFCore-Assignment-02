namespace EFCore02
{
    internal class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxNumOfAttendees { get; set; }

        public int OrganizerId { get; set; }
        public Organizer? Organizer { get; set; }

        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }
        public ICollection<Event> Sessions { get; set; } = new List<Event>();

        public ICollection<Register> Registeration { get; set; } = new List<Register>();
    }
}