namespace Projectboard.Application.Dtos
{
    public record InviteDto(Guid Id, Guid BoardId, string BoardName, string InvitedByName, DateTime CreatedAt);
}