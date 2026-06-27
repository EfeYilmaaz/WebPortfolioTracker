using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WebPortfolioTracker.Application.Behaviors;
using WebPortfolioTracker.WebApi.Middlewares;
using WebPortfolioTracker.Application.Features.Assets.Commands.AddAsset;
using WebPortfolioTracker.Application.Features.Assets.Commands.CreateAsset;
using WebPortfolioTracker.Application.Features.Auth.Commands.Login;
using WebPortfolioTracker.Application.Features.Auth.Commands.Register;
using WebPortfolioTracker.Application.Features.Portfolios.Commands.CreatePortfolio;
using WebPortfolioTracker.Application.Features.Portfolios.Queries.GetPortfolio;
using WebPortfolioTracker.Application.Features.Transactions.Commands.AddTransaction;
using WebPortfolioTracker.Application.Features.Transactions.Queries.GetTransactions;
using WebPortfolioTracker.Application.Interfaces;
using WebPortfolioTracker.Domain.Enums;
using WebPortfolioTracker.Infrastructure.Persistence;
using WebPortfolioTracker.Infrastructure.Repositories;
using WebPortfolioTracker.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ── EF Core + PostgreSQL ────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Dependency Injection ────────────────────────────────────────────
builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();
builder.Services.AddScoped<IAssetRepository, AssetRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
// builder.Services.AddScoped<ILivePriceService, FakeLivePriceService>();
builder.Services.AddScoped<ILivePriceService, RealLivePriceService>();
builder.Services.AddScoped<IJwtProvider, JwtProvider>();

// ── MediatR ─────────────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreatePortfolioCommand).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// ── FluentValidation ────────────────────────────────────────────────
builder.Services.AddValidatorsFromAssembly(typeof(AddTransactionCommand).Assembly);

// ── OpenAPI / Swagger ───────────────────────────────────────────────
builder.Services.AddOpenApi();

// ── Exception Handling ─────────────────────────────────────────────
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// ── Authentication & Authorization ────────────────────────────────────
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options => { options.AddPolicy("AllowAll", policy => { policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); }); });

var app = builder.Build();

// ── HTTP Pipeline ───────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

// ── Minimal API Endpoints ───────────────────────────────────────────
var portfolios = app.MapGroup("/api/portfolios").RequireAuthorization();

portfolios.MapPost("/", async (CreatePortfolioCommand command, ISender sender) =>
{
    var portfolioId = await sender.Send(command);
    return Results.Created($"/api/portfolios/{portfolioId}", new { id = portfolioId });
});

portfolios.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
{
    var result = await sender.Send(new GetPortfolioQuery(id));
    return result is not null ? Results.Ok(result) : Results.NotFound();
});

// ── Transaction Endpoints ───────────────────────────────────────────
var transactions = app.MapGroup("/api/transactions").RequireAuthorization();

transactions.MapPost("/", async (AddTransactionCommand command, ISender sender) =>
{
    var transactionId = await sender.Send(command);
    return Results.Created($"/api/transactions/{transactionId}", new { id = transactionId });
});

app.MapPost("/api/assets", async (CreateAssetCommand command, ISender sender) =>
{
    var assetId = await sender.Send(command);
    return Results.Created($"/api/assets/{assetId}", new { id = assetId });
}).RequireAuthorization();

transactions.MapGet("/portfolio/{portfolioId:guid}", async (Guid portfolioId, ISender sender) =>
{
    var result = await sender.Send(new GetTransactionsQuery(portfolioId));
    return Results.Ok(result);
});

// ── Auth Endpoints ──────────────────────────────────────────────────
var auth = app.MapGroup("/api/auth");

auth.MapPost("/register", async (RegisterCommand command, ISender sender) =>
{
    var userId = await sender.Send(command);
    return Results.Created($"/api/users/{userId}", new { id = userId });
});

auth.MapPost("/login", async (LoginCommand command, ISender sender) =>
{
    var token = await sender.Send(command);
    return Results.Ok(new { token });
});

app.Run();
