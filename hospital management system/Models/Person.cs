using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_management_system.Models
{
    public abstract class Person
    {
        public int Id { get; set; }              // DB ID
        public string Name { get; set; }
        public string Address { get; set; }
        public string County { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public virtual string GetInfo()
        {
            return $"{Name} ({Age}), {County}";
        }
    }

}
