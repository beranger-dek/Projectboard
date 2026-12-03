using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Dtos
{
    public record UserDto(Guid Id, string Name, string Email, string AvatarColor, bool EmailNotificationsEnabled);
}