using Pet2.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Abstractions.Messaging
{
    public interface ICommandHandler<TCommand> 
        where TCommand : ICommand
    {
        Task<Result> Handle(TCommand command, CancellationToken token = default);
    }
    public interface ICommandHandler<TCommand, TResponse> 
        where TCommand : ICommand<TResponse>
    {
        Task<Result<TResponse>> Handle(TCommand command, CancellationToken token = default);
    }
}
