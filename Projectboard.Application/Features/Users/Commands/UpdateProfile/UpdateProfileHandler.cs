using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Users.Commands.UpdateProfile
{
    public class UpdateProfileHandler : ICommandHandler<UpdateProfileCommand>
    {
        private readonly IUserRepository _userRepository;

        public UpdateProfileHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Result Handle(UpdateProfileCommand command)
        {
            var user = _userRepository.GetById(command.UserId);
            if (user is null) return UserErrors.NotFound;

            user.Rename(command.Name);
            user.UpdateAvatarColor(command.AvatarColor);
            _userRepository.SaveChanges();

            return Result.Success();
        }
    }
}