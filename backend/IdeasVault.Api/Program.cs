using IdeasVault.Api.Cli;
using IdeasVault.Api.Endpoints;
using IdeasVault.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddHealth();
builder.Services.AddAuth(builder.Configuration);

var app = builder.Build();

if (args is ["create-user", ..])
{
  Environment.ExitCode = (int)await CreateUserCommand.RunAsync(app.Services, args);
  return;
}

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.MapHealth();
app.MapControllers();

app.Run();
