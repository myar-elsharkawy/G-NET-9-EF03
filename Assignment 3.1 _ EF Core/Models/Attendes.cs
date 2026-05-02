using Assignment_3._1___EF_Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_3._1___EF_Core.Models
{
    public class Attendes
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        //public AddressType Address { get; set; }

        public Badge? Badge { get; set; }

        public ICollection<Event>? Events { get; set; }
    

    }
}
