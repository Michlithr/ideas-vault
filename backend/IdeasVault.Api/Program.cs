using IdeasVault.Api.Cli;
using IdeasVault.Api.Features.Health;
using IdeasVault.Api.Infrastructure.Auth;
using IdeasVault.Api.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHealth();
builder.Services.AddAuth(builder.Configuration);

var app = builder.Build();

if (args is ["create-user", ..])
{
  Environment.ExitCode = (int)await CreateUserCommand.RunAsync(app.Services, args);
  return;
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.MapHealth();
app.MapControllers();

app.Run();
