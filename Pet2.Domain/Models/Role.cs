using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        ///TODO: перекочевать в dbContext configuration.
        //public ICollection<Permission> Permissions { get; set; } = new List<Permission>(); 
        //public ICollection<User> Users { get; set; } = new List<User>();
    }
}
