using Pet2.UseCase.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.DTOs
{
    public class OrderInfoResponse
    {
        public int Id { get; set; }
        public DateTime DateOfCreation { get; set; }
        public DateTime? DateOfConclusion { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public ICollection<ProductResponse> Products { get; set; } = new List<ProductResponse>();
    }
}
