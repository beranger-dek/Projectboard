using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Tools.CommandQuerySeparation
{
    public interface ICommandHandler<TCommand>
        where TCommand : ICommandDefinition
    {
        Result Handle(TCommand command);
    }

    public interface ICommandHandler<TCommand, TResult>
        where TCommand : ICommandDefinition<TResult>
    {
        Result<TResult> Handle(TCommand command);
    }
}
