using Serilog;
using SpotifyApi.API.Extensions;
using SpotifyApi.API.Middleware;
var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
builder.Host.UseSerilog();
builder.Services.AddInfra(builder.Configuration);
builder.Services.AddAppServices();
builder.Services.AddJwt(builder.Configuration);
builder.Services.AddSwaggerJwt();
builder.Services.AddControllers();
var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
if(app.Environment.IsDevelopment()){app.UseSwagger(); app.UseSwaggerUI();}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
