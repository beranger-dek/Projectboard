using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Users.Commands.UpdateNotificationPreferences
{
    public class UpdateNotificationPreferencesCommand : ICommandDefinition
    {
        public Guid UserId { get; }
        public bool EmailNotificationsEnabled { get; }

        public UpdateNotificationPreferencesCommand(Guid userId, bool emailNotificationsEnabled)
        {
            UserId = userId;
            EmailNotificationsEnabled = emailNotificationsEnabled;
        }
    }
}
