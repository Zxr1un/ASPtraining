using System;

namespace MyAspApp.Api.Entities;

public class Book
{
    public int Id {get; set;}
    public required string Name {get; set;}
    public string? Description {get; set;}
    public int GenereId {get; set;}
    public Genre? Genre {get; set;}
    public string? AuthorName {get; set;}

}
