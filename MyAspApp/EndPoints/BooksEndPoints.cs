using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using MyAspApp.Api.Data;
using MyAspApp.Api.Dtos;
using MyAspApp.Api.Entities;
using MyAspApp.Mapping;
namespace MyAspApp.Api.EndPoints;

public static class BooksEndPoints
{
    const string GetBooksEndpointName = "GetBooks";

    static List<BookSummaryDto> books = [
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
        //GET /Books/
        bookGroup.MapGet("/", (BookStoreContext dbContext) => 
            dbContext.Books
            .Include(book => book.Genre)
            .Select(book => book.ToBookSummaryDto())
            .AsNoTracking()
            );

        //GET /Books/{id}
        bookGroup.MapGet("/{id}", (int id, BookStoreContext dbContext) =>
        {
            Book? book = dbContext.Books.Find(id);

            if(book is null) return Results.NotFound();
            return Results.Ok(book.ToBookDetailDto());
        }).WithName(GetBooksEndpointName);

        bookGroup.MapPost("/", (PostBookDto newBook, BookStoreContext dbContext) =>
        {
            Book book = newBook.ToEntity();
            book.Genre = dbContext.Genres.Find(newBook.GenreId);
            dbContext.Books.Add(book);
            dbContext.SaveChanges();
            return Results.CreatedAtRoute(GetBooksEndpointName, new {id = book.Id}, book.ToBookDetailDto());
        });

        bookGroup.MapPut("/{id}", (int id, PutBookDto UpdatedBook, BookStoreContext dbContext) =>
        {
            Book? existingBook = dbContext.Books.Find(id);
            if(existingBook is null) return Results.NotFound();
            
            dbContext.Entry(existingBook).CurrentValues.SetValues(UpdatedBook.ToEntity(id));
            dbContext.SaveChanges();
            return Results.NoContent();
        }).WithParameterValidation();

        bookGroup.MapDelete("/{id}", (int id, BookStoreContext dbContext) =>
        {
            dbContext.Books.Where(book => book.Id == id).ExecuteDelete();
            return Results.NoContent();
        });

        app.MapGet("/", () => "Hello World!");

        return app;
    }
}
