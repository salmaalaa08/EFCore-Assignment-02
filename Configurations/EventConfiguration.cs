using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore02
{
    internal class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
           builder.ToTable("Events");
           builder.HasKey(e => e.Id);
           builder.Property(e => e.Title).HasMaxLength(200);
           builder.Property(e => e.Description).HasMaxLength(1000);
           builder.Property(e => e.EndDate).IsRequired(false);

           builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GetDate()");
           builder.HasOne(e => e.Organizer)
                  .WithMany(o => o.Events)
                  .HasForeignKey(e => e.OrganizerId)
                  .OnDelete(DeleteBehavior.Restrict);
           builder.HasOne(e => e.ParentEvent)
                  .WithMany(e => e.Sessions)
                  .HasForeignKey(e => e.ParentEventId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}