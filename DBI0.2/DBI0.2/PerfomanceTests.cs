using MySqlConnector;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace DBI0_2;

public static class PerformanceTests
{
    private static readonly Random Rnd = new Random();

    public static async Task RunAllAsync(MongoContext mongo)
    {
        Console.WriteLine("\n╔════════════════════════════════════╗");
        Console.WriteLine("║     PERFORMANCE TESTS (CRUD)       ║");
        Console.WriteLine("╚════════════════════════════════════╝\n");

        await TestWrite100Maria();
        await TestWrite100Mongo(mongo);

        await TestWrite1000Maria();
        await TestWrite1000Mongo(mongo);

        
        await TestReadNoFilterMaria();
        await TestReadNoFilterMongo(mongo);

        await TestReadWithFilterMaria();
        await TestReadWithFilterMongo(mongo);

        await TestReadWithFilterProjectionMaria();
        await TestReadWithFilterProjectionMongo(mongo);

        await TestReadWithFilterProjectionSortMaria();
        await TestReadWithFilterProjectionSortMongo(mongo);

        await TestUpdateMaria();
        await TestUpdateMongo(mongo);

        await TestDeleteMaria();
        await TestDeleteMongo(mongo);

        Console.WriteLine("\n✓ Alle Tests fertig!");
    }


    private static async Task TestWrite100Maria()
    {
        Console.WriteLine("📊 [WRITE 100] MariaDB");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var values = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");
        }

        var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
        var cmd = new MySqlCommand(sql, connection);
        await cmd.ExecuteNonQueryAsync();

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }

    private static async Task TestWrite100Mongo(MongoContext mongo)
    {
        Console.WriteLine("📊 [WRITE 100] MongoDB");

        var sw = Stopwatch.StartNew();
        var ausleihungen = new List<Ausleihe>();

        for (int i = 0; i < 100; i++)
        {
            ausleihungen.Add(new Ausleihe
            {
                BenutzerId = Rnd.Next(1, 11).ToString(),
                BuchId = Rnd.Next(1, 11).ToString(),
                AusleihDatum = DateTime.Now,
                RueckgabeDatum = null,
                IstZurueckgegeben = false
            });
        }

        await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }

    private static async Task TestWrite1000Maria()
    {
        Console.WriteLine("📊 [WRITE 1000] MariaDB");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var values = new List<string>();
        for (int i = 0; i < 1000; i++)
        {
            values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");
        }

        var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
        var cmd = new MySqlCommand(sql, connection);
        await cmd.ExecuteNonQueryAsync();

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }

    private static async Task TestWrite1000Mongo(MongoContext mongo)
    {
        Console.WriteLine("📊 [WRITE 1000] MongoDB");

        var sw = Stopwatch.StartNew();
        var ausleihungen = new List<Ausleihe>();

        for (int i = 0; i < 1000; i++)
        {
            ausleihungen.Add(new Ausleihe
            {
                BenutzerId = Rnd.Next(1, 11).ToString(),
                BuchId = Rnd.Next(1, 11).ToString(),
                AusleihDatum = DateTime.Now,
                RueckgabeDatum = null,
                IstZurueckgegeben = false
            });
        }

        await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }
public static async Task TestWriteBatchAsync(MongoContext mongo)
{
    Console.WriteLine("\n╔════════════════════════════════════╗");
    Console.WriteLine("║  WRITE-TEST 2: BATCH-INSERT        ║");
    Console.WriteLine("╚════════════════════════════════════╝\n");

    var cs = MariaDbSetup.ConnectionString;

    Console.WriteLine("📊 [BATCH WRITE 100] MariaDB");
    var sw = Stopwatch.StartNew();
    await using var connection = new MySqlConnection(cs);
    await connection.OpenAsync();

    var values = new List<string>();
    for (int i = 0; i < 100; i++)
        values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");

    var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
    var cmd = new MySqlCommand(sql, connection);
    await cmd.ExecuteNonQueryAsync();
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [BATCH WRITE 100] MongoDB");
    sw = Stopwatch.StartNew();
    var ausleihungen = new List<Ausleihe>();
    for (int i = 0; i < 100; i++)
        ausleihungen.Add(new Ausleihe
        {
            BenutzerId = Rnd.Next(1, 11).ToString(),
            BuchId = Rnd.Next(1, 11).ToString(),
            AusleihDatum = DateTime.Now,
            RueckgabeDatum = null,
            IstZurueckgegeben = false
        });
    await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [BATCH WRITE 1000] MariaDB");
    sw = Stopwatch.StartNew();
    await using var connection2 = new MySqlConnection(cs);
    await connection2.OpenAsync();

    values = new List<string>();
    for (int i = 0; i < 1000; i++)
        values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");

    sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
    cmd = new MySqlCommand(sql, connection2);
    await cmd.ExecuteNonQueryAsync();
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [BATCH WRITE 1000] MongoDB");
    sw = Stopwatch.StartNew();
    ausleihungen = new List<Ausleihe>();
    for (int i = 0; i < 1000; i++)
        ausleihungen.Add(new Ausleihe
        {
            BenutzerId = Rnd.Next(1, 11).ToString(),
            BuchId = Rnd.Next(1, 11).ToString(),
            AusleihDatum = DateTime.Now,
            RueckgabeDatum = null,
            IstZurueckgegeben = false
        });
    await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [BATCH WRITE 100.000] MariaDB");
    sw = Stopwatch.StartNew();
    await using var connection3 = new MySqlConnection(cs);
    await connection3.OpenAsync();

    values = new List<string>();
    for (int i = 0; i < 100000; i++)
    {
        values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");

        if (values.Count >= 500 || i == 99999)
        {
            sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
            cmd = new MySqlCommand(sql, connection3);
            await cmd.ExecuteNonQueryAsync();
            values.Clear();
        }
    }
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [BATCH WRITE 100.000] MongoDB");
    sw = Stopwatch.StartNew();
    ausleihungen = new List<Ausleihe>();
    for (int i = 0; i < 100000; i++)
    {
        ausleihungen.Add(new Ausleihe
        {
            BenutzerId = Rnd.Next(1, 11).ToString(),
            BuchId = Rnd.Next(1, 11).ToString(),
            AusleihDatum = DateTime.Now,
            RueckgabeDatum = null,
            IstZurueckgegeben = false
        });

        if (ausleihungen.Count >= 1000 || i == 99999)
        {
            await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
            ausleihungen.Clear();
        }
    }
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
}



    private static async Task TestReadNoFilterMaria()
    {
        Console.WriteLine("📖 [READ - NO FILTER] MariaDB");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand("SELECT * FROM Ausleihung;", connection);
        var reader = await cmd.ExecuteReaderAsync();
        int count = 0;
        while (await reader.ReadAsync()) count++;

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadNoFilterMongo(MongoContext mongo)
    {
        Console.WriteLine("📖 [READ - NO FILTER] MongoDB");

        var sw = Stopwatch.StartNew();
        var result = await mongo.Ausleihungen.FindAsync(_ => true);
        var list = await result.ToListAsync();
        var count = list.Count;
        sw.Stop();

        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterMaria()
    {
        Console.WriteLine("📖 [READ - FILTER] MariaDB (BenutzerId = 5)");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand("SELECT * FROM Ausleihung WHERE BenutzerId = 5;", connection);
        var reader = await cmd.ExecuteReaderAsync();
        int count = 0;
        while (await reader.ReadAsync()) count++;

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterMongo(MongoContext mongo)
    {
        Console.WriteLine("📖 [READ - FILTER] MongoDB (BenutzerId = 5)");

        var sw = Stopwatch.StartNew();
        var result = await mongo.Ausleihungen.FindAsync(x => x.BenutzerId == "5");
        var list = await result.ToListAsync();
        var count = list.Count;
        sw.Stop();

        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterProjectionMaria()
    {
        Console.WriteLine("📖 [READ - FILTER + PROJECTION] MariaDB");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand("SELECT BuchId, AusleihDatum FROM Ausleihung WHERE BenutzerId = 5;", connection);
        var reader = await cmd.ExecuteReaderAsync();
        int count = 0;
        while (await reader.ReadAsync()) count++;

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterProjectionMongo(MongoContext mongo)
    {
        Console.WriteLine("📖 [READ - FILTER + PROJECTION] MongoDB");

        var sw = Stopwatch.StartNew();
        var options = new FindOptions<Ausleihe>
        {
            Projection = new ProjectionDefinitionBuilder<Ausleihe>()
                .Include(x => x.BuchId)
                .Include(x => x.AusleihDatum)
        };
        var result = await mongo.Ausleihungen.FindAsync(x => x.BenutzerId == "5", options);
        var list = await result.ToListAsync();
        var count = list.Count;
        sw.Stop();

        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterProjectionSortMaria()
    {
        Console.WriteLine("📖 [READ - FILTER + PROJECTION + SORT] MariaDB");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand(
            "SELECT BuchId, AusleihDatum FROM Ausleihung WHERE BenutzerId = 5 ORDER BY AusleihDatum DESC;",
            connection
        );
        var reader = await cmd.ExecuteReaderAsync();
        int count = 0;
        while (await reader.ReadAsync()) count++;

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }

    private static async Task TestReadWithFilterProjectionSortMongo(MongoContext mongo)
    {
        Console.WriteLine("📖 [READ - FILTER + PROJECTION + SORT] MongoDB");

        var sw = Stopwatch.StartNew();
        var options = new FindOptions<Ausleihe>
        {
            Projection = new ProjectionDefinitionBuilder<Ausleihe>()
                .Include(x => x.BuchId)
                .Include(x => x.AusleihDatum),
            Sort = new SortDefinitionBuilder<Ausleihe>().Descending(x => x.AusleihDatum)
        };
        var result = await mongo.Ausleihungen.FindAsync(x => x.BenutzerId == "5", options);
        var list = await result.ToListAsync();
        var count = list.Count;
        sw.Stop();

        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms (Ergebnisse: {count})\n");
    }


    private static async Task TestUpdateMaria()
    {
        Console.WriteLine("✏️  [UPDATE] MariaDB (setze IstZurueckgegeben = 1)");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand(
            "UPDATE Ausleihung SET IstZurueckgegeben = 1, RueckgabeDatum = NOW() WHERE BenutzerId = 3 LIMIT 10;",
            connection
        );
        await cmd.ExecuteNonQueryAsync();

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }

    private static async Task TestUpdateMongo(MongoContext mongo)
    {
        Console.WriteLine("✏️  [UPDATE] MongoDB (setze IstZurueckgegeben = true)");

        var sw = Stopwatch.StartNew();
        var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "3");
        var update = Builders<Ausleihe>.Update
            .Set(x => x.IstZurueckgegeben, true)
            .Set(x => x.RueckgabeDatum, DateTime.Now);

        await mongo.Ausleihungen.UpdateManyAsync(filter, update);

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }


    private static async Task TestDeleteMaria()
    {
        Console.WriteLine("🗑️  [DELETE] MariaDB (lösche BenutzerId = 7)");
        var cs = MariaDbSetup.ConnectionString;

        var sw = Stopwatch.StartNew();
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        var cmd = new MySqlCommand("DELETE FROM Ausleihung WHERE BenutzerId = 7 LIMIT 10;", connection);
        await cmd.ExecuteNonQueryAsync();

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }

    private static async Task TestDeleteMongo(MongoContext mongo)
    {
        Console.WriteLine("🗑️  [DELETE] MongoDB (lösche BenutzerId = 7)");

        var sw = Stopwatch.StartNew();
        var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "7");
        await mongo.Ausleihungen.DeleteManyAsync(filter);

        sw.Stop();
        Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
    }
    public static async Task TestIndexPerformanceAsync(MongoContext mongo)
    {
        Console.WriteLine("\n╔════════════════════════════════════╗");
        Console.WriteLine("║    BONUS: INDEX PERFORMANCE        ║");
        Console.WriteLine("╚════════════════════════════════════╝\n");

        Console.WriteLine("📊 [READ - FILTER] MongoDB OHNE Index (BenutzerId = 5)");
        var sw = Stopwatch.StartNew();
        var result1 = await mongo.Ausleihungen.FindAsync(x => x.BenutzerId == "5");
        var list1 = await result1.ToListAsync();
        sw.Stop();
        var timeWithoutIndex = sw.ElapsedMilliseconds;
        Console.WriteLine($"   ⏱️  {timeWithoutIndex} ms (Ergebnisse: {list1.Count})\n");

        Console.WriteLine("🔧 Erstelle Index auf 'BenutzerId'...");
        var indexModel = new CreateIndexModel<Ausleihe>(
            Builders<Ausleihe>.IndexKeys.Ascending(x => x.BenutzerId)
        );
        await mongo.Ausleihungen.Indexes.CreateOneAsync(indexModel);
        Console.WriteLine("   ✓ Index erstellt.\n");

        Console.WriteLine("📊 [READ - FILTER] MongoDB MIT Index (BenutzerId = 5)");
        sw = Stopwatch.StartNew();
        var result2 = await mongo.Ausleihungen.FindAsync(x => x.BenutzerId == "5");
        var list2 = await result2.ToListAsync();
        sw.Stop();
        var timeWithIndex = sw.ElapsedMilliseconds;
        Console.WriteLine($"   ⏱️  {timeWithIndex} ms (Ergebnisse: {list2.Count})\n");

        var improvement = ((double)(timeWithoutIndex - timeWithIndex) / timeWithoutIndex) * 100;
        Console.WriteLine($"📈 Verbesserung: {improvement:F1}%");
        Console.WriteLine($"   Vorher: {timeWithoutIndex} ms");
        Console.WriteLine($"   Nachher: {timeWithIndex} ms\n");
    }
public static async Task TestAggregationAsync(MongoContext mongo)
{
    Console.WriteLine("\n╔════════════════════════════════════╗");
    Console.WriteLine("║    BONUS: AGGREGATION QUERY        ║");
    Console.WriteLine("╚════════════════════════════════════╝\n");

    Console.WriteLine("📊 [AGGREGATION] MariaDB - Zähle Ausleihen pro Benutzer");
    var cs = MariaDbSetup.ConnectionString;
    
    var sw = Stopwatch.StartNew();
    await using var connection = new MySqlConnection(cs);
    await connection.OpenAsync();
    
    var cmd = new MySqlCommand(
        "SELECT BenutzerId, COUNT(*) as AusleihCount FROM Ausleihung GROUP BY BenutzerId ORDER BY AusleihCount DESC LIMIT 5;",
        connection
    );
    var reader = await cmd.ExecuteReaderAsync();
    var results = new List<(string BenutzerId, int Count)>();
    while (await reader.ReadAsync())
    {
        results.Add((reader.GetInt32(0).ToString(), reader.GetInt32(1)));
    }
    sw.Stop();
    
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms");
    Console.WriteLine("   Top 5:");
    foreach (var (id, count) in results)
    {
        Console.WriteLine($"      Benutzer {id}: {count} Ausleihen");
    }
    Console.WriteLine();

    Console.WriteLine("📊 [AGGREGATION] MongoDB - Zähle Ausleihen pro Benutzer");
    
    sw = Stopwatch.StartNew();
    var pipeline = new[]
    {
        new BsonDocument("$group", new BsonDocument
        {
            { "_id", "$BenutzerId" },
            { "AusleihCount", new BsonDocument("$sum", 1) }
        }),
        new BsonDocument("$sort", new BsonDocument("AusleihCount", -1)),
        new BsonDocument("$limit", 5)
    };
    
    var aggregateResult = await mongo.Ausleihungen.AggregateAsync<BsonDocument>(pipeline);
    var mongoResults = await aggregateResult.ToListAsync();
    sw.Stop();
    
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms");
    Console.WriteLine("   Top 5:");
    foreach (var doc in mongoResults)
    {
        var benutzerId = doc["_id"].AsString;
        var count = doc["AusleihCount"].AsInt32;
        Console.WriteLine($"      Benutzer {benutzerId}: {count} Ausleihen");
    }
    Console.WriteLine();
}
public static async Task TestWrite100000Async(MongoContext mongo)
{
    Console.WriteLine("\n📊 [WRITE 100.000] MariaDB");
    var cs = MariaDbSetup.ConnectionString;

    var sw = Stopwatch.StartNew();
    await using var connection = new MySqlConnection(cs);
    await connection.OpenAsync();

    var values = new List<string>();
    for (int i = 0; i < 100000; i++)
    {
        values.Add($"({Rnd.Next(1, 11)}, {Rnd.Next(1, 11)}, NOW(), NULL, 0)");
        
        if (values.Count >= 500 || i == 99999)
        {
            var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + string.Join(", ", values);
            var cmd = new MySqlCommand(sql, connection);
            await cmd.ExecuteNonQueryAsync();
            values.Clear();
        }
    }
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");

    Console.WriteLine("📊 [WRITE 100.000] MongoDB");

    sw = Stopwatch.StartNew();
    var ausleihungen = new List<Ausleihe>();

    for (int i = 0; i < 100000; i++)
    {
        ausleihungen.Add(new Ausleihe
        {
            BenutzerId = Rnd.Next(1, 11).ToString(),
            BuchId = Rnd.Next(1, 11).ToString(),
            AusleihDatum = DateTime.Now,
            RueckgabeDatum = null,
            IstZurueckgegeben = false
        });
        
        if (ausleihungen.Count >= 1000 || i == 99999)
        {
            await mongo.Ausleihungen.InsertManyAsync(ausleihungen);
            ausleihungen.Clear();
        }
    }
    sw.Stop();
    Console.WriteLine($"   ⏱️  {sw.ElapsedMilliseconds} ms\n");
}

}
