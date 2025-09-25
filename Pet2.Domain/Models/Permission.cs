using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Permission
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        private Permission() { }
        private Permission(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public static Permission Create(int id, string name)
            => new Permission(id, name);
    }
}
