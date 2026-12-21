namespace MusicStore.ConsoleApp;

public static class SynchronizationDemo
{
    public static async Task RunAllAsync()
    {
        DemonstrateLock();
        await DemonstrateSemaphoreAsync();
        DemonstrateAutoResetEvent();
        DemonstrateMutex();
    }

    // 1. Примітив синхронізації: lock (Monitor)
    private static void DemonstrateLock()
    {
        Console.WriteLine("\n[4.1] lock (Monitor) — потокобезпечне накопичення спільної суми:");
        object syncRoot = new();
        decimal totalRevenue = 0m;
        int operationsCount = 0;

        Parallel.For(0, 1000, _ =>
        {
            lock (syncRoot)
            {
                totalRevenue += 250.50m;
                operationsCount++;
            }
        });

        Console.WriteLine($"  Виконано операцій: {operationsCount} (очікувано: 1000)");
        Console.WriteLine($"  Загальна сума: {totalRevenue:N2} UAH (очікувано: {1000 * 250.50m:N2} UAH)");
    }

    // 2. Примітив синхронізації: SemaphoreSlim (обмеження одночасного доступу)
    private static async Task DemonstrateSemaphoreAsync()
    {
        Console.WriteLine("\n[4.2] SemaphoreSlim — обмеження доступу до студії прослуховування (макс. 2 потоки одночасно):");
        using SemaphoreSlim studioSemaphore = new(initialCount: 2, maxCount: 2);
        int activeVisitors = 0;
        int maxObservedConcurrent = 0;
        object maxLock = new();

        Task[] tasks = Enumerable.Range(1, 6).Select(async visitorId =>
        {
            await studioSemaphore.WaitAsync();
            try
            {
                int current = Interlocked.Increment(ref activeVisitors);
                lock (maxLock)
                {
                    if (current > maxObservedConcurrent)
                    {
                        maxObservedConcurrent = current;
                    }
                }

                Console.WriteLine($"  Відвідувач #{visitorId} зайшов у студію (активних зараз: {current})");
                await Task.Delay(80);
                int remaining = Interlocked.Decrement(ref activeVisitors);
                Console.WriteLine($"  Відвідувач #{visitorId} вийшов зі студії (активних залишилось: {remaining})");
            }
            finally
            {
                studioSemaphore.Release();
            }
        }).ToArray();

        await Task.WhenAll(tasks);
        Console.WriteLine($"  Максимальна кількість одночасних відвідувачів: {maxObservedConcurrent} (ліміт: 2)");
    }

    // 3. Примітив синхронізації: AutoResetEvent (сигналізація між потоками)
    private static void DemonstrateAutoResetEvent()
    {
        Console.WriteLine("\n[4.3] AutoResetEvent — синхронізація постачальника та приймальника партій:");
        using AutoResetEvent batchReadyEvent = new(initialState: false);
        using AutoResetEvent batchProcessedEvent = new(initialState: false);
        string currentBatch = string.Empty;

        Thread consumerThread = new(() =>
        {
            for (int i = 1; i <= 3; i++)
            {
                batchReadyEvent.WaitOne();
                Console.WriteLine($"  [Приймальник] Отримано та оброблено: {currentBatch}");
                batchProcessedEvent.Set();
            }
        });

        consumerThread.Start();

        for (int i = 1; i <= 3; i++)
        {
            currentBatch = $"Партія інструментів №{i}";
            Console.WriteLine($"  [Постачальник] Підготовлено: {currentBatch} -> сигнал AutoResetEvent.Set()");
            batchReadyEvent.Set();
            batchProcessedEvent.WaitOne();
        }

        consumerThread.Join();
    }

    // 4. Примітив синхронізації: Mutex (ексклюзивний доступ до критичної секції)
    private static void DemonstrateMutex()
    {
        Console.WriteLine("\n[4.4] Mutex — ексклюзивне оновлення журналу інвентаризації:");
        using Mutex inventoryMutex = new();
        List<string> auditLog = new();

        Parallel.For(1, 5, workerId =>
        {
            inventoryMutex.WaitOne();
            try
            {
                auditLog.Add($"Потік #{workerId} оновив запис інвентаризації");
            }
            finally
            {
                inventoryMutex.ReleaseMutex();
            }
        });

        Console.WriteLine($"  Успішно записано подій у журнал під Mutex: {auditLog.Count}");
    }
}
