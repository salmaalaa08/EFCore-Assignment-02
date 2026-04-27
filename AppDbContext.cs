using Microsoft.EntityFrameworkCore;

namespace EFCore02
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=EventHubDb;User Id=sa;Password=saLma@287;TrustServerCertificate=True;"
            );

        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Register> Registers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EventConfiguration());
            modelBuilder.ApplyConfiguration(new RegisterConfiguration());

            modelBuilder.Entity<Attendee>(entity =>
            {
                entity.ToTable("Attendees");
                entity.HasKey(a => a.Id);

                entity.Property(a => a.FullName).HasMaxLength(200);
                entity.Property(a => a.Email).HasMaxLength(300);
                entity.Property(a => a.Street).HasMaxLength(100);
                entity.Property(a => a.City).HasMaxLength(100);
                entity.Property(a => a.Country).HasMaxLength(100);
                entity.Property(a => a.PostalCode).HasMaxLength(50);
            });

            modelBuilder.Entity<Badge>(entity =>
            {
                entity.ToTable("Badges");
                entity.HasKey(b => b.Id);

                entity.Property(b => b.IssuedDate).HasDefaultValueSql("GetDate()");
                entity.Property(b => b.Tier).HasMaxLength(20);

                entity.HasOne(b => b.Attendee)
                      .WithOne(b => b.Badge)
                      .HasForeignKey<Badge>(b => b.AttendeeId);
            });

            modelBuilder.Entity<Profile>().HasOne(p => p.Organizer)
                                          .WithOne(p => p.Profile);

        }

    }
}