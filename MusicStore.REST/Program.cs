using System.Text.Encodings.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;
using MusicStore.Infrastructure.Services;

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

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MusicStore REST API",
        Version = "v1",
        Description = "Лабораторна робота №4 — ASP.NET Core Web API (трирівнева архітектура, DI, EF Core SQLite)."
    });
});

var app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    MusicStoreContext db = scope.ServiceProvider.GetRequiredService<MusicStoreContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MusicStore REST API v1");
    options.RoutePrefix = "swagger";
});

app.MapControllers();

app.Run();
