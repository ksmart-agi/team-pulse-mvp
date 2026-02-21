using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamPulse.Application.Abstractions;
using TeamPulse.Application.Pulse;
using TeamPulse.Infrastructure;
using TeamPulse.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PulseDbContext>(opt =>
    opt.UseInMemoryDatabase("team-pulse"));

builder.Services.AddScoped<IPulseRepository, InMemoryPulseRepository>();
builder.Services.AddScoped<ICategoryRepository, InMemoryCategoryRepository>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetSummary.Query>());

builder.Services.AddValidatorsFromAssemblyContaining<SubmitPulse.Validator>();

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p => p
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowAnyOrigin());
});

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed categories once
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PulseDbContext>();
    if (!db.PulseCategories.Any())
    {
        db.PulseCategories.AddRange(SeedData.Categories);
        db.SaveChanges();
    }
}

var api = app.MapGroup("/api");

api.MapGet("/pulse/categories", async (IMediator mediator, CancellationToken ct) =>
{
    var res = await mediator.Send(new GetCategories.Query(), ct);
    return Results.Ok(res.Categories);
});

api.MapPost("/pulse", async (
    [FromBody] SubmitPulse.Command cmd,
    IMediator mediator,
    IValidator<SubmitPulse.Command> validator,
    CancellationToken ct) =>
{
    var validation = await validator.ValidateAsync(cmd, ct);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    try
    {
        await mediator.Send(cmd, ct);
        return Results.Ok();
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

api.MapGet("/pulse/summary", async (IMediator mediator, CancellationToken ct) =>
{
    var res = await mediator.Send(new GetSummary.Query(), ct);

    // ensure we never leak raw comments or entry IDs
    return Results.Ok(new
    {
        count = res.Count,
        averageScore = res.AverageScore,
        scores = res.Scores.ToDictionary(k => k.Key.ToString(), v => v.Value),
        categories = res.Categories.Select(c => new { id = c.Id, name = c.Name, count = c.Count })
    });
});

app.Run();
