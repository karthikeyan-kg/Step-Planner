using Microsoft.EntityFrameworkCore;
using StepPlanner.API;
using StepPlanner.Application.Command;
using StepPlanner.Application.Query;
using StepPlanner.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddDbContext<AppDbContext>(o =>
        o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<CreatePlanHandler>();
builder.Services.AddScoped<AddStepHandler>();
builder.Services.AddScoped<GetPlanHandler>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGraphQL();

app.Run();
