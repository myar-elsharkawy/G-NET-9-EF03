using Assignment_3._1___EF_Core.Configurations;
using Assignment_3._1___EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Data
{
    public class AppDBcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = Assignment03 ; Trusted_Connection = True ; TrustServerCertificate = True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendes> Attendes { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<ProfilePage> ProfilePages { get; set; }
    }

}
