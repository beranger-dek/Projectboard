using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Users.Commands.UpdateProfile
{
    public class UpdateProfileCommand : ICommandDefinition
    {
        public Guid UserId { get; }
        public string Name { get; }
        public string AvatarColor { get; }

        public UpdateProfileCommand(Guid userId, string name, string avatarColor)
        {
            UserId = userId;
            Name = name;
            AvatarColor = avatarColor;
        }
    }
}