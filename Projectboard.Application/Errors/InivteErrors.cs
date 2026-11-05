using Projectboard.Tools.Results;

namespace Projectboard.Application.Errors
{
    public static class InviteErrors
    {
        public static Error UserNotFound => Error.Create(
            "Invite.UserNotFound",
            "No registered user found with that email.");

        public static Error AlreadyMember => Error.Create(
            "Invite.AlreadyMember",
            "That person is already a member of this board.");

        public static Error AlreadyInvited => Error.Create(
            "Invite.AlreadyInvited",
            "There's already a pending invite for that person.");

        public static Error NotFound => Error.Create(
            "Invite.NotFound",
            "Invite not found.");

        public static Error NotYours => Error.Create(
            "Invite.NotYours",
            "This invite isn't addressed to you.");
    }
}