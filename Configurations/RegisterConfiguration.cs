using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore02
{
    internal class RegisterConfiguration : IEntityTypeConfiguration<Register>
    {
        public void Configure(EntityTypeBuilder<Register> builder)
        {
            builder.ToTable("Registrations");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.ShortNote)
                   .HasMaxLength(500)
                   .IsRequired(false);
            builder.Property(r => r.DateTime).HasDefaultValueSql("GetDate()");

            builder.HasOne(r => r.Event)
                   .WithMany(r => r.Registeration)
                   .HasForeignKey(r => r.EventId);

            builder.HasOne(r => r.Attendee)
                   .WithMany(r => r.Registers)
                   .HasForeignKey(r => r.AttendeeId);
        }
    }
}