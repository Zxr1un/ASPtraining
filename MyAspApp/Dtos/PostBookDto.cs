using System.ComponentModel.DataAnnotations;

namespace MyAspApp.Api.Dtos;

public record class PostBookDto(

    [Required][StringLength(50)]string Name,
    string? Description,
    int GenreId,
    string? AuthorName);
