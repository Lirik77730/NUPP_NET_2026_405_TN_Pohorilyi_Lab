using MusicStore.Common.Interfaces;
using MusicStore.Common.Models;
using MusicStore.Common.Services;

namespace MusicStore.Tests;

public class CrudServiceAsyncTests : IDisposable
{
    private readonly string _tempFilePath;

    public CrudServiceAsyncTests()
    {
        _tempFilePath = Path.Combine(
            Path.GetTempPath(),
            "MusicStore_Tests",
            $"crud_async_test_{Guid.NewGuid():N}.json");
    }

    public void Dispose()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }

    [Fact]
    public async Task CreateAsync_ValidElement_AddsElementAndReturnsTrue()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar guitar = Guitar.CreateNew();

        bool created = await service.CreateAsync(guitar);
        Instrument fetched = await service.ReadAsync(guitar.Id);

        Assert.True(created);
        Assert.NotNull(fetched);
        Assert.Equal(guitar.Id, fetched.Id);
        Assert.Equal(guitar.Name, fetched.Name);
    }

    [Fact]
    public async Task CreateAsync_NullElement_ReturnsFalse()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);

        bool created = await service.CreateAsync(null!);

        Assert.False(created);
        Assert.Empty(await service.ReadAllAsync());
    }

    [Fact]
    public async Task CreateAsync_DuplicateId_ReturnsFalse()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar guitar = Guitar.CreateNew();

        bool first = await service.CreateAsync(guitar);
        bool second = await service.CreateAsync(guitar);

        Assert.True(first);
        Assert.False(second);
        Assert.Single(await service.ReadAllAsync());
    }

    [Fact]
    public async Task ReadAsync_NonExistingId_ReturnsNull()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);

        Instrument result = await service.ReadAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task ReadAllAsync_ReturnsAllCreatedElements()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar guitar = Guitar.CreateNew();
        Synthesizer synth = Synthesizer.CreateNew();

        await service.CreateAsync(guitar);
        await service.CreateAsync(synth);

        List<Instrument> all = (await service.ReadAllAsync()).ToList();

        Assert.Equal(2, all.Count);
        Assert.Contains(all, item => item.Id == guitar.Id);
        Assert.Contains(all, item => item.Id == synth.Id);
    }

    [Fact]
    public async Task ReadAllAsync_Pagination_ReturnsExpectedSlicesWithoutOverlap()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        for (int i = 0; i < 12; i++)
        {
            await service.CreateAsync(Guitar.CreateNew());
        }

        List<Instrument> page1 = (await service.ReadAllAsync(page: 1, amount: 5)).ToList();
        List<Instrument> page2 = (await service.ReadAllAsync(page: 2, amount: 5)).ToList();
        List<Instrument> page3 = (await service.ReadAllAsync(page: 3, amount: 5)).ToList();
        List<Instrument> page4 = (await service.ReadAllAsync(page: 4, amount: 5)).ToList();

        Assert.Equal(5, page1.Count);
        Assert.Equal(5, page2.Count);
        Assert.Equal(2, page3.Count);
        Assert.Empty(page4);

        HashSet<Guid> combinedIds = page1.Concat(page2).Concat(page3).Select(x => x.Id).ToHashSet();
        Assert.Equal(12, combinedIds.Count);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(1, 0)]
    [InlineData(1, -3)]
    public async Task ReadAllAsync_InvalidPaginationArguments_ThrowsArgumentOutOfRangeException(int page, int amount)
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.ReadAllAsync(page, amount));
    }

    [Fact]
    public async Task UpdateAsync_ExistingElement_UpdatesValueAndReturnsTrue()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar guitar = Guitar.CreateNew();
        await service.CreateAsync(guitar);

        guitar.Price = 55555.55m;
        guitar.Name = "Updated Strat";
        bool updated = await service.UpdateAsync(guitar);
        Instrument fetched = await service.ReadAsync(guitar.Id);

        Assert.True(updated);
        Assert.Equal(55555.55m, fetched.Price);
        Assert.Equal("Updated Strat", fetched.Name);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingElement_ReturnsFalse()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar ghost = Guitar.CreateNew();

        bool updated = await service.UpdateAsync(ghost);

        Assert.False(updated);
    }

    [Fact]
    public async Task RemoveAsync_ExistingElement_RemovesAndReturnsTrue()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Synthesizer synth = Synthesizer.CreateNew();
        await service.CreateAsync(synth);

        bool removed = await service.RemoveAsync(synth);
        Instrument afterRemove = await service.ReadAsync(synth.Id);

        Assert.True(removed);
        Assert.Null(afterRemove);
    }

    [Fact]
    public async Task RemoveAsync_NonExistingElement_ReturnsFalse()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Synthesizer ghost = Synthesizer.CreateNew();

        bool removed = await service.RemoveAsync(ghost);

        Assert.False(removed);
    }

    [Fact]
    public async Task Enumerable_SupportsForeachAndLinqAggregations()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        await service.CreateAsync(new Guitar("G1", "Fender", 10000m, 2000, 6, "Вільха", true));
        await service.CreateAsync(new Guitar("G2", "Gibson", 30000m, 2010, 6, "Махагоні", true));
        await service.CreateAsync(new Synthesizer("S1", "Korg", 20000m, 2020, 61, 8, true));

        int foreachCount = 0;
        foreach (Instrument _ in service)
        {
            foreachCount++;
        }

        Assert.Equal(3, foreachCount);
        Assert.Equal(10000m, service.Min(i => i.Price));
        Assert.Equal(30000m, service.Max(i => i.Price));
        Assert.Equal(20000m, service.Average(i => i.Price));
    }

    [Fact]
    public async Task SaveAsync_PersistsPolymorphicDataAndCanBeLoadedBack()
    {
        var service = new CrudServiceAsync<Instrument>(_tempFilePath);
        Guitar guitar = new("Stratocaster", "Fender", 45000m, 2005, 6, "Вільха", true);
        Synthesizer synth = new("Juno-106", "Roland", 70000m, 1984, 61, 6, true);

        await service.CreateAsync(guitar);
        await service.CreateAsync(synth);

        bool saved = await service.SaveAsync();
        Assert.True(saved);
        Assert.True(File.Exists(_tempFilePath));

        var loadedService = new CrudServiceAsync<Instrument>(_tempFilePath);
        bool loaded = await loadedService.LoadAsync();
        Assert.True(loaded);

        Guitar? restoredGuitar = await loadedService.ReadAsync(guitar.Id) as Guitar;
        Synthesizer? restoredSynth = await loadedService.ReadAsync(synth.Id) as Synthesizer;

        Assert.NotNull(restoredGuitar);
        Assert.Equal("Вільха", restoredGuitar!.BodyMaterial);
        Assert.Equal(6, restoredGuitar.StringsCount);

        Assert.NotNull(restoredSynth);
        Assert.Equal(61, restoredSynth!.KeysCount);
        Assert.Equal(6, restoredSynth.Polyphony);
    }

    [Fact]
    public async Task ParallelCreateAsync_IsThreadSafeFor1000Items()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        const int count = 1000;

        Parallel.For(0, count, i =>
        {
            Instrument item = i % 2 == 0 ? Guitar.CreateNew() : Synthesizer.CreateNew();
            bool ok = service.CreateAsync(item).GetAwaiter().GetResult();
            Assert.True(ok);
        });

        IEnumerable<Instrument> all = await service.ReadAllAsync();
        Assert.Equal(count, all.Count());
    }

    [Fact]
    public async Task ConcurrentSaveAsync_DoesNotThrowFileAccessConflict()
    {
        ICrudServiceAsync<Instrument> service = new CrudServiceAsync<Instrument>(_tempFilePath);
        for (int i = 0; i < 50; i++)
        {
            await service.CreateAsync(Guitar.CreateNew());
        }

        Task<bool>[] saveTasks = Enumerable.Range(0, 8)
            .Select(_ => service.SaveAsync())
            .ToArray();

        bool[] results = await Task.WhenAll(saveTasks);

        Assert.All(results, Assert.True);
        Assert.True(File.Exists(_tempFilePath));
    }
}
