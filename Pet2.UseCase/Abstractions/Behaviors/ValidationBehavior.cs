using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Pet2.Domain.Results;
using Pet2.UseCase.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.UseCase.Abstractions.Behaviors
{
    public class ValidationBehavior
    {
        public class CommandHandler<TCommand, TResponse>(
            ICommandHandler<TCommand, TResponse> handler,
            IEnumerable<IValidator<TCommand>> validators)
            : ICommandHandler<TCommand, TResponse>
            where TCommand : ICommand<TResponse>
        {
            public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken token = default)
            {
                ValidationFailure[] validationFailures = await ValidateAsync(command, validators, token);
                if (validationFailures.Length == 0)
                    return await handler.Handle(command, token);
                string errs = "";
                foreach (var e in validationFailures)
                    errs += $"{e.ErrorMessage}\n";
                return Result<TResponse>.Failure(errs);
            }
        }
        public class CommandHandler<TCommand>(
            ICommandHandler<TCommand> handler,
            IEnumerable<IValidator<TCommand>> validators)
            : ICommandHandler<TCommand>
            where TCommand : ICommand
        {
            public async Task<Result> Handle(TCommand command, CancellationToken token = default)
            {
                ValidationFailure[] validationFailures = await ValidateAsync(command, validators, token);
                if (validationFailures.Length == 0)
                    return await handler.Handle(command, token);
                string errs = "";
                foreach (var e in validationFailures)
                    errs += $"{e.ErrorMessage}\n";
                return Result.Failure(errs);
            }
        }
        public class QueryHandler<TQuery, TResponse>(
            IQueryHandler<TQuery, TResponse> handler,
            IEnumerable<IValidator<TQuery>> validators)
            : IQueryHandler<TQuery, TResponse>
            where TQuery : IQuery<TResponse>
        {
            public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken token = default)
            {
                ValidationFailure[] validationFailures = await ValidateAsync(query, validators, token);
                if (validationFailures.Length == 0)
                    return await handler.Handle(query, token);
                string errs = "";
                foreach (var e in validationFailures)
                    errs += $"{e.ErrorMessage}\n";
                return Result<TResponse>.Failure(errs);
            }
        }

        private static async Task<ValidationFailure[]> ValidateAsync<TCommand>(
            TCommand command,
            IEnumerable<IValidator<TCommand>> validators,
            CancellationToken token = default)
        {
            if (!validators.Any())
                return [];
            var context = new ValidationContext<TCommand>(command);
            ValidationResult[] validationResults = await Task.WhenAll(
                validators.Select(validator => validator.ValidateAsync(context, token)));
            ValidationFailure[] validationFailures = validationResults
                .Where(vR => !vR.IsValid)
                .SelectMany(vR => vR.Errors)
                .ToArray();
            return validationFailures;
        }
    }
}
