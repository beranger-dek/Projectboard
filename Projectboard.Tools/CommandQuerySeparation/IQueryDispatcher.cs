using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Tools.CommandQuerySeparation
{
    public interface IQueryDispatcher
    {
        Result<TResult> Dispatch<TResult>(IQueryDefinition<TResult> query);
    }
}