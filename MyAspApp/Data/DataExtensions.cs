using System;
using Microsoft.EntityFrameworkCore;

namespace MyAspApp.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        //сколько жить будет
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BookStoreContext>();
        dbContext.Database.Migrate();
    }
}
