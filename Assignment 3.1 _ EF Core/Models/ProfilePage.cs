using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Models
{
    public class ProfilePage
    {
        public int Id { get; set; }
        public string Biography { get; set; }
        public string WebsiteLink { get; set; }
        public string Logo { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }
    }
}
