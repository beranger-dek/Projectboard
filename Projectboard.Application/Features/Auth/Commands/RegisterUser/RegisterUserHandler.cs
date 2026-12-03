using Projectboard.Application.Dtos;
using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Auth.Commands.RegisterUser
{
    public class RegisterUserHandler : ICommandHandler<RegisterUserCommand, AuthResultDto>
    {
        private static readonly string[] AvatarColors =
        {
            "#3b82f6", "#10b981", "#f59e0b", "#ef4444", "#8b5cf6", "#ec4899", "#14b8a6"
        };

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
            var avatarColor = AvatarColors[Random.Shared.Next(AvatarColors.Length)];
            var user = User.Create(command.Name, command.Email, passwordHash, avatarColor);

            _userRepository.Add(user);
            _userRepository.SaveChanges();

            var token = _tokenService.GenerateToken(user);
            var dto = new AuthResultDto(token, new UserDto(user.Id, user.Name, user.Email, user.AvatarColor, user.EmailNotificationsEnabled));

            return Result<AuthResultDto>.Success(dto);
        }
    }
}