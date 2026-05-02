using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Desrcipition { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxNoAttendes { get; set; }

        public int? ParentEventId { get; set; }
        public Event? ParentEvent { get; set; }

        public int OrganizerId { get; set; }
        public Organizer? Organizer { get; set; }

        public ICollection<Event> Sessions { get; set; }

        public ICollection<Attendes> Attendes { get; set; }


    }
}
