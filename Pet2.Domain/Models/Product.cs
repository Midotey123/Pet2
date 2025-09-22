using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Size { get; private set; }
        public int Price { get; private set; }
        public int CompanyId { get; private set; }
        private Product() { }

    }
}
