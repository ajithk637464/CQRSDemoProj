using CQRS.Application.Common;
using CQRS.Application.Common.Interfaces;
using CQRS.Application.Common.Mappings;
using CQRS.Application.Features.Users.Commands;
using CQRS.Application.Features.Users.Queries;
using CQRS.Infrastructure.Persistence.Repositories;
using CQRS.Infrastructure.Persistence.Scaffolded.AppDbContext;
using CQRS.Infrastructure.Persistence.Scaffolded.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddAutoMapper(
    typeof(UserProfile).Assembly
    );
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
