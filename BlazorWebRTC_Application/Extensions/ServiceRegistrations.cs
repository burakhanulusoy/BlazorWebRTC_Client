using BlazorWebRTC_Application.Behaviors;
using BlazorWebRTC_Application.Services.FileServices;
using BlazorWebRTC_Application.Services.Jwt;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

namespace BlazorWebRTC_Application.Extensions
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
                options.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

            services.AddScoped<IFileService, FileService>();




            // ---------------------------------------------------------------
            // JWT
            // ---------------------------------------------------------------
            // Token ÜRETÝMÝ için: JwtService IOptions<JwtTokenOptions> ile ayarlarý okur
            services.Configure<JwtTokenOptions>(configuration.GetSection(nameof(JwtTokenOptions)));
            services.AddScoped<IJwtService, JwtService>();

            // Token DOÐRULAMASI için ayarlarý burada da okuyoruz.
            // Ayar yoksa uygulama açýlýrken net bir hatayla dursun; ilk istekte gizemli hatalar vermesin.
            var jwtOptions = configuration.GetSection(nameof(JwtTokenOptions)).Get<JwtTokenOptions>()
                ?? throw new InvalidOperationException("JwtTokenOptions ayarlarý bulunamadý (secrets.json'u kontrol edin).");

            // AddIdentity (Persistence'ta) varsayýlan olarak ÇEREZ (cookie) tabanlý giriþ kurar.
            // Burada varsayýlanlarý JWT'ye çeviriyoruz. Persistence kaydý Program.cs'te bundan ÖNCE
            // çaðrýldýðý için bizim ayarlarýmýz sonra gelip geçerli oluyor; sýra önemli.
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,               // token bizim API'miz tarafýndan mý yayýnlanmýþ?
                    ValidateAudience = true,             // token bizim frontend için mi üretilmiþ?
                    ValidateIssuerSigningKey = true,     // imza bizim Key'imizle mi atýlmýþ?
                    ValidateLifetime = true,             // süresi dolmuþ mu?
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ClockSkew = TimeSpan.Zero            // süre dolunca 5 dk tolerans yok, anýnda geçersiz
                };


                opt.Events = new JwtBearerEvents
                {
                    // Her istekte token okunmadan önce çalýþýr
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        // Sadece hub isteklerinde adresteki token'ý kullan
                        // (normal API istekleri zaten Authorization baþlýðýyla geliyor)
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                            context.Token = accessToken;

                        return Task.CompletedTask;
                    }
                };

            });










            return services;
        }
    }
}