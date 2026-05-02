using Assignment_3._1___EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Configurations
{
    public class ProfilePageConfigure : IEntityTypeConfiguration<ProfilePage>
    {
        public void Configure(EntityTypeBuilder<ProfilePage> builder)
        {
            builder.ToTable("OrganizerProfiles");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Biography)
                  .HasMaxLength(200);

            builder.Property(e => e.WebsiteLink);

            builder.Property(e => e.Logo);

            builder.HasOne(op => op.Organizer)
                   .WithOne(o => o.OrganizerProfile)
                   .HasForeignKey<ProfilePage>(op => op.OrganizerId);
        }
    }
}
