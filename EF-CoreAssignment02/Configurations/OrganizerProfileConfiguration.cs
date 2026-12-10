using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_CoreAssignment02.Models.Configurations
{
    public class OrganizerProfileConfiguration
         : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(
            EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Bio)
                .IsRequired();

            builder.Property(p => p.Website)
                .IsRequired();

            builder.Property(p => p.Logo)
                .IsRequired();

            builder.HasOne(p => p.Organizer)
                .WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(
                    p => p.OrganizerId)
                .IsRequired();
        }
    }
}
