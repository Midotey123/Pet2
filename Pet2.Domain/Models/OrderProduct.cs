using Pet2.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Domain.Models
{
    public class OrderProduct
    {
        public int OrderId { get; private set; }
        public int ProductId { get; private set; }
        private OrderProduct(int orderId, int productId)
        {
            OrderId = orderId;
            ProductId = productId;
        }
        public static Result<OrderProduct> Create(int orderId, int productId)
        {
            if (orderId == 0)
                return Result<OrderProduct>.Failure("OrderId equals 0");
            if (productId == 0)
                return Result<OrderProduct>.Failure("ProductId equals 0");
            return Result<OrderProduct>.Success(new OrderProduct(orderId, productId));
        }
    }
}
