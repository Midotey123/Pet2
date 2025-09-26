using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Orders.Reps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Orders.Commands.DeleteOrderCommand
{
    public class DeleteOrderCommand : ICommand
    {
        public int Id { get; set; }
    }
    public class DeleteOrderCommandHandler(
        IOrderRep rep,
        IUserContext userContext)
        : ICommandHandler<DeleteOrderCommand>
    {
        public async Task<Result> Handle(DeleteOrderCommand command, CancellationToken token = default)
        {
            var order = await rep.GetById(command.Id, token);
            if (order == null)
                return Result.Failure("Order not exists!");
            if (userContext.UserId != order.UserId)
                return Result.Failure("Not current user's order!");
            if(!await rep.Delete(order, token))
                return Result.Failure("Invalid delete!");
            if(rep.Save() == 0)
                return Result.Failure("Invalid save!");
            return Result.Success();
        }
    }
}
