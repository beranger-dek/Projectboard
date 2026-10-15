using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Auth.Queries.Login
{
    public class LoginQuery : IQueryDefinition<Dtos.AuthResultDto>
    {
        public string Email { get; }
        public string Password { get; }

        public LoginQuery(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}