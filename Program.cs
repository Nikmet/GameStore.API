using GameStore.API.Data;
using GameStore.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.SeedData();


var app = builder.Build();

// Configure the HTTP request pipeline. 
app.MapGamesEndpoints();

// Migrate the database on startup.
app.MigrateDb();

app.Run();
