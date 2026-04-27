namespace EFCore02
{
    internal class Badge
    {
        public int Id { get; set; }
        public int BagdeNum { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Tier { get; set; } = "Standard";

        public int AttendeeId { get; set; }
        public Attendee? Attendee { get; set; }
    }
}