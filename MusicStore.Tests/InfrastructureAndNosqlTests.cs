using Microsoft.EntityFrameworkCore;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;
using MusicStore.Infrastructure.Services;
using MusicStore.Nosql.Models;
using MusicStore.Nosql.Repositories;

namespace MusicStore.Tests;

public class InfrastructureAndNosqlTests : IDisposable
{
    private readonly string _sqliteFile;
    private readonly string _nosqlFile;

    public InfrastructureAndNosqlTests()
    {
        string dir = Path.Combine(Path.GetTempPath(), "MusicStore_Lab3_Tests");
        Directory.CreateDirectory(dir);
        string suffix = Guid.NewGuid().ToString("N");
        _sqliteFile = Path.Combine(dir, $"test_{suffix}.db");
        _nosqlFile = Path.Combine(dir, $"test_nosql_{suffix}.db");
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (File.Exists(_sqliteFile))
        {
            File.Delete(_sqliteFile);
        }

        if (File.Exists(_nosqlFile))
        {
            File.Delete(_nosqlFile);
        }
    }

    private MusicStoreContext CreateContext()
    {
        DbContextOptions<MusicStoreContext> options = new DbContextOptionsBuilder<MusicStoreContext>()
            .UseSqlite($"Data Source={_sqliteFile}")
            .Options;
        var ctx = new MusicStoreContext(options);
        ctx.Database.Migrate();
        return ctx;
    }

    [Fact]
    public async Task DbCrudServiceAsync_CreateReadUpdateRemove_PersistsTptModelsInSqlite()
    {
        await using MusicStoreContext context = CreateContext();
        IRepository<InstrumentModel> repo = new Repository<InstrumentModel>(context);
        ICrudServiceAsync<Instrument> service = MusicStoreDbServiceFactory.CreateInstrumentService(context, repo);

        Guitar guitar = new("Stratocaster", "Fender", 50000m, 2001, 6, "Вільха", true);
        Synthesizer synth = new("Juno-106", "Roland", 70000m, 1984, 61, 6, true);

        Assert.True(await service.CreateAsync(guitar));
        Assert.True(await service.CreateAsync(synth));
        Assert.True(await service.SaveAsync());

        Instrument readGuitar = await service.ReadAsync(guitar.Id);
        Assert.IsType<Guitar>(readGuitar);
        Assert.Equal("Вільха", ((Guitar)readGuitar).BodyMaterial);

        guitar.Price = 47500m;
        Assert.True(await service.UpdateAsync(guitar));
        Assert.True(await service.SaveAsync());
        Assert.Equal(47500m, (await service.ReadAsync(guitar.Id)).Price);

        Assert.True(await service.RemoveAsync(synth));
        Assert.True(await service.SaveAsync());
        Assert.Single(await service.ReadAllAsync());
    }

    [Fact]
    public async Task EfContext_SupportsOneToOne_OneToMany_AndManyToManyRelationships()
    {
        await using (MusicStoreContext seedCtx = CreateContext())
        {
            var guitar = new GuitarModel
            {
                Name = "Les Paul",
                Brand = "Gibson",
                Price = 65000m,
                ManufactureYear = 2022,
                StringsCount = 6,
                BodyMaterial = "Махагоні",
                IsElectric = true
            };
            var customer = new CustomerModel
            {
                FullName = "Тестовий Клієнт",
                Email = "test@nupp.edu.ua",
                Phone = "+380501234567",
                DiscountPercent = 5,
                Profile = new CustomerProfileModel
                {
                    ShippingAddress = "м. Полтава",
                    LoyaltyCardNumber = "CARD-01",
                    PreferredGenre = "Jazz"
                }
            };
            var order = new OrderModel
            {
                OrderNumber = "ORD-TEST-1",
                Customer = customer,
                TotalAmount = 65000m,
                Status = "Нове",
                Instruments = new List<InstrumentModel> { guitar }
            };

            seedCtx.Orders.Add(order);
            await seedCtx.SaveChangesAsync();
        }

        await using MusicStoreContext verifyCtx = CreateContext();
        CustomerModel loaded = await verifyCtx.Customers
            .Include(c => c.Profile)
            .Include(c => c.Orders)
                .ThenInclude(o => o.Instruments)
            .SingleAsync();

        Assert.NotNull(loaded.Profile);
        Assert.Equal("CARD-01", loaded.Profile!.LoyaltyCardNumber);
        Assert.Single(loaded.Orders);
        Assert.Single(loaded.Orders.First().Instruments);
        Assert.IsType<GuitarModel>(loaded.Orders.First().Instruments.First());
    }

    [Fact]
    public async Task LiteDbRepository_SupportsFullCrudOperations()
    {
        using var repo = new LiteDbRepository<NoSqlInstrumentDocument>(_nosqlFile, "instruments");
        var doc = new NoSqlInstrumentDocument
        {
            InstrumentType = "Guitar",
            Brand = "Ibanez",
            Name = "RG550",
            Price = 39000m,
            ManufactureYear = 2023,
            Tags = ["electric", "rock"]
        };

        await repo.AddAsync(doc);
        Assert.True(doc.Id > 0);

        NoSqlInstrumentDocument fetched = await repo.GetByIdAsync(doc.Id);
        Assert.NotNull(fetched);
        Assert.Equal("RG550", fetched.Name);

        fetched.Price = 36500m;
        await repo.Update(fetched);
        Assert.Equal(36500m, (await repo.GetByIdAsync(doc.Id)).Price);

        await repo.Delete(fetched);
        Assert.Empty(await repo.GetAllAsync());
    }
}
