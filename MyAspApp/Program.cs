using System.Data.Common;
using MyAspApp.Api.Dtos;
using MyAspApp.Api.EndPoints;
using MyAspApp.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


var connString = builder.Configuration.GetConnectionString("BookStore");
builder.Services.AddDbContext<BookStoreContext>(options =>
    options.UseNpgsql(connString));
var app = builder.Build();

//app.MapBooksEndpoints();
BooksEndPoints.MapBooksEndpoints(app);

app.MigrateDb();

app.Run();
