using Projectboard.Application.Dtos;
using Projectboard.Application.Features.Auth.Commands.RegisterUser;
using Projectboard.Application.Features.Auth.Queries.Login;
using Projectboard.Application.Features.Board.Commands.AddColumn;
using Projectboard.Application.Features.Board.Commands.CreateBoard;
using Projectboard.Application.Features.Board.Commands.DeleteBoard;
using Projectboard.Application.Features.Board.Commands.RenameBoard;
using Projectboard.Infrastructure.Cqs;
using Projectboard.Tools.CommandQuerySeparation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ICommandDispatcher, CommandDispatcher>();
builder.Services.AddScoped<IQueryDispatcher, QueryDispatcher>();

//Register + Login
builder.Services.AddScoped<ICommandHandler<RegisterUserCommand, AuthResultDto>, RegisterUserHandler>();
builder.Services.AddScoped<IQueryHandler<LoginQuery, AuthResultDto>,LoginHandler>();

builder.Services.AddScoped<ICommandHandler<CreateBoardCommand, Guid>, CreateBoardHandler>();
builder.Services.AddScoped<ICommandHandler<RenameBoardCommand>, RenameBoardHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteBoardCommand>, DeleteBoardHandler>();

builder.Services.AddScoped<ICommandHandler<AddColumnCommand>, AddColumnHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
