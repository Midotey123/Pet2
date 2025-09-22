using Microsoft.Extensions.Logging;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Abstractions.Behaviors
{
    public static class LoggingBehavior
    {
        public class QueryHandler<TQuery, TResponse>(
            ILogger<QueryHandler<TQuery, TResponse>> logger,
            IQueryHandler<TQuery, TResponse> handler)
            : IQueryHandler<TQuery, TResponse>
            where TQuery : IQuery<TResponse>
        {
            public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken token = default)
            {
                var requestName = typeof(TQuery).Name;
                logger.LogInformation($"Request starting {requestName}");
                var result = await handler.Handle(query, token);
                if (!result.IsSuccess)
                    logger.LogInformation($"Request is failed - {requestName}");
                else
                    logger.LogInformation($"Request is completed - {requestName}");
                return result;
            }
        }
        public class CommandHandler<TCommand, TResponse>(
            ILogger<CommandHandler<TCommand, TResponse>> logger,
            ICommandHandler<TCommand, TResponse> handler)
            : ICommandHandler<TCommand, TResponse>
            where TCommand : ICommand<TResponse>
        {
            public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken token = default)
            {
                var requestName = typeof(TCommand).Name;
                logger.LogInformation($"Request starting {requestName}");
                var result = await handler.Handle(command, token);
                if (!result.IsSuccess)
                    logger.LogInformation($"Request is failed - {requestName}");
                else
                    logger.LogInformation($"Request is completed - {requestName}");
                return result;
            }
        }
        public class CommandHandler<TCommand>(
            ILogger<CommandHandler<TCommand>> logger,
            ICommandHandler<TCommand> handler)
            : ICommandHandler<TCommand>
            where TCommand : ICommand
        {
            public async Task<Result> Handle(TCommand command, CancellationToken token = default)
            {
                var requestName = typeof(TCommand).Name;
                logger.LogInformation($"Request starting {requestName}");
                var result = await handler.Handle(command, token);
                if (!result.IsSuccess)
                    logger.LogInformation($"Request is failed - {requestName}");
                else
                    logger.LogInformation($"Request is completed - {requestName}");
                return result;
            }
        }

    }
}
