using System.Text;
using System.Text.Json.Serialization;
using UserManagementAPI.Endpoints;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

var sharedToken = builder.Configuration["Authentication:SharedToken"];
if (string.IsNullOrWhiteSpace(sharedToken) || Encoding.UTF8.GetByteCount(sharedToken) < 32)
{
    throw new InvalidOperationException(
        "Configure Authentication:SharedToken with a random value of at least 32 bytes.");
}

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<ApiTokenAuthenticationMiddleware>();
app.UseStatusCodePages();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapUserEndpoints();

//app.MapGet("/api/boom", string () => throw new Exception("Test crash"));
app.Run();
