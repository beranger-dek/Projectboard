using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string AvatarColor { get; private set; } = string.Empty;
        public bool EmailNotificationsEnabled { get; private set; } = true;

        private User() { } // EF Core

        private User(Guid id, string name, string email, string passwordHash, string avatarColor, bool emailNotificationsEnabled)
        {
            Id = id;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            AvatarColor = avatarColor;
            EmailNotificationsEnabled = emailNotificationsEnabled;
        }

        public static User Create(string name, string email, string passwordHash, string avatarColor)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
            ArgumentException.ThrowIfNullOrWhiteSpace(avatarColor);

            return new User(Guid.NewGuid(), name, email, passwordHash, avatarColor, emailNotificationsEnabled: true);
        }

        public void Rename(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
        }

        public void UpdateAvatarColor(string avatarColor)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(avatarColor);
            AvatarColor = avatarColor;
        }

        public void UpdateNotificationPreferences(bool emailNotificationsEnabled)
        {
            EmailNotificationsEnabled = emailNotificationsEnabled;
        }
    }
}