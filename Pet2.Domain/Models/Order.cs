using Pet2.Domain.Enums;
using Pet2.Domain.Results;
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
        public DateTime DateOfCreation { get; private set; }
        public DateTime? DateOfConclusion { get; private set; }
        public OrderStatus Status { get; private set; }
        public int UserId { get; private set; }
        private Order() { }
        private Order(DateTime dateOfCreation, OrderStatus status, int userId)
        {
            DateOfCreation = dateOfCreation;
            Status = status;
            UserId = userId;
        }
        public static Result<Order> Create(User user)
        {
            if (user == null)
                return Result<Order>.Failure("User is null!");
            return Result<Order>.Success(new Order(DateTime.UtcNow, OrderStatus.Registered, user.Id));
        }

    }
}
