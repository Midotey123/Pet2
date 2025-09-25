using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Role
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        private Role() { }
        private Role(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public static Role Create(int id, string name)
            => new Role(id, name);
    }
}
