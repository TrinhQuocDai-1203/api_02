using WebApplication1.Models;
using WebApplication1.Services;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = JwtService.GetValidationParameters();
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();


app.MapPost("/login", (LoginRequest login) =>
{
    if (login.UserName == "root" && login.Password == "Dai-1234")
    {
        var token = JwtService.GenerateJwtToken(login.UserName);
        return Results.Json(new { token });
    }

    return Results.Unauthorized();
});

app.MapGet("/hello", () =>
{
    return "Xin chào, API đang chạy!";
});


app.MapGet("/auth", [Authorize] (HttpContext context) =>
{
    return $", This Successfully verified ! WelcomBack  {context.User.Identity?.Name},";
});

app.Run("http://localhost:5170");
