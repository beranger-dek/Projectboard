using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Dtos
{
    public record BoardDetailDto(
        Guid Id,
        string Name,
        List<ColumnDto> Columns,
        List<ActivityEntryDto> Activity);

    public record ColumnDto(
        Guid Id,
        string Title,
        int Order,
        bool IsFixed,
        List<CardDto> Cards);

    public record CardDto(
        Guid Id,
        string Title,
        string Description,
        DateTime? DueDate,
        string Priority,
        string ColorId,
        int Order,
        List<Guid> AssigneeIds,
        List<CommentDto> Comments);

    public record CommentDto(
        Guid Id,
        Guid AuthorId,
        string AuthorName,
        string Text,
        DateTime CreatedAt);

    public record ActivityEntryDto(
        Guid Id,
        string Message,
        Guid AuthorId,
        string AuthorName,
        DateTime CreatedAt);
}