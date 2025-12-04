namespace DBI0_2;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("=== Seede Testdaten ===\n");
        var mongo = new MongoContext();
        try
        {
            Console.WriteLine("1. Starte DB-Setup...");
            await MariaDbSetup.EnsureDatabaseAndSchemaAsync();
            Console.WriteLine("✓ DB + Tabellen OK\n");

            Console.WriteLine("2. Seede Maria 100...");
            await Seeder.SeedMariaAsync(100);
            Console.WriteLine("3. Seede Maria 1000...");
            await Seeder.SeedMariaAsync(1000);

            Console.WriteLine("4. Starte Mongo-Context...");

            Console.WriteLine("5. Seede Mongo 100...");
            await Seeder.SeedMongoAsync(mongo, 100);
            Console.WriteLine("6. Seede Mongo 1000...");
            await Seeder.SeedMongoAsync(mongo, 1000);

            Console.WriteLine("✓ Alle Daten geseedet!\n");

            Console.WriteLine("7. Starte Performance Tests...");
            await PerformanceTests.RunAllAsync(mongo);

            Console.WriteLine("✓ Tests fertig!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ FEHLER AUFGETRETEN:");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"Type: {ex.GetType().Name}");
            Console.WriteLine($"\nStack Trace:\n{ex.StackTrace}");

            if (ex.InnerException != null)
            {
                Console.WriteLine($"\nInner Exception: {ex.InnerException.Message}");
            }
        }

        await PerformanceTests.TestIndexPerformanceAsync(mongo);
        await PerformanceTests.TestAggregationAsync(mongo);
        await PerformanceTests.TestWrite100000Async(mongo);
        await PerformanceTests.TestWriteBatchAsync(mongo);

        Console.WriteLine("\nEnter zum Beenden...");
        Console.ReadLine();
    }
}
