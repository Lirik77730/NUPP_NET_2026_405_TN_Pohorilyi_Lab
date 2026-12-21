using System.Diagnostics;
using System.Text;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Common.Services;
using MusicStore.ConsoleApp;

Console.OutputEncoding = Encoding.UTF8;

PrintHeader("ЛАБОРАТОРНА РОБОТА №2 — БАГАТОПОТОКОВІСТЬ, ASYNC, IENUMERABLE, LINQ");

string outputDir = Path.Combine(Path.GetTempPath(), "MusicStore_Lab2_Data");
string instrumentsFile = Path.Combine(outputDir, "instruments_async.json");

ICrudServiceAsync<Instrument> instrumentService = new CrudServiceAsync<Instrument>(instrumentsFile);

// 1. Паралельне створення понад 1000 об'єктів за допомогою Parallel.For та CreateNew()
PrintSection("1. Паралельна генерація 1200 об'єктів (Parallel.For + CreateNew + CreateAsync)");

const int totalCount = 1200;
int createdSuccessCount = 0;
Stopwatch sw = Stopwatch.StartNew();

Parallel.For(0, totalCount, i =>
{
    Instrument instrument = (i % 2 == 0)
        ? Guitar.CreateNew()
        : Synthesizer.CreateNew();

    bool added = instrumentService.CreateAsync(instrument).GetAwaiter().GetResult();
    if (added)
    {
        Interlocked.Increment(ref createdSuccessCount);
    }
});

sw.Stop();
IEnumerable<Instrument> allInstruments = await instrumentService.ReadAllAsync();
Console.WriteLine($"Паралельно створено об'єктів: {createdSuccessCount} (у сервісі: {allInstruments.Count()}) за {sw.ElapsedMilliseconds} мс");

// 2. LINQ-аналітика (Min, Max, Average, Where, OrderBy, Aggregate) напряму через IEnumerable<T>
PrintSection("2. LINQ-статистика (Min, Max, Average) для згенерованої колекції");

decimal minPrice = instrumentService.Min(i => i.Price);
decimal maxPrice = instrumentService.Max(i => i.Price);
decimal avgPrice = instrumentService.Average(i => i.Price);

int minYear = instrumentService.Min(i => i.ManufactureYear);
int maxYear = instrumentService.Max(i => i.ManufactureYear);
double avgYear = instrumentService.Average(i => i.ManufactureYear);

decimal totalCatalogValue = instrumentService.Aggregate(0m, (acc, item) => acc + item.Price);

Console.WriteLine($"Усі інструменти ({instrumentService.Count()} шт.):");
Console.WriteLine($"  Ціна:          Min = {Instrument.FormatPrice(minPrice)} | Max = {Instrument.FormatPrice(maxPrice)} | Avg = {Instrument.FormatPrice(avgPrice)}");
Console.WriteLine($"  Рік випуску:   Min = {minYear} | Max = {maxYear} | Avg = {avgYear:F1}");
Console.WriteLine($"  Сумарна вартість каталогу (Aggregate): {Instrument.FormatPrice(totalCatalogValue)}");

List<Guitar> guitars = instrumentService.OfType<Guitar>().ToList();
Console.WriteLine($"\nГітари ({guitars.Count} шт.):");
Console.WriteLine($"  Ціна:          Min = {Instrument.FormatPrice(guitars.Min(g => g.Price))} | Max = {Instrument.FormatPrice(guitars.Max(g => g.Price))} | Avg = {Instrument.FormatPrice(guitars.Average(g => g.Price))}");
Console.WriteLine($"  К-ть струн:    Min = {guitars.Min(g => g.StringsCount)} | Max = {guitars.Max(g => g.StringsCount)} | Avg = {guitars.Average(g => g.StringsCount):F2}");

List<Synthesizer> synths = instrumentService.OfType<Synthesizer>().ToList();
Console.WriteLine($"\nСинтезатори ({synths.Count} шт.):");
Console.WriteLine($"  Ціна:          Min = {Instrument.FormatPrice(synths.Min(s => s.Price))} | Max = {Instrument.FormatPrice(synths.Max(s => s.Price))} | Avg = {Instrument.FormatPrice(synths.Average(s => s.Price))}");
Console.WriteLine($"  Клавіші:       Min = {synths.Min(s => s.KeysCount)} | Max = {synths.Max(s => s.KeysCount)} | Avg = {synths.Average(s => s.KeysCount):F1}");
Console.WriteLine($"  Поліфонія:     Min = {synths.Min(s => s.Polyphony)} | Max = {synths.Max(s => s.Polyphony)} | Avg = {synths.Average(s => s.Polyphony):F1}");

// 3. Пагінація та базові асинхронні CRUD-операції + SaveAsync
PrintSection("3. Пагінація (ReadAllAsync(page, amount)), CRUD та асинхронне збереження SaveAsync");

IEnumerable<Instrument> page1 = await instrumentService.ReadAllAsync(page: 1, amount: 3);
Console.WriteLine("Сторінка 1 (по 3 елементи):");
foreach (Instrument item in page1)
{
    Console.WriteLine($"  * {item}");
}

IEnumerable<Instrument> page2 = await instrumentService.ReadAllAsync(page: 2, amount: 3);
Console.WriteLine("\nСторінка 2 (по 3 елементи):");
foreach (Instrument item in page2)
{
    Console.WriteLine($"  * {item}");
}

Instrument firstItem = page1.First();
decimal oldPrice = firstItem.Price;
firstItem.Price = 99999.99m;
bool updated = await instrumentService.UpdateAsync(firstItem);
Instrument readBack = await instrumentService.ReadAsync(firstItem.Id);
Console.WriteLine($"\nUpdateAsync: {updated} | Ціна змінена з {Instrument.FormatPrice(oldPrice)} на {Instrument.FormatPrice(readBack.Price)}");

Instrument extraCustomerCheck = Guitar.CreateNew();
await instrumentService.CreateAsync(extraCustomerCheck);
bool removed = await instrumentService.RemoveAsync(extraCustomerCheck);
Console.WriteLine($"CreateAsync + RemoveAsync тимчасового елемента: видалено = {removed}");

bool saved = await instrumentService.SaveAsync();
FileInfo fileInfo = new(instrumentsFile);
Console.WriteLine($"\nSaveAsync(): {saved}");
Console.WriteLine($"Файл збережено: {instrumentsFile} ({fileInfo.Length:N0} байт)");

var reloadedService = new CrudServiceAsync<Instrument>(instrumentsFile);
bool loaded = await reloadedService.LoadAsync();
Console.WriteLine($"Перевірка LoadAsync(): {loaded} | Відновлено об'єктів: {reloadedService.Count()}");

// 4. Примітиви синхронізації
PrintSection("4. Приклади використання примітивів синхронізації");
await SynchronizationDemo.RunAllAsync();

PrintHeader("ДЕМОНСТРАЦІЮ ЛАБОРАТОРНОЇ РОБОТИ №2 ЗАВЕРШЕНО");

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
