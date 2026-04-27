using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore02
{
    internal class Profile
    {
        public int Id { get; set; }

        [MaxLength(1000)]
        public string Biography { get; set; } = default!;
        
        [MaxLength(300)]
        public string WebsiteUrl { get; set; } = default!;
        
        [MaxLength(300)]
        public string LogoUrl { get; set; } = default!;

        public int OrganizerId { get; set; }
        
        [ForeignKey(nameof(OrganizerId))]
        public Organizer? Organizer { get; set; }
        
    }
}