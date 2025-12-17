using Microsoft.AspNetCore.Cors;
using WebAPI.Constants;
using WebAPI.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(builder.Configuration["AllowedHosts"]!)
        .AllowAnyHeader()
        .AllowAnyMethod());
    
    options.AddPolicy(CORSPolicy.AllowAll, policy => policy.AllowAnyHeader().AllowAnyMethod());
    
} );

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapGet("/", [EnableCors(CORSPolicy.AllowAll )] () =>"Hello World" ) ;

app.MapGet("/genre", () =>
{
    List<Genre> data =
    [
        new Genre { Id = 1, Name = "Action" },
        new Genre { Id = 2, Name = "Adventure" },
        new Genre { Id = 3, Name = "Comedy" },
        new Genre { Id = 4, Name = "Drama" },
        new Genre { Id = 5, Name = "Horror" },
        new Genre { Id = 6, Name = "Sci-Fi" },
        new Genre { Id = 7, Name = "Romance" }
    ];
    
    return Results.Ok(data);


});

app.Run();
