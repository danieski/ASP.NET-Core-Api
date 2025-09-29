namespace GameStore.EndPoints;
using GameStore.Dtos;

public static class GamesEndPoints
{

const string GetGameEndPointName = "GetGame";
    private static readonly List<GameDto> games = [
        new(
        1,
        "Street Fighter",
        "Figting",
        19.99M,
        new DateOnly(2022,9,27)),
        new(
        2,
        "Fifa",
        "Sport",
        29.99M,
        new DateOnly(2020,1,1))
    ];

    public static RouteGroupBuilder MapGamesEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("games")
        .WithParameterValidation();
        group.MapGet("/", () => games);
        group.MapGet("/{id}", (int id) =>
        {
            GameDto? game = games.Find(game => game.Id == id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
        .WithName(GetGameEndPointName);

        //POST
        //Recibo un objeto CreateGameDto
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            //Creamos objeto GameDto
            //Con valores del objeto recivido CreateGameDto
            GameDto game = new(
                games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate);

            games.Add(game);

            return Results.CreatedAtRoute(GetGameEndPointName, new { id = game.Id }, game);
        });
        //.WithParameterValidation();

        // PUT
        group.MapPut("/{id}", (int id, UpdateGameDto updatedGame) =>
        {
            //Index que le introducimos
            var index = games.FindIndex(game => game.Id == id);
            //Agrega en la lista un nuevo objeto GameDto
            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );
            //Devuelve un mensaje
            return Results.NoContent();
        });

        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });
        return group;
    }
}