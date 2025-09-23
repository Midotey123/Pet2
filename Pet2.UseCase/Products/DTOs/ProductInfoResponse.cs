using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Products.DTOs
{
    public class ProductInfoResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Size { get; set; }
        public int Price { get; set; }
        public CompanyResponse Company { get; set; }
    }
}
