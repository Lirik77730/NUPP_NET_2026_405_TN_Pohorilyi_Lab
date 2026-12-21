using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;
using MusicStore.Infrastructure.Services;
using MusicStore.REST.Data;
using MusicStore.REST.Services;

var builder = WebApplication.CreateBuilder(args);

string dbPath = MusicStoreContext.ResolveDatabasePath("musicstore.db");

// Dependency Injection: DbContext, Generic Repository, Generic Async CRUD Services
builder.Services.AddDbContext<MusicStoreContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<ICrudServiceAsync<Instrument>>(sp =>
    MusicStoreDbServiceFactory.CreateInstrumentService(
        sp.GetRequiredService<MusicStoreContext>(),
        sp.GetRequiredService<IRepository<InstrumentModel>>()));

builder.Services.AddScoped<ICrudServiceAsync<Guitar>>(sp =>
    MusicStoreDbServiceFactory.CreateGuitarService(
        sp.GetRequiredService<MusicStoreContext>(),
        sp.GetRequiredService<IRepository<GuitarModel>>()));

builder.Services.AddScoped<ICrudServiceAsync<Synthesizer>>(sp =>
    MusicStoreDbServiceFactory.CreateSynthesizerService(
        sp.GetRequiredService<MusicStoreContext>(),
        sp.GetRequiredService<IRepository<SynthesizerModel>>()));

builder.Services.AddScoped<ICrudServiceAsync<Customer>>(sp =>
    MusicStoreDbServiceFactory.CreateCustomerService(
        sp.GetRequiredService<MusicStoreContext>(),
        sp.GetRequiredService<IRepository<CustomerModel>>()));

builder.Services.AddScoped<JwtTokenService>();

// ASP.NET Core Identity + Ролі + вбудовані Identity API Endpoints
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<MusicStoreContext>()
    .AddSignInManager()
    .AddApiEndpoints();

// Автентифікація: підтримка як JWT Bearer (/api/auth/login), так і Identity Bearer (/identity/login)
string jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing in configuration.");
string jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MusicStore.REST";
string jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MusicStore.Clients";

const string smartBearerScheme = "SmartBearer";

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = smartBearerScheme;
        options.DefaultChallengeScheme = smartBearerScheme;
        options.DefaultForbidScheme = smartBearerScheme;
    })
    .AddPolicyScheme(smartBearerScheme, "JWT or Identity Bearer", options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            string? authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                string token = authHeader["Bearer ".Length..].Trim();
                if (token.Count(c => c == '.') == 2)
                {
                    return JwtBearerDefaults.AuthenticationScheme;
                }

                return IdentityConstants.BearerScheme;
            }

            return JwtBearerDefaults.AuthenticationScheme;
        };
    })
    .AddBearerToken(IdentityConstants.BearerScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type =>
        type.Namespace?.StartsWith("Microsoft.AspNetCore.Identity") == true
            ? $"Identity{type.Name}"
            : type.Name);

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MusicStore REST API (Identity + JWT + Roles)",
        Version = "v1",
        Description = "Лабораторна робота №5 — ASP.NET Core Identity, Bearer/JWT автентифікація та рольова авторизація (Customer, Manager, Admin)."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введіть токен (JWT із /api/auth/login або Bearer із /identity/login) без префіксу 'Bearer '."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    MusicStoreContext db = scope.ServiceProvider.GetRequiredService<MusicStoreContext>();
    await db.Database.MigrateAsync();
}

await IdentitySeeder.SeedAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MusicStore REST API v1");
    options.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();

// Вбудовані ендпоінти ASP.NET Core Identity (/identity/register, /identity/login, /identity/refresh, ...)
app.MapGroup("/identity")
    .WithTags("Identity (Built-in)")
    .MapIdentityApi<ApplicationUser>();

app.MapControllers();

app.Run();
