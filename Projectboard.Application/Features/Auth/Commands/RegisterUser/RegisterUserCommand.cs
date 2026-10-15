using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Auth.Commands.RegisterUser
{
    public class RegisterUserCommand : ICommandDefinition<Dtos.AuthResultDto>
    {
        public string Name { get; }
        public string Email { get; }
        public string Password { get; }

        public RegisterUserCommand(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
        }
    }
}