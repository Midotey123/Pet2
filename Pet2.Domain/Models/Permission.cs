using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; }
        ///TODO: перекочевать в dbContext configuration.
        //public ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
