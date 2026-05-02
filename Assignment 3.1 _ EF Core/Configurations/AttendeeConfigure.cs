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

    public class AttendeeConfigure : IEntityTypeConfiguration<Attendes>
    {
        public void Configure(EntityTypeBuilder<Attendes> builder)
        {
            builder.ToTable("Attendes");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(e => e.Email)
                  .IsRequired()
                  .HasMaxLength(100);

            // builder.Property(e => e.Address);

            //builder.OwnsOne(a => a.Address, address =>
            //{
            //    address.Property(a => a.Street)
            //        .HasMaxLength(200);

            //    address.Property(a => a.City)
            //        .HasMaxLength(100);

            //    address.Property(a => a.Country)
            //        .HasMaxLength(100);

            //    address.Property(a => a.PostalCode)
            //        .HasMaxLength(20);
            //});
        }
    }
}
