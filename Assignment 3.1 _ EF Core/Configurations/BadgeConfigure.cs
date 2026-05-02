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
    public class BadgeConfigure : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.ToTable("Badges");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.UniqueNo)
                  .IsRequired();

            builder.HasIndex(e => e.UniqueNo)
                  .IsUnique();

            builder.Property(e => e.Date)
                   .IsRequired();

            builder.Property(e => e.Tier)
                  .IsRequired();

            builder.HasOne(b => b.Attendee)
                   .WithOne(a => a.Badge)
                   .HasForeignKey<Badge>(b => b.AttendeeId);

        }
    }
}
