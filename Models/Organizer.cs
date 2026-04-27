using System.ComponentModel.DataAnnotations;

namespace EFCore02
{
    internal class Organizer
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = default!;
        
        [MaxLength(150)]
        public string? CompanyName { get; set; }
        
        [Required]
        public bool VerifiedStatus { get; set; } = false;
        
        public Profile? Profile { get; set; }
        public ICollection<Event> Events { get; set; } = new List<Event>();

    }
}