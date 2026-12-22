namespace MyAspApp.Api.Dtos;

public record class BookDto(
    int Id,
    string Name,
    string? Description,
    string? Genre,
    string AuthorName);
