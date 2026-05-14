using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Vault.Application.Common.Interfaces;
using Vault.Application.Files.Commands;
using Vault.Application.Vaults.Queries;
using Vault.Infrastructure.Persistence;
using Vault.Infrastructure.Search;
using Vault.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration).WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddSingleton<IObjectStorageProvider>(_ => new LocalObjectStorageProvider(Path.Combine(AppContext.BaseDirectory, "storage")));
builder.Services.AddSingleton<ISearchIndex, OpenSearchIndex>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetDashboardQuery).Assembly));
builder.Services.AddApiVersioning(options => options.DefaultApiVersion = new ApiVersion(1));
builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.MapGet("/api/v1/dashboard", async (IMediator mediator, CancellationToken ct) =>
    await mediator.Send(new GetDashboardQuery(Guid.Empty), ct));

app.MapPost("/api/v1/uploads/multipart", async (StartMultipartUploadCommand command, IMediator mediator, CancellationToken ct) =>
    await mediator.Send(command, ct));

app.Run();
