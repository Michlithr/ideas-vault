using IdeasVault.Api.Cli;
using IdeasVault.Api.Endpoints;
using IdeasVault.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealth();
app.MapControllers();

app.Run();
