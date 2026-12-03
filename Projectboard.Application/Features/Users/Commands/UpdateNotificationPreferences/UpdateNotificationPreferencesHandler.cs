using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Users.Commands.UpdateNotificationPreferences
{
    public class UpdateNotificationPreferencesHandler : ICommandHandler<UpdateNotificationPreferencesCommand>
    {
        private readonly IUserRepository _userRepository;

        public UpdateNotificationPreferencesHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Result Handle(UpdateNotificationPreferencesCommand command)
        {
            var user = _userRepository.GetById(command.UserId);
            if (user is null) return UserErrors.NotFound;

            user.UpdateNotificationPreferences(command.EmailNotificationsEnabled);
            _userRepository.SaveChanges();

            return Result.Success();
        }
    }
}
