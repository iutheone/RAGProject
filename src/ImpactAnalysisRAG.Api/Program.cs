using ImpactAnalysisRAG.Application;
using ImpactAnalysisRAG.Application.Features.Chat;
using ImpactAnalysisRAG.Application.Models;
using ImpactAnalysisRAG.Infrastructure;
using ImpactAnalysisRAG.Worker;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddWorker();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/api/chat", async (ChatRequest request, IMediator mediator, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Question))
    {
        return Results.BadRequest(new { error = "Question is required." });
    }

    var response = await mediator.Send(new ChatQuery(request.Question), cancellationToken);
    return Results.Ok(response);
})
.WithName("Chat")
.WithOpenApi();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("Health")
    .WithOpenApi();

app.Run();
