using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MusicStore.Infrastructure.Models;

namespace MusicStore.Infrastructure.Data;

public class MusicStoreContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<InstrumentModel> Instruments => Set<InstrumentModel>();
    public DbSet<GuitarModel> Guitars => Set<GuitarModel>();
    public DbSet<SynthesizerModel> Synthesizers => Set<SynthesizerModel>();
    public DbSet<CustomerModel> Customers => Set<CustomerModel>();
    public DbSet<CustomerProfileModel> CustomerProfiles => Set<CustomerProfileModel>();
    public DbSet<OrderModel> Orders => Set<OrderModel>();

    public MusicStoreContext(DbContextOptions<MusicStoreContext> options)
        : base(options)
    {
    }

    public static string ResolveDatabasePath(string fileName = "musicstore.db")
    {
        DirectoryInfo? dir = new(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "MusicStore.sln")))
            {
                return Path.Combine(dir.FullName, fileName);
            }

            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, fileName);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName).HasMaxLength(150);
            entity.Property(u => u.PreferredInstrumentType).HasMaxLength(80);
        });

        // Наслідування: Таблиця на тип (Table-per-Type / TPT)
        modelBuilder.Entity<InstrumentModel>(entity =>
        {
            entity.UseTptMappingStrategy();
            entity.ToTable("Instruments");
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => i.ExternalId).IsUnique();
            entity.Property(i => i.Name).IsRequired().HasMaxLength(150);
            entity.Property(i => i.Brand).IsRequired().HasMaxLength(100);
            entity.Property(i => i.Price).HasPrecision(18, 2);
            entity.Property(i => i.ManufactureYear).IsRequired();
        });

        modelBuilder.Entity<GuitarModel>(entity =>
        {
            entity.ToTable("Guitars");
            entity.Property(g => g.BodyMaterial).IsRequired().HasMaxLength(80);
            entity.Property(g => g.StringsCount).IsRequired();
        });

        modelBuilder.Entity<SynthesizerModel>(entity =>
        {
            entity.ToTable("Synthesizers");
            entity.Property(s => s.KeysCount).IsRequired();
            entity.Property(s => s.Polyphony).IsRequired();
        });

        // Клієнт + зв'язки 1:1 (Profile) та 1:N (Orders)
        modelBuilder.Entity<CustomerModel>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.ExternalId).IsUnique();
            entity.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Phone).IsRequired().HasMaxLength(30);

            // Зв'язок один-до-одного (1:1)
            entity.HasOne(c => c.Profile)
                .WithOne(p => p.Customer)
                .HasForeignKey<CustomerProfileModel>(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Зв'язок один-до-багатьох (1:N)
            entity.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CustomerProfileModel>(entity =>
        {
            entity.ToTable("CustomerProfiles");
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.CustomerId).IsUnique();
            entity.Property(p => p.ShippingAddress).IsRequired().HasMaxLength(250);
            entity.Property(p => p.LoyaltyCardNumber).IsRequired().HasMaxLength(40);
            entity.Property(p => p.PreferredGenre).IsRequired().HasMaxLength(80);
        });

        // Замовлення + зв'язок багато-до-багатьох (M:N) із InstrumentModel
        modelBuilder.Entity<OrderModel>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(o => o.Id);
            entity.HasIndex(o => o.ExternalId).IsUnique();
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(o => o.Status).IsRequired().HasMaxLength(50);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);

            // Зв'язок багато-до-багатьох (M:N) через проміжну таблицю OrderInstruments
            entity.HasMany(o => o.Instruments)
                .WithMany(i => i.Orders)
                .UsingEntity<Dictionary<string, object>>(
                    "OrderInstruments",
                    right => right.HasOne<InstrumentModel>()
                        .WithMany()
                        .HasForeignKey("InstrumentId")
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left.HasOne<OrderModel>()
                        .WithMany()
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("OrderInstruments");
                        join.HasKey("OrderId", "InstrumentId");
                    });
        });
    }
}

public class MusicStoreContextFactory : IDesignTimeDbContextFactory<MusicStoreContext>
{
    public MusicStoreContext CreateDbContext(string[] args)
    {
        string dbPath = MusicStoreContext.ResolveDatabasePath();
        DbContextOptionsBuilder<MusicStoreContext> optionsBuilder = new();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        return new MusicStoreContext(optionsBuilder.Options);
    }
}
