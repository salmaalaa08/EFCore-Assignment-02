namespace EFCore02
{
    internal class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string PostalCode { get; set; } = default!;

        public Badge? Badge { get; set; }
        public ICollection<Register> Registers { get; set; } = new List<Register>();

    }
}