using System;
using System.Collections.Generic;
using System.Text;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Errors
{
    public static class BoardErrors
    {
        public static Error NotFound => Error.Create(
            "Board.NotFound",
            "Board not found.");

        public static Error NotOwner => Error.Create(
            "Board.NotOwner",
            "You don't have access to this board.");

        public static Error ColumnNotFound => Error.Create(
            "Board.ColumnNotFound",
            "Column not found.");

        public static Error CardNotFound => Error.Create(
            "Board.CardNotFound",
            "Card not found.");

        public static Error ColumnLimitReached => Error.Create(
            "Board.ColumnLimitReached",
            "Maximum of 4 columns reached (not counting Done).");

        public static Error CannotModifyFixedColumn => Error.Create(
            "Board.CannotModifyFixedColumn",
            "The Done column can't be renamed or deleted.");
    }
}