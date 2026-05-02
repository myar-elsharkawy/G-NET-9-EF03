using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public bool VerficationStatus { get; set; }

        public ProfilePage OrganizerProfile { get; set; }

        public ICollection<Event>? Events { get; set; }
           
    }
}
