using System.Text;
using Microsoft.EntityFrameworkCore;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Infrastructure.Data;
using MusicStore.Infrastructure.Models;
using MusicStore.Infrastructure.Repositories;
using MusicStore.Infrastructure.Services;
using MusicStore.Nosql.Models;
using MusicStore.Nosql.Repositories;

Console.OutputEncoding = Encoding.UTF8;

PrintHeader("ЛАБОРАТОРНА РОБОТА №3 — ENTITY FRAMEWORK CORE (SQLite) + NOSQL (LiteDB)");

string sqlitePath = MusicStoreContext.ResolveDatabasePath("musicstore.db");
string nosqlPath = MusicStoreContext.ResolveDatabasePath("musicstore_nosql.db");

DbContextOptions<MusicStoreContext> dbOptions = new DbContextOptionsBuilder<MusicStoreContext>()
    .UseSqlite($"Data Source={sqlitePath}")
    .Options;

await using var context = new MusicStoreContext(dbOptions);
await context.Database.MigrateAsync();

// Очищення перед повторним запуском демонстрації, щоб у БД завжди був чистий набір даних
context.Orders.RemoveRange(context.Orders);
context.CustomerProfiles.RemoveRange(context.CustomerProfiles);
context.Customers.RemoveRange(context.Customers);
context.Instruments.RemoveRange(context.Instruments);
await context.SaveChangesAsync();

IRepository<InstrumentModel> instrumentRepo = new Repository<InstrumentModel>(context);
IRepository<CustomerModel> customerRepo = new Repository<CustomerModel>(context);
IRepository<OrderModel> orderRepo = new Repository<OrderModel>(context);

ICrudServiceAsync<Instrument> instrumentService = MusicStoreDbServiceFactory.CreateInstrumentService(context, instrumentRepo);
ICrudServiceAsync<Customer> customerService = MusicStoreDbServiceFactory.CreateCustomerService(context, customerRepo);

// 1. Робота оновленого ICrudServiceAsync<Instrument> із реляційною БД (TPT: Instruments -> Guitars / Synthesizers)
PrintSection("1. CRUD-сервіс поверх EF Core Repository (TPT: Instruments, Guitars, Synthesizers)");

var guitar1 = new Guitar("Stratocaster American Vintage", "Fender", 52000m, 1998, 6, "Вільха", true);
var guitar2 = new Guitar("Les Paul Standard", "Gibson", 68500m, 2023, 6, "Махагоні", true);
var guitar3 = new Guitar("214ce Acoustic", "Taylor", 41200m, 2022, 6, "Палісандр", false);
var synth1 = new Synthesizer("Juno-106", "Roland", 74000m, 1984, 61, 6, true);
var synth2 = new Synthesizer("Minilogue XD", "Korg", 29500m, 2024, 37, 4, true);
var tempGuitar = new Guitar("Temporary Demo", "Yamaha", 15000m, 2021, 6, "Липа", true);

foreach (Instrument item in new Instrument[] { guitar1, guitar2, guitar3, synth1, synth2, tempGuitar })
{
    await instrumentService.CreateAsync(item);
}
await instrumentService.SaveAsync();
Console.WriteLine($"CreateAsync + SaveAsync: збережено 6 інструментів у SQLite ({sqlitePath}).");

// ReadAsync
Instrument foundSynth = await instrumentService.ReadAsync(synth1.Id);
Console.WriteLine($"\nReadAsync({synth1.Id}):");
Console.WriteLine($"  {foundSynth}");

// UpdateAsync
synth2.Price = 27900m;
await instrumentService.UpdateAsync(synth2);
await instrumentService.SaveAsync();
Instrument updatedSynth = await instrumentService.ReadAsync(synth2.Id);
Console.WriteLine($"\nUpdateAsync + SaveAsync для Korg Minilogue XD:");
Console.WriteLine($"  Нова ціна в БД: {Instrument.FormatPrice(updatedSynth.Price)}");

// RemoveAsync
bool removed = await instrumentService.RemoveAsync(tempGuitar);
await instrumentService.SaveAsync();
Console.WriteLine($"\nRemoveAsync + SaveAsync для '{tempGuitar.Name}': видалено = {removed}");

// Пагінація ReadAllAsync(page, amount)
Console.WriteLine("\nReadAllAsync(page: 1, amount: 3):");
foreach (Instrument item in await instrumentService.ReadAllAsync(page: 1, amount: 3))
{
    Console.WriteLine($"  * {item}");
}

Console.WriteLine("\nReadAllAsync(page: 2, amount: 3):");
foreach (Instrument item in await instrumentService.ReadAllAsync(page: 2, amount: 3))
{
    Console.WriteLine($"  * {item}");
}

// 2. Демонстрація реляційних зв'язків 1:1, 1:N та M:N
PrintSection("2. Реляційні зв'язки: 1:1 (Customer-Profile), 1:N (Customer-Orders), M:N (Orders-Instruments)");

var customer1 = new Customer("Іван Погорілий", "ivan.pohorilyi@nupp.edu.ua", "+380501112233", 5.0);
var customer2 = new Customer("Олена Коваленко", "olena.kovalenko@gmail.com", "+380672223344", 10.0);
var customer3 = new Customer("Максим Бондар", "maksym.bondar@ukr.net", "+380933334455", 0.0);

foreach (Customer c in new[] { customer1, customer2, customer3 })
{
    await customerService.CreateAsync(c);
}
await customerService.SaveAsync();

List<CustomerModel> dbCustomers = (await customerRepo.GetAllAsync()).OrderBy(c => c.Id).ToList();
List<InstrumentModel> dbInstruments = (await instrumentRepo.GetAllAsync()).OrderBy(i => i.Id).ToList();

// 1:1 — профілі клієнтів
dbCustomers[0].Profile = new CustomerProfileModel
{
    ShippingAddress = "м. Полтава, просп. Віталія Грицаєнка, 24",
    LoyaltyCardNumber = "MS-GOLD-0001",
    PreferredGenre = "Rock / Blues"
};
dbCustomers[1].Profile = new CustomerProfileModel
{
    ShippingAddress = "м. Київ, вул. Хрещатик, 15",
    LoyaltyCardNumber = "MS-PLAT-0002",
    PreferredGenre = "Synthwave / Ambient"
};
dbCustomers[2].Profile = new CustomerProfileModel
{
    ShippingAddress = "м. Львів, вул. Городоцька, 42",
    LoyaltyCardNumber = "MS-BASE-0003",
    PreferredGenre = "Acoustic Folk"
};

// 1:N (у клієнта 1 — два замовлення) + M:N (у замовленнях кілька інструментів, інструмент може входити в кілька замовлень)
var order1 = new OrderModel
{
    OrderNumber = "ORD-2026-2001",
    Customer = dbCustomers[0],
    Status = "Оплачено",
    CreatedAt = DateTime.UtcNow.AddDays(-2),
    Instruments = new List<InstrumentModel> { dbInstruments[0], dbInstruments[3] }
};
order1.TotalAmount = order1.Instruments.Sum(i => i.Price);

var order2 = new OrderModel
{
    OrderNumber = "ORD-2026-2002",
    Customer = dbCustomers[0],
    Status = "Відправлено",
    CreatedAt = DateTime.UtcNow.AddDays(-1),
    Instruments = new List<InstrumentModel> { dbInstruments[2] }
};
order2.TotalAmount = order2.Instruments.Sum(i => i.Price);

var order3 = new OrderModel
{
    OrderNumber = "ORD-2026-2003",
    Customer = dbCustomers[1],
    Status = "Нове",
    CreatedAt = DateTime.UtcNow,
    Instruments = new List<InstrumentModel> { dbInstruments[1], dbInstruments[3], dbInstruments[4] }
};
order3.TotalAmount = order3.Instruments.Sum(i => i.Price);

await orderRepo.AddAsync(order1);
await orderRepo.AddAsync(order2);
await orderRepo.AddAsync(order3);
await context.SaveChangesAsync();

List<CustomerModel> loadedCustomers = await context.Customers
    .Include(c => c.Profile)
    .Include(c => c.Orders)
        .ThenInclude(o => o.Instruments)
    .OrderBy(c => c.Id)
    .ToListAsync();

foreach (CustomerModel c in loadedCustomers)
{
    Console.WriteLine($"Клієнт #{c.Id}: {c.FullName} ({c.Email})");
    if (c.Profile is not null)
    {
        Console.WriteLine($"  [1:1 Профіль] Картка: {c.Profile.LoyaltyCardNumber} | Жанр: {c.Profile.PreferredGenre} | Адреса: {c.Profile.ShippingAddress}");
    }

    Console.WriteLine($"  [1:N Замовлення] Кількість: {c.Orders.Count}");
    foreach (OrderModel o in c.Orders)
    {
        string itemsList = string.Join(", ", o.Instruments.Select(i => $"{i.Brand} {i.Name}"));
        Console.WriteLine($"    - {o.OrderNumber} | Статус: {o.Status} | Сума: {Instrument.FormatPrice(o.TotalAmount)} | [M:N Інструменти]: {itemsList}");
    }
}

// 3. Додаткове завдання: MusicStore.Nosql (LiteDB IRepository<T>)
PrintSection("3. Додаткове завдання: NoSQL-репозиторій (MusicStore.Nosql / LiteDB)");

using var nosqlRepo = new LiteDbRepository<NoSqlInstrumentDocument>(nosqlPath, "instruments");
nosqlRepo.ClearCollection();

var doc1 = new NoSqlInstrumentDocument
{
    ExternalId = guitar1.Id,
    InstrumentType = "Guitar",
    Brand = guitar1.Brand,
    Name = guitar1.Name,
    Price = guitar1.Price,
    ManufactureYear = guitar1.ManufactureYear,
    Tags = ["vintage", "electric", "fender-usa"],
    Specs = new Dictionary<string, string>
    {
        ["Strings"] = "6",
        ["BodyMaterial"] = "Вільха",
        ["Pickups"] = "SSS Single-Coil"
    }
};

var doc2 = new NoSqlInstrumentDocument
{
    ExternalId = synth1.Id,
    InstrumentType = "Synthesizer",
    Brand = synth1.Brand,
    Name = synth1.Name,
    Price = synth1.Price,
    ManufactureYear = synth1.ManufactureYear,
    Tags = ["analog", "vintage", "midi", "polyphonic"],
    Specs = new Dictionary<string, string>
    {
        ["Keys"] = "61",
        ["Polyphony"] = "6 voices",
        ["Chorus"] = "Built-in Analog BBD"
    }
};

var doc3 = new NoSqlInstrumentDocument
{
    ExternalId = synth2.Id,
    InstrumentType = "Synthesizer",
    Brand = synth2.Brand,
    Name = synth2.Name,
    Price = synth2.Price,
    ManufactureYear = synth2.ManufactureYear,
    Tags = ["hybrid", "compact", "studio"],
    Specs = new Dictionary<string, string>
    {
        ["Keys"] = "37",
        ["Polyphony"] = "4 voices",
        ["MultiEngine"] = "Digital Oscillator"
    }
};

await nosqlRepo.AddAsync(doc1);
await nosqlRepo.AddAsync(doc2);
await nosqlRepo.AddAsync(doc3);

// Перевірка GetByIdAsync та Update у NoSQL
NoSqlInstrumentDocument fetchedDoc = await nosqlRepo.GetByIdAsync(doc3.Id);
fetchedDoc.Tags.Add("bestseller");
await nosqlRepo.Update(fetchedDoc);

Console.WriteLine($"NoSQL БД (LiteDB): {nosqlPath}");
foreach (NoSqlInstrumentDocument doc in await nosqlRepo.GetAllAsync())
{
    Console.WriteLine($"  * {doc}");
}

// Експортуємо актуальний JSON-дамп NoSQL-документів у Temp для PDF-звіту
string nosqlDumpFile = Path.Combine(Path.GetTempPath(), "MusicStore_Lab3_NoSqlDump.json");
string dumpJson = "[\n" + string.Join(",\n", nosqlRepo.ExportRawDocumentsAsJson()) + "\n]";
File.WriteAllText(nosqlDumpFile, dumpJson, Encoding.UTF8);

Console.WriteLine("\nПриклад BSON/JSON-документа з LiteDB (перший документ):");
Console.WriteLine(nosqlRepo.ExportRawDocumentsAsJson().First());

PrintHeader("ДЕМОНСТРАЦІЮ ЛАБОРАТОРНОЇ РОБОТИ №3 ЗАВЕРШЕНО");

static void PrintHeader(string title)
{
    string line = new string('=', 78);
    Console.WriteLine(line);
    Console.WriteLine($"  {title}");
    Console.WriteLine(line);
}

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine($"--- {title} ---");
}
