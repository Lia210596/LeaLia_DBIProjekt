using MySqlConnector;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DBI0_2;

public static class Seeder
{
    private static readonly Random Rnd = new Random();

    public static async Task SeedMariaAsync(int ausleihCount)
    {
        var cs = MariaDbSetup.ConnectionString;
        await using var connection = new MySqlConnection(cs);
        await connection.OpenAsync();

        Console.WriteLine($"\n=== MariaDB Seeding ({ausleihCount} Ausleihungen) ===");

        await InsertBenutzerMariaAsync(connection);

        await InsertBuecherMariaAsync(connection);

        await InsertAusleihungenMariaAsync(connection, ausleihCount);

        Console.WriteLine($"✓ MariaDB Seeding fertig.");
    }

    public static async Task SeedMongoAsync(MongoContext mongo, int ausleihCount)
    {
        Console.WriteLine($"\n=== MongoDB Seeding ({ausleihCount} Ausleihungen) ===");

        await mongo.Ausleihungen.DeleteManyAsync(_ => true);

        var ausleihungen = new List<Ausleihe>();
        for (int i = 0; i < ausleihCount; i++)
        {
            var benutzer = Rnd.Next(1, 11); 
            var buch = Rnd.Next(1, 11);    

            ausleihungen.Add(new Ausleihe
            {
                BenutzerId = benutzer.ToString(),
                BuchId = buch.ToString(),
                AusleihDatum = DateTime.Now.AddDays(-Rnd.Next(0, 365)),
                RueckgabeDatum = Rnd.Next(0, 2) == 0 ? null : DateTime.Now.AddDays(-Rnd.Next(0, 30)),
                IstZurueckgegeben = Rnd.Next(0, 2) == 0 ? false : true
            });
        }

        await mongo.Ausleihungen.InsertManyAsync(ausleihungen);

        Console.WriteLine($"✓ MongoDB Seeding fertig.");
    }


    private static async Task InsertBenutzerMariaAsync(MySqlConnection connection)
    {

        var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM Benutzer;", connection);
        var result = await checkCmd.ExecuteScalarAsync();
        var count = result != null ? (long)result : 0;

        if (count > 0)
        {
            Console.WriteLine("  → Benutzer existieren bereits, überspringe.");
            return;
        }

        var sql = "INSERT INTO Benutzer (Name) VALUES ";
        var values = new List<string>();

        for (int i = 1; i <= 10; i++)
        {
            values.Add($"('Benutzer {i}')");
        }

        sql += string.Join(", ", values) + ";";

        var cmd = new MySqlCommand(sql, connection);
        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine("  ✓ 10 Benutzer eingefügt.");
    }

    private static async Task InsertBuecherMariaAsync(MySqlConnection connection)
    {
        var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM Buch;", connection);
        var result = await checkCmd.ExecuteScalarAsync();
        var count = result != null ? (long)result : 0;

        if (count > 0)
        {
            Console.WriteLine("  → Bücher existieren bereits, überspringe.");
            return;
        }

        var sql = "INSERT INTO Buch (Titel) VALUES ";
        var values = new List<string>();

        var buecher = new[] 
        { 
            "Der Herr der Ringe", "Harry Potter", "Die Tribute von Panem",
            "Das Buch der Lügen", "Dune", "1984", "Fahrenheit 451",
            "Der Fänger im Roggen", "Stolz und Vorurteil", "Der große Gatsby"
        };

        foreach (var buch in buecher)
        {
            values.Add($"('{buch}')");
        }

        sql += string.Join(", ", values) + ";";

        var cmd = new MySqlCommand(sql, connection);
        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine("  ✓ 10 Bücher eingefügt.");
    }

    private static async Task InsertAusleihungenMariaAsync(MySqlConnection connection, int count)
    {
        var deleteCmd = new MySqlCommand("DELETE FROM Ausleihung;", connection);
        await deleteCmd.ExecuteNonQueryAsync();

        Console.WriteLine($"  → Füge {count} Ausleihungen ein...");

        var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES ";
        var values = new List<string>();

        for (int i = 0; i < count; i++)
        {
            var benutzerId = Rnd.Next(1, 11);  
            var buchId = Rnd.Next(1, 11);      
            var ausleihDatum = DateTime.Now.AddDays(-Rnd.Next(0, 365));
            var rueckgabeDatum = Rnd.Next(0, 2) == 0 
                ? "NULL" 
                : $"'{DateTime.Now.AddDays(-Rnd.Next(0, 30)):yyyy-MM-dd HH:mm:ss}'";
            var istZurueckgegeben = Rnd.Next(0, 2) == 0 ? 0 : 1;

            values.Add(
                $"({benutzerId}, {buchId}, '{ausleihDatum:yyyy-MM-dd HH:mm:ss}', {rueckgabeDatum}, {istZurueckgegeben})"
            );

            if (values.Count >= 500 || i == count - 1)
            {
                var batchSql = sql + string.Join(", ", values) + ";";
                var cmd = new MySqlCommand(batchSql, connection);
                await cmd.ExecuteNonQueryAsync();

                Console.WriteLine($"  ✓ {Math.Min(values.Count, count - i)} Ausleihungen eingefügt.");
                values.Clear();
            }
        }

        Console.WriteLine($"  ✓ Gesamt {count} Ausleihungen eingefügt.");
    }
}