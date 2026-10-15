using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Dtos
{
    public record AuthResultDto(string Token, UserDto User);
}