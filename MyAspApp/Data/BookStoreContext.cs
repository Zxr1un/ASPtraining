using System;
using Microsoft.EntityFrameworkCore;
using MyAspApp.Api.Entities;

namespace MyAspApp.Api.Data;

public class BookStoreContext(DbContextOptions<BookStoreContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<Genre> Genres => Set<Genre>();
}
