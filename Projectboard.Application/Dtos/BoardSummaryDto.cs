using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Dtos
{
    public record BoardSummaryDto(Guid Id, string Name, int ColumnCount, int CardCount, DateTime CreatedAt);
}