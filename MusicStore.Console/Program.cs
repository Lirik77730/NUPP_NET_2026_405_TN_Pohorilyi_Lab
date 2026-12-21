using System.Text;
using MusicStore.Common.Extensions;
using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Common.Services;

Console.OutputEncoding = Encoding.UTF8;

PrintHeader("ЛАБОРАТОРНА РОБОТА №1 — MUSICSTORE (.NET 9 / C#)");

// 1. Статичні поля, конструктори та методи
PrintSection("1. Статичні поля, конструктори та методи");
Console.WriteLine($"Валюта магазину (Instrument.StoreCurrency): {Instrument.StoreCurrency}");
Console.WriteLine($"Ставка ПДВ (Order.TaxRate): {Order.TaxRate:P0}");
Console.WriteLine($"Перевірка email 'ivan.petrenko@nupp.edu.ua': {Customer.IsValidEmail("ivan.petrenko@nupp.edu.ua")}");
Console.WriteLine($"Перевірка email 'invalid-email': {Customer.IsValidEmail("invalid-email")}");

// 2. Створення моделей (конструктори, наслідування, методи, методи розширення)
PrintSection("2. Моделі (наслідування, методи, методи розширення)");

var guitar1 = new Guitar("Stratocaster American Vintage", "Fender", 52000m, 1998, 6, "Вільха", true);
var guitar2 = new Guitar("Les Paul Standard", "Gibson", 68500m, 2023, 6, "Махагоні", true);
var synth1 = new Synthesizer("Juno-106", "Roland", 74000m, 1984, 61, 6, true);
var synth2 = new Synthesizer("Minilogue XD", "Korg", 29500m, 2024, 37, 4, true);

var customer1 = new Customer("Іван Петренко", "ivan.petrenko@nupp.edu.ua", "+380501112233", 5.0);
var customer2 = new Customer("Олена Коваленко", "olena.kovalenko@gmail.com", "+380672223344", 10.0);
var order1 = new Order(customer1.Id, guitar1.Price);

Console.WriteLine($"Створено інструментів (Instrument.GetTotalCreatedCount()): {Instrument.GetTotalCreatedCount()}");
Console.WriteLine();

Instrument[] createdInstruments = [guitar1, guitar2, synth1, synth2];
foreach (Instrument item in createdInstruments)
{
    Console.WriteLine(item.GetDescription());
    Console.WriteLine($"  Семпл: {item.PlaySample()}");
    Console.WriteLine($"  Каталог: {item.ToCatalogLabel()} | Вінтажний: {(item.IsVintage() ? "Так" : "Ні")} | З ПДВ: {Instrument.FormatPrice(item.CalculatePriceWithTax())}");
}

Console.WriteLine();
Console.WriteLine(customer1.GetContactCard());
Console.WriteLine(order1.GetSummary());

// 3. Делегати та події
PrintSection("3. Делегати та події");

guitar1.PriceChanged += (instrument, oldPrice, newPrice) =>
{
    Console.WriteLine($"[ПОДІЯ PriceChanged] {instrument.Brand} {instrument.Name}: {Instrument.FormatPrice(oldPrice)} -> {Instrument.FormatPrice(newPrice)}");
};

order1.StatusChanged += (order, oldStatus, newStatus) =>
{
    Console.WriteLine($"[ПОДІЯ StatusChanged] {order.OrderNumber}: '{oldStatus}' -> '{newStatus}'");
};

guitar1.ApplyDiscount(15);
order1.ChangeStatus("Оплачено");
order1.ChangeStatus("Відправлено");

// 4. Робота Generic CRUD-сервісу
PrintSection("4. Generic CRUD-сервіс (ICrudService<Instrument> та ICrudService<Customer>)");

ICrudService<Instrument> instrumentService = new CrudService<Instrument>();
ICrudService<Customer> customerService = new CrudService<Customer>();

// Create
foreach (Instrument item in createdInstruments)
{
    instrumentService.Create(item);
}
customerService.Create(customer1);
customerService.Create(customer2);
Console.WriteLine("Create: додано 4 інструменти та 2 клієнти.");

// ReadAll
Console.WriteLine("\nReadAll (інструменти):");
PrintItems(instrumentService.ReadAll());

Console.WriteLine("\nReadAll (клієнти):");
PrintItems(customerService.ReadAll());

// Read(id)
Console.WriteLine($"\nRead(id) — пошук інструмента {synth1.Id}:");
Instrument foundSynth = instrumentService.Read(synth1.Id);
Console.WriteLine($"  Знайдено: {foundSynth}");

// Update
Console.WriteLine($"\nUpdate — зміна ціни {synth2.Brand} {synth2.Name} на {Instrument.FormatPrice(27900m)}:");
synth2.Price = 27900m;
instrumentService.Update(synth2);
Console.WriteLine($"  Після Update: {instrumentService.Read(synth2.Id)}");

// Remove
Console.WriteLine($"\nRemove — видалення {guitar2.Brand} {guitar2.Name}:");
instrumentService.Remove(guitar2);
Instrument? removedCheck = instrumentService.Read(guitar2.Id);
Console.WriteLine(removedCheck is null
    ? "  Об'єкт успішно видалено (Read повернув null)."
    : $"  Помилка: об'єкт усе ще присутній: {removedCheck}");

Console.WriteLine("\nReadAll після Remove (залишилося інструментів: " + instrumentService.ReadAll().Count() + "):");
PrintItems(instrumentService.ReadAll());

// 5. Додаткове завдання — Save та Load (JSON-серіалізація)
PrintSection("5. Додаткове завдання: Save та Load (JSON-серіалізація)");

string dataDir = Path.Combine(Path.GetTempPath(), "MusicStore_Lab1_Data");
string instrumentsFile = Path.Combine(dataDir, "instruments.json");
string customersFile = Path.Combine(dataDir, "customers.json");

instrumentService.Save(instrumentsFile);
customerService.Save(customersFile);

Console.WriteLine($"Збережено інструменти у файл: {instrumentsFile}");
Console.WriteLine($"Збережено клієнтів у файл:    {customersFile}");

Console.WriteLine("\nФрагмент instruments.json (перші 22 рядки):");
string[] previewLines = File.ReadAllLines(instrumentsFile, Encoding.UTF8).Take(22).ToArray();
foreach (string line in previewLines)
{
    Console.WriteLine("  " + line);
}

ICrudService<Instrument> restoredInstruments = new CrudService<Instrument>();
ICrudService<Customer> restoredCustomers = new CrudService<Customer>();

restoredInstruments.Load(instrumentsFile);
restoredCustomers.Load(customersFile);

Console.WriteLine("\nВідновлені інструменти (restoredInstruments.ReadAll()):");
foreach (Instrument item in restoredInstruments.ReadAll())
{
    Console.WriteLine($"  ({item.GetType().Name}) {item}");
}

Console.WriteLine("\nВідновлені клієнти (restoredCustomers.ReadAll()):");
PrintItems(restoredCustomers.ReadAll());

PrintHeader("ДЕМОНСТРАЦІЮ УСПІШНО ЗАВЕРШЕНО");

static void PrintHeader(string title)
{
    string line = new string('=', 74);
    Console.WriteLine(line);
    Console.WriteLine($"  {title}");
    Console.WriteLine(line);
}

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine($"--- {title} ---");
}

static void PrintItems<T>(IEnumerable<T> items)
{
    foreach (T item in items)
    {
        Console.WriteLine($"  * {item}");
    }
}
