
using EF_CoreAssignment02.Configurations;
using EF_CoreAssignment02.Models;
using EF_CoreAssignment02.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EF_CoreAssignment02.Data
{
    public class EventHubDbContext : DbContext
    {
        public EventHubDbContext()
        {
        }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EF-CoreAssignment02;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Organizer> Organizers { get; set; }

        public DbSet<OrganizerProfile> OrganizerProfiles
        { get; set; }

        public DbSet<Event> Events { get; set; }

        public DbSet<Attendee> Attendees { get; set; }

        public DbSet<Badge> Badges { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfiguration(
                new OrganizerProfileConfiguration());

            modelBuilder.ApplyConfiguration(
                new BadgeConfiguration());


            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired();

                entity.Property(e => e.Description)
                    .IsRequired();

                entity.Property(e => e.StartDate)
                    .IsRequired();

                entity.Property(e => e.MaxAttendees)
                    .IsRequired();

                entity.HasOne(e => e.Organizer)
                    .WithMany(o => o.Events)
                    .HasForeignKey(e => e.OrganizerId)
                    .IsRequired();
            });
        }
    }
}
