using Projectboard.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}