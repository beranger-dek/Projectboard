using Microsoft.Extensions.DependencyInjection;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Infrastructure.Cqs
{
    public class CommandDispatcher : ICommandDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public CommandDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Result Dispatch(ICommandDefinition command)
        {
            var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());
            dynamic handler = _serviceProvider.GetRequiredService(handlerType);
            return handler.Handle((dynamic)command);
        }

        public Result<TResult> Dispatch<TResult>(ICommandDefinition<TResult> command)
        {
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));
            dynamic handler = _serviceProvider.GetRequiredService(handlerType);
            return handler.Handle((dynamic)command);
        }
    }
}