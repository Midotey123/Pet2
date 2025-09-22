using Pet2.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class Order
    {
        public int Id { get; private set; }
        public string Email { get; private set; }
        public DateTime DateOfCreation { get; private set; }
        public DateTime DateOfConclusion { get; private set; }
        public OrderStatus Status { get; private set; }
        public int UserId { get; private set; }
        private Order() { }


    }
}
