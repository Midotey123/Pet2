using Pet2.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public DateTime DateOfCreation { get; set; }
        public DateTime? DateOfConclusion { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
    }
}
