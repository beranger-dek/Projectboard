using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Projectboard.Application.Dtos;
using Projectboard.Application.Features.Auth.Commands.RegisterUser;
using Projectboard.Application.Features.Auth.Queries.Login;
using Projectboard.Application.Features.Board.Commands.AddCard;
using Projectboard.Application.Features.Board.Commands.AddColumn;
using Projectboard.Application.Features.Board.Commands.AssignUserToCard;
using Projectboard.Application.Features.Board.Commands.CreateBoard;
using Projectboard.Application.Features.Board.Commands.DeleteBoard;
using Projectboard.Application.Features.Board.Commands.DeleteCard;
using Projectboard.Application.Features.Board.Commands.DeleteColumn;
using Projectboard.Application.Features.Board.Commands.MoveCard;
using Projectboard.Application.Features.Board.Commands.RenameBoard;
using Projectboard.Application.Features.Board.Commands.RenameColumn;
using Projectboard.Application.Features.Board.Commands.UnassignUserFromCard;
using Projectboard.Application.Features.Board.Commands.UpdateCard;
using Projectboard.Application.Features.Board.Queries.GetBoardById;
using Projectboard.Application.Features.Board.Queries.GetBoardForUser;
using Projectboard.Application.Features.Users.Queries.GetAllUsers;
using Projectboard.Application.Interfaces;
using Projectboard.Infrastructure.Cqs;
using Projectboard.Infrastructure.Data;
using Projectboard.Infrastructure.Data.Repositories;
using Projectboard.Infrastructure.Security;
using Projectboard.Infrastructure.Notifications;
using Projectboard.Tools.CommandQuerySeparation;
using System.Text;
using Projectboard.Application.Features.Board.Commands.CreateBoardInvite;
using Projectboard.Application.Features.Board.Commands.RespondToInvite;
using Projectboard.Application.Features.Board.Queries.GetPendingInvitesForUser;
using Projectboard.Application.Features.Board.Queries.GetBoardMembers;
using Projectboard.Application.Features.Board.Commands.AddComment;
using Projectboard.Application.Features.Board.Commands.DeleteComment;
using Projectboard.Application.Features.Board.Commands.SeedDemoBoard;
using Projectboard.Application.Features.Users.Commands.UpdateProfile;
using Projectboard.Application.Features.Users.Commands.UpdateNotificationPreferences;
using Projectboard.Application.Features.Users.Queries.GetUpcomingCardsForUser;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter: Bearer {your token}",
    });

    options.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
    {
        [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBoardRepository, BoardRepository>();
builder.Services.AddScoped<IBoardInviteRepository, BoardInviteRepository>();

// Security
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Notifications — dev/demo sender that logs instead of actually sending;
// swap for a real provider (SendGrid, SMTP...) before going to production.
builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();

// CQS dispatchers
builder.Services.AddScoped<ICommandDispatcher, CommandDispatcher>();
builder.Services.AddScoped<IQueryDispatcher, QueryDispatcher>();

// Handlers — one line per feature, grows as we add more
builder.Services.AddScoped<ICommandHandler<RegisterUserCommand, AuthResultDto>, RegisterUserHandler>();
builder.Services.AddScoped<IQueryHandler<LoginQuery, AuthResultDto>, LoginHandler>();
builder.Services.AddScoped<ICommandHandler<CreateBoardCommand, Guid>, CreateBoardHandler>();
builder.Services.AddScoped<ICommandHandler<RenameBoardCommand>, RenameBoardHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteBoardCommand>, DeleteBoardHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllUsersQuery, List<Projectboard.Application.Dtos.UserDto>>, GetAllUsersHandler>();
builder.Services.AddScoped<IQueryHandler<GetBoardsForUserQuery, List<Projectboard.Application.Dtos.BoardSummaryDto>>, GetBoardsForUserHandler>();
builder.Services.AddScoped<IQueryHandler<GetBoardByIdQuery, Projectboard.Application.Dtos.BoardDetailDto>, GetBoardByIdHandler>();
builder.Services.AddScoped<ICommandHandler<AddColumnCommand, Guid>, AddColumnHandler>();
builder.Services.AddScoped<ICommandHandler<RenameColumnCommand>, RenameColumnHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteColumnCommand>, DeleteColumnHandler>();
builder.Services.AddScoped<ICommandHandler<AddCardCommand, Guid>, AddCardHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteCardCommand>, DeleteCardHandler>();
builder.Services.AddScoped<ICommandHandler<MoveCardCommand>, MoveCardHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateCardCommand>, UpdateCardHandler>();
builder.Services.AddScoped<ICommandHandler<AssignUserToCardCommand>, AssignUserToCardHandler>();
builder.Services.AddScoped<ICommandHandler<UnassignUserFromCardCommand>, UnassignUserFromCardHandler>();
builder.Services.AddScoped<ICommandHandler<CreateBoardInviteCommand>, CreateBoardInviteHandler>();
builder.Services.AddScoped<IQueryHandler<GetPendingInvitesForUserQuery, List<Projectboard.Application.Dtos.InviteDto>>, GetPendingInvitesForUserHandler>();
builder.Services.AddScoped<ICommandHandler<RespondToInviteCommand>, RespondToInviteHandler>();
builder.Services.AddScoped<IQueryHandler<GetBoardMembersQuery, List<Projectboard.Application.Dtos.UserDto>>, GetBoardMembersHandler>();
builder.Services.AddScoped<ICommandHandler<AddCommentCommand, Guid>, AddCommentHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteCommentCommand>, DeleteCommentHandler>();
builder.Services.AddScoped<ICommandHandler<SeedDemoBoardCommand, Guid>, SeedDemoBoardHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateProfileCommand>, UpdateProfileHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateNotificationPreferencesCommand>, UpdateNotificationPreferencesHandler>();
builder.Services.AddScoped<IQueryHandler<GetUpcomingCardsForUserQuery, List<Projectboard.Application.Dtos.UpcomingCardDto>>, GetUpcomingCardsForUserHandler>();

// JWT auth
var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!)),
        };
    });
builder.Services.AddAuthorization();

// CORS — allow the Angular dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngularDev");
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
