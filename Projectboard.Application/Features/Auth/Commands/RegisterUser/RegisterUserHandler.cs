using Projectboard.Application.Dtos;
using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Auth.Commands.RegisterUser
{
    public class RegisterUserHandler : ICommandHandler<RegisterUserCommand, AuthResultDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public RegisterUserHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public Result<AuthResultDto> Handle(RegisterUserCommand command)
        {
            var existing = _userRepository.GetByEmail(command.Email);
            if (existing is not null)
            {
                return UserErrors.EmailAlreadyExists;
            }

            var passwordHash = _passwordHasher.Hash(command.Password);
            var user = User.Create(command.Name, command.Email, passwordHash);

            _userRepository.Add(user);
            _userRepository.SaveChanges();

            var token = _tokenService.GenerateToken(user);
            var dto = new AuthResultDto(token, new UserDto(user.Id, user.Name, user.Email));

            return Result<AuthResultDto>.Success(dto);
        }
    }
}