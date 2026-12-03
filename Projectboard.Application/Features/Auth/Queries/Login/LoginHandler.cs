using Projectboard.Application.Dtos;
using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Auth.Queries.Login
{
    public class LoginHandler : IQueryHandler<LoginQuery, AuthResultDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public LoginHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public Result<AuthResultDto> Handle(LoginQuery query)
        {
            var user = _userRepository.GetByEmail(query.Email);
            if (user is null)
            {
                return UserErrors.InvalidCredentials;
            }

            var passwordMatches = _passwordHasher.Verify(query.Password, user.PasswordHash);
            if (!passwordMatches)
            {
                return UserErrors.InvalidCredentials;
            }

            var token = _tokenService.GenerateToken(user);
            var dto = new AuthResultDto(token, new UserDto(user.Id, user.Name, user.Email, user.AvatarColor, user.EmailNotificationsEnabled));

            return Result<AuthResultDto>.Success(dto);
        }
    }
}