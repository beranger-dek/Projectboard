namespace Projectboard.Application.Dtos
{
    public record UpcomingCardDto(
        Guid CardId,
        Guid BoardId,
        string BoardName,
        Guid ColumnId,
        string ColumnTitle,
        string CardTitle,
        DateTime DueDate,
        string Priority);
}
