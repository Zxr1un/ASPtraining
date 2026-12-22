using System;
using MyAspApp.Api.Data;
using MyAspApp.Api.Dtos;
using MyAspApp.Api.Entities;
namespace MyAspApp.Api.EndPoints;

public static class BooksEndPoints
{
    const string GetBooksEndpointName = "GetBooks";

    private static List<BookDto> books = [
        new(
            1,
            "Project Hail Mary",
            "some description",
            "Science Fiction",
            "Somebody"
        ),
        new(
            2,
            "Harry Potter",
            "some description",
            "Science Fiction",
            "Somebody2"
        )       
    ];

    public static WebApplication MapBooksEndpoints(this WebApplication app)
    {
        RouteGroupBuilder bookGroup = app.MapGroup("books").WithParameterValidation();
        bookGroup.MapGet("/", () => books);

        bookGroup.MapGet("/{id}", (int id) =>
        {
            BookDto? book = books.Find(book => book.Id == id);
            if(book is null) return Results.NotFound();
            return Results.Ok(book);
        }).WithName(GetBooksEndpointName);

        bookGroup.MapPost("/", (PostBookDto newBook, BookStoreContext dbContext) =>
        {
            Book newBookItem = new(){
                Name = newBook.Name,
                Genre = dbContext.Genres.Find(newBook.GenreId),
                GenereId = newBook.GenreId,
                AuthorName = newBook.AuthorName
            };
            dbContext.Books.Add(newBookItem);
            dbContext.SaveChanges();
            BookDto bookDto = new(
                newBookItem.Id,
                newBookItem.Name,
                newBookItem.Description,
                newBookItem.Genre!.Name,
                newBookItem.AuthorName
            );
            return Results.CreatedAtRoute(GetBooksEndpointName, new {id = newBookItem.Id}, bookDto);
        });

        bookGroup.MapPut("/{id}", (int id, PutBookDto UpdatedBook) =>
        {
            int index = books.FindIndex(game => game.Id == id);
            if(index == -1) return Results.NotFound();
            books[index] = new BookDto(
                id,
                UpdatedBook.Name,
                UpdatedBook.Description,
                UpdatedBook.Genre,
                UpdatedBook.AuthorName
            );

            return Results.NoContent();
        }).WithParameterValidation();

        bookGroup.MapDelete("/{id}", (int id) =>
        {
            int deleted = books.RemoveAll(book => book.Id == id);
            if(deleted == 0) return Results.NotFound();
            return Results.NoContent();
        });

        app.MapGet("/", () => "Hello World!");

        return app;
    }
}
