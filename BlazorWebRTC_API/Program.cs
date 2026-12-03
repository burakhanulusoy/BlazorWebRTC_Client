using BlazorWebRTC_API.CustomMiddlewares;
using BlazorWebRTC_API.Hubs;
using BlazorWebRTC_API.Notifiers;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Extensions;
using BlazorWebRTC_Infrastructure.Extensions;
using BlazorWebRTC_Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddPersistenceServices(builder.Configuration)
                .AddApplicationServices(builder.Configuration)
                .AddInfrastructureServices();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorWebRTC_Policy", policy =>
    {
        // İzin verilen adresler: localhost + Visual Studio Dev Tunnels (*.devtunnels.ms)
        // Canlıya çıkmayan, geliştirme amaçlı bir proje için uygun bir kural.
        policy.SetIsOriginAllowed(origin =>
        {
            var host = new Uri(origin).Host;
            return host == "localhost" || host.EndsWith(".devtunnels.ms");
        })
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();   // SignalR için gerekli
    });
});

builder.Services.AddScoped<IChatNotifier, ChatNotifier>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<CustomExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("BlazorWebRTC_Policy");


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// Hub'ın adresi: https://localhost:7170/hubs/user
app.MapHub<UserHub>("/hubs/user");
app.Run();
