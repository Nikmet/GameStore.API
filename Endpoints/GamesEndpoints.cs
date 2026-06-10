using GameStore.API.DTOs;
using GameStore.API.Data;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;
namespace GameStore.API.Endpoints;

// В этом классе мы определяем все эндпоинты, связанные с играми
public static class GamesEndpoints
{
    // Константа для имени эндпоинта получения игры по ID, чтобы использовать её в других местах
    const string GetGameEndpointName = "GetGame";

    // Временное хранилище данных о играх, в реальном приложении это будет база данных
    private static readonly List<GameSummaryDTO> games = [
        new (
            1, 
            "Street fighter II", 
            "Fighting",
            19.99M, 
            new DateOnly(1992,7,15)
        ),
        new (
            2, 
            "Tanki Online", 
            "RPG",
            0, 
            new DateOnly(2009,8,20)
        ),
        new (
            3, 
            "Папины дочки на море", 
            "Бродилка",
            5.99M, 
            new DateOnly(2010,10,5)
        )
    ];

    // Метод расширения для регистрации всех эндпоинтов, связанных с играми, в приложении
    public static void MapGamesEndpoints(this WebApplication app)
    {
        // Создаем группу эндпоинтов, которые будут доступны по пути /games
        var group = app.MapGroup("/games");

        // GET /games
        group.MapGet("/", async (GameStoreContext db) =>
        {
            var games = await db.Games.Include(g => g.Genre).Select(g => new GameSummaryDTO(
                g.Id,
                g.Name,
                g.Genre!.Name,
                g.Price,
                g.ReleaseDate
            )).AsNoTracking().ToListAsync();

            if (games == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(games);
        });



        // GET /games/:id
        group.MapGet("/{id}", async (int id, GameStoreContext db) =>
        {   
            var game = await db.Games.FindAsync(id);

            if (game == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(
                new GameDetailsDTO(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate
                )
            );
        })
        .WithName(GetGameEndpointName);

        // POST /games
        group.MapPost("/", async (CreateGameDTO game, GameStoreContext db) => {
            Game newGame = new()
            {
                Name = game.Name,
                GenreId = game.GenreId,
                Price = game.Price,
                ReleaseDate = game.ReleaseDate
            };
            await db.Games.AddAsync(newGame);
            await db.SaveChangesAsync();

            GameDetailsDTO gameDto = new(
                newGame.Id,
                newGame.Name,
                newGame.GenreId,
                newGame.Price,
                newGame.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDto.Id }, gameDto);
        });

        // PUT /games/:id
        group.MapPut("/{id}", (int id, UpdateGameDTO updatedGame) => {
            int index = games.FindIndex(g => g.Id == id);
            if (index == -1)
            {
                return Results.NotFound();
            }  
            
            games[index] = new GameSummaryDTO(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = games[index].Id }, games[index]);
        });

        // Delete /games/:id
        group.MapDelete("/{id}", (int id) => {
            int index = games.FindIndex(g => g.Id == id);
            if (index == -1)
            {
                return Results.NotFound();
            }  
            
            games.RemoveAt(index);
            return Results.Ok("Game deleted successfully");
        });
    }
}
