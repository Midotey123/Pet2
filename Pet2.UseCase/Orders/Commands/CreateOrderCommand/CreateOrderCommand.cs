using Pet2.Domain.Enums;
using Pet2.Domain.Models;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Orders.Reps;
using Pet2.UseCase.Products.Reps;
using Pet2.UseCase.Users.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Commands.CreateOrderCommand
{
    public class CreateOrderCommand : ICommand
    {
        //public int UserId { get; set; }
        public int[] ProductsIds { get; set; }
    }
    public class CreateOrderCommandHandler(
        IOrderRep rep,
        IUserRep userRep,
        IProductRep productRep,
        IOrderProductRep orderProductRep,
        IUserContext userContext)
        : ICommandHandler<CreateOrderCommand>
    {
        public async Task<Result> Handle(CreateOrderCommand command, CancellationToken token = default)
        {
            var user = await userRep.GetById(userContext.UserId, token);
            if (user == null)
                return Result.Failure("User not exists!");
            var createResult = Order.Create(user);
            if (!createResult.IsSuccess)
                return createResult;
            var orderId = await rep.Add(createResult.Value, token);
            if (orderId == 0)
                return Result.Failure("Invalid order add!");
            foreach (var pId in command.ProductsIds)
            {
                var product = await productRep.GetById(pId, token);
                if (product == null)
                    return Result.Failure($"Product with id {pId} not exists!");
                var orderProductCreateResult = OrderProduct.Create(orderId, product.Id);
                if (!orderProductCreateResult.IsSuccess)
                    return orderProductCreateResult;
                if(!await orderProductRep.Add(orderProductCreateResult.Value, token))
                    return Result.Failure("Invalid orderProduct add!");
            }
            if(rep.Save() == 0)
                return Result.Failure("Invalid order add save!");
            return Result.Success();
        }
    }

}
