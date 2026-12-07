
using NotificationService.Infrastructure.Realtime;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructure(builder.Configuration);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("NextJsPolicy"); 
app.UseAuthentication();     
app.UseAuthorization();
app.MapGet("/", () => "NotificationService is running");
app.MapHub<NotificationHub>("/hubs/notifications");
app.Run();
