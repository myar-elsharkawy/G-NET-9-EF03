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
    internal class EventConfigure : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Desrcipition)
                  .IsRequired()
                  .HasMaxLength(200);

            builder.Property(e => e.StartDate)
                  .IsRequired();

            builder.Property(e => e.MaxNoAttendes)
                  .IsRequired();
          
            builder.HasOne(e => e.Organizer)
                .WithMany(o => o.Events)
                .HasForeignKey(e => e.OrganizerId);


            builder.HasOne(e => e.ParentEvent)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.ParentEventId);
                
        }
    }
}
