using System;
using System.Collections.Generic;
using System.Text;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Errors
{
    public static class UserErrors
    {
        public static Error EmailAlreadyExists => Error.Create(
            "User.EmailAlreadyExists",
            "An account with this email already exists.");

        public static Error InvalidCredentials => Error.Create(
            "User.InvalidCredentials",
            "Invalid email or password.");

        public static Error NotFound => Error.Create(
            "User.NotFound",
            "User not found.");
    }
}
