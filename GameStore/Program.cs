// var builder = WebApplication.CreateBuilder(args);
// var app = builder.Build();
// app.MapGet("/", () => "Hello Worldddddd!");

// app.Run();

using System.Runtime.InteropServices.JavaScript;
using GameStore.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string GetGameEndPointName = "GetGame";
const string baseEndpointName = "games";

List<GameDto> gameDtos =
[
    new (
        1,
         "Nana",
         "Mag",
        100,
        new DateOnly(1992, 7, 15)
       ),
    new (
        1,
        "Nana",
        "Action",
        100,
        new DateOnly(1992, 7, 15)
    ),
    new (
        1,
        "Nana",
        "Action",
        100,
        new DateOnly(1992, 7, 15)
    ),
    
];
// GET: /
app.MapGet("/", () => "Hello World");

// GET: /games
app.MapGet(baseEndpointName, () => gameDtos);
// app.MapGet("/games/{id}", (int id) => gameDtos[id]);
// GET: /games/1
app.MapGet("/" + baseEndpointName + "/{id}", (int id) => gameDtos.Find(games => games.Id == id))
    .WithName(GetGameEndPointName);

// POST: /games
app.MapPost(baseEndpointName, (CreateGameDto dto) =>
{
    // Map 
    GameDto gameDto = new GameDto(
        gameDtos.Count + 1,
        dto.Name,
        dto.Genre,
        dto.Price,
        dto.ReleaseDate
    );
    gameDtos.Add(gameDto);
    // return Results.Ok(gameDto);
    return Results.CreatedAtRoute(GetGameEndPointName, new { id = gameDto.Id }, gameDto);
});

// PUT: games/1
app.MapPut(baseEndpointName + "/{id}", (int id, UpdateGameDto dto) =>
{
    var index = gameDtos.FindIndex(game => game.Id == id);
    gameDtos[index] = new GameDto(
        id,
        dto.Name,
        dto.Genre,
        dto.Price,
        dto.ReleaseDate
    );
    return Results.NoContent();
});

// DELETE:
app.MapDelete(baseEndpointName + "/{id}", (int id) => gameDtos.Remove(gameDtos.Find(games => games.Id == id)));

app.Run();