using System;
using Microsoft.EntityFrameworkCore;
using MyAspApp.Api.Entities;

namespace MyAspApp.Api.Data;

public class BookStoreContext(DbContextOptions<BookStoreContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new {Id = 1, Name = "Fiction"},
            new {Id = 2, Name = "Science Fiction"},
            new {Id = 3, Name = "Fairy Tail"},
            new {Id = 4, Name = "Detective"},
            new {Id = 5, Name = "Horror"}
        );
        base.OnModelCreating(modelBuilder);
    }
}
