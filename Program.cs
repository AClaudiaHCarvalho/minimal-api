var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/", (MinimalApi.DTOs.LoginDTO logindto)) =>
{
    if (logindto.Email == "admin@teste.com" && logindto.Senha == "123456")
    {
        return Results.Ok("Login com sucesso");
    }
    return Results.Unauthorized();
};

app.Run();


