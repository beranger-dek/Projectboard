using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Tools.CommandQuerySeparation
{
    public interface ICommandDispatcher
    {
        Result Dispatch(ICommandDefinition command);
        Result<TResult> Dispatch<TResult>(ICommandDefinition<TResult> command);
    }
}
