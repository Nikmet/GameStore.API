using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Data;

public static class DataExtensions
{
    // Метод расширения для миграции базы данных при запуске приложения
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        db.Database.Migrate();
    }

    // Метод расширения для добавления начальных данных в базу данных при её настройке
    public static void SeedData(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DB_STRING_CONNECTION") ?? "Data Source=GameStore.db";
        builder.Services.AddSqlite<GameStoreContext>(
            connectionString, 
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Action" },
                        new Genre { Name = "Adventure" },
                        new Genre { Name = "RPG" },
                        new Genre { Name = "Strategy" },
                        new Genre { Name = "Sports" }
                    );

                    context.SaveChanges();
                }
            })
        ); 
    }
}
