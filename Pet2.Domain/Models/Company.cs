using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Company
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        private Company() { }
        

    }
}
