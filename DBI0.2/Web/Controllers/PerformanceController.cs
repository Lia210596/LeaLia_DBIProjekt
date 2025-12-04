using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using DBI0_2_Web.Models;

namespace DBI0_2_Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private readonly MongoContext _mongo;
        private static readonly Random Rnd = new Random();

        public PerformanceController(MongoContext mongo)
        {
            _mongo = mongo;
        }

        [HttpPost("init-database")]
        public async Task<IActionResult> InitializeDatabase()
        {
            try
            {
                Console.WriteLine("[INFO] Starte Datenbank-Initialisierung...");
                
                var serverCs = "Server=localhost;Port=3306;User=root;Password=;";
                var dbCs = "Server=localhost;Port=3306;Database=bibliothek;User=root;Password=;";

                // 1. Lösche alte Datenbank
                Console.WriteLine("[INFO] Lösche alte Datenbank...");
                await using (var conn = new MySqlConnection(serverCs))
                {
                    await conn.OpenAsync();
                    await new MySqlCommand("DROP DATABASE IF EXISTS bibliothek;", conn).ExecuteNonQueryAsync();
                }

                // 2. Erstelle neue Datenbank
                Console.WriteLine("[INFO] Erstelle neue Datenbank...");
                await using (var conn = new MySqlConnection(serverCs))
                {
                    await conn.OpenAsync();
                    await new MySqlCommand("CREATE DATABASE bibliothek;", conn).ExecuteNonQueryAsync();
                }

                // 3. Erstelle Tabellen
                Console.WriteLine("[INFO] Erstelle Tabellen...");
                await using (var conn = new MySqlConnection(dbCs))
                {
                    await conn.OpenAsync();
                    
                    var createTables = @"
CREATE TABLE Benutzer (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL
);

CREATE TABLE Buch (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titel VARCHAR(200) NOT NULL
);

CREATE TABLE Ausleihung (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    BenutzerId INT NOT NULL,
    BuchId INT NOT NULL,
    AusleihDatum DATETIME,
    RueckgabeDatum DATETIME,
    IstZurueckgegeben BOOLEAN NOT NULL DEFAULT FALSE,
    FOREIGN KEY (BenutzerId) REFERENCES Benutzer(Id),
    FOREIGN KEY (BuchId) REFERENCES Buch(Id)
);";
                    
                    await new MySqlCommand(createTables, conn).ExecuteNonQueryAsync();
                }

                // 4. Füge Benutzer ein
                Console.WriteLine("[INFO] Füge 10 Benutzer ein...");
                await using (var conn = new MySqlConnection(dbCs))
                {
                    await conn.OpenAsync();
                    var insertBenutzer = "INSERT INTO Benutzer (Name) VALUES " +
                        string.Join(", ", Enumerable.Range(1, 10).Select(i => $"('Benutzer {i}')"));
                    await new MySqlCommand(insertBenutzer, conn).ExecuteNonQueryAsync();
                }

                // 5. Füge Bücher ein
                Console.WriteLine("[INFO] Füge 50 Bücher ein...");
                await using (var conn = new MySqlConnection(dbCs))
                {
                    await conn.OpenAsync();
                    var insertBuch = "INSERT INTO Buch (Titel) VALUES " +
                        string.Join(", ", Enumerable.Range(1, 50).Select(i => $"('Buch {i}')"));
                    await new MySqlCommand(insertBuch, conn).ExecuteNonQueryAsync();
                }

                Console.WriteLine("[INFO] Datenbank erfolgreich initialisiert!");
                
                return Ok(new { 
                    success = true,
                    message = "Datenbank erfolgreich initialisiert!",
                    benutzer = 10,
                    buecher = 50
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Initialisierung fehlgeschlagen: {ex.Message}");
                return BadRequest(new { 
                    success = false,
                    error = "Datenbank-Initialisierung fehlgeschlagen", 
                    message = ex.Message 
                });
            }
        }

        [HttpPost("compare")]
        public async Task<IActionResult> RunComparison([FromBody] ComparisonRequest request)
        {
            try
            {
                // Stelle sicher, dass Basisdaten existieren
                await EnsureTestDataExists();

                var results = new ComparisonResults
                {
                    Count = request.Count,
                    SqlCreate = await TestCreateSql(request.Count),
                    MongoCreate = await TestCreateMongo(request.Count),
                    SqlRead = await TestReadSql(),
                    MongoRead = await TestReadMongo(),
                    SqlUpdate = await TestUpdateSql(),
                    MongoUpdate = await TestUpdateMongo(),
                    SqlDelete = await TestDeleteSql(),
                    MongoDelete = await TestDeleteMongo(),
                    
                    // NEU: Filter, Projektion, Sortierung
                    SqlFilter = await TestFilterSql(),
                    MongoFilter = await TestFilterMongo(),
                    SqlProjection = await TestProjectionSql(),
                    MongoProjection = await TestProjectionMongo(),
                    SqlSort = await TestSortSql(),
                    MongoSort = await TestSortMongo()
                };

                return Ok(results);
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"[ERROR] MySqlException: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                    Console.WriteLine($"[ERROR] InnerException: {ex.InnerException.Message}");
                
                return BadRequest(new { 
                    error = "MariaDB Fehler", 
                    message = ex.Message,
                    stackTrace = ex.StackTrace,
                    innerException = ex.InnerException?.Message,
                    hint = "Stellen Sie sicher, dass MariaDB läuft und die Datenbank 'bibliothek' existiert."
                });
            }
            catch (MongoException ex)
            {
                Console.WriteLine($"[ERROR] MongoException: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                
                return BadRequest(new { 
                    error = "MongoDB Fehler", 
                    message = ex.Message,
                    stackTrace = ex.StackTrace,
                    hint = "Stellen Sie sicher, dass MongoDB läuft."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception: {ex.GetType().Name}");
                Console.WriteLine($"[ERROR] Message: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                    Console.WriteLine($"[ERROR] InnerException: {ex.InnerException.Message}");
                
                return BadRequest(new { 
                    error = $"Unbekannter Fehler ({ex.GetType().Name})", 
                    message = ex.Message,
                    stackTrace = ex.StackTrace,
                    innerException = ex.InnerException?.Message
                });
            }
        }

        private async Task EnsureTestDataExists()
        {
            try
            {
                Console.WriteLine("[INFO] EnsureTestDataExists: START");
                
                Console.WriteLine("[INFO] Erstelle Datenbank und Tabellen...");
                await MariaDbSetup.EnsureDatabaseAndSchemaAsync();
                Console.WriteLine("[INFO] Datenbank und Tabellen erstellt");

                var cs = MariaDbSetup.ConnectionString;
                await using var connection = new MySqlConnection(cs);
                await connection.OpenAsync();
                Console.WriteLine("[INFO] Verbindung zur Datenbank geöffnet");

                Console.WriteLine("[INFO] Prüfe Benutzer...");
                var checkBenutzer = new MySqlCommand("SELECT COUNT(*) FROM Benutzer;", connection);
                var benutzerResult = await checkBenutzer.ExecuteScalarAsync();
                var benutzerCount = benutzerResult != null ? Convert.ToInt64(benutzerResult) : 0;
                Console.WriteLine($"[INFO] Gefundene Benutzer: {benutzerCount}");

                if (benutzerCount < 10)
                {
                    Console.WriteLine("[INFO] Erstelle 10 Benutzer...");
                    
                    if (benutzerCount > 0)
                    {
                        Console.WriteLine("[INFO] Lösche alte Ausleihungen und Benutzer...");
                        await new MySqlCommand("DELETE FROM Ausleihung;", connection).ExecuteNonQueryAsync();
                        await new MySqlCommand("DELETE FROM Benutzer;", connection).ExecuteNonQueryAsync();
                    }
                    
                    var insertBenutzer = "INSERT INTO Benutzer (Name) VALUES " +
                        string.Join(", ", Enumerable.Range(1, 10).Select(i => $"('Benutzer {i}')"));
                    await new MySqlCommand(insertBenutzer, connection).ExecuteNonQueryAsync();
                    Console.WriteLine("[INFO] 10 Benutzer erstellt");
                }
                else
                {
                    Console.WriteLine("[INFO] Genug Benutzer vorhanden, überspringe");
                }

                Console.WriteLine("[INFO] Prüfe Bücher...");
                var checkBuch = new MySqlCommand("SELECT COUNT(*) FROM Buch;", connection);
                var buchResult = await checkBuch.ExecuteScalarAsync();
                var buchCount = buchResult != null ? Convert.ToInt64(buchResult) : 0;
                Console.WriteLine($"[INFO] Gefundene Bücher: {buchCount}");

                if (buchCount < 50)
                {
                    Console.WriteLine("[INFO] Erstelle 50 Bücher...");
                    
                    if (buchCount > 0)
                    {
                        Console.WriteLine("[INFO] Lösche alte Ausleihungen und Bücher...");
                        await new MySqlCommand("DELETE FROM Ausleihung;", connection).ExecuteNonQueryAsync();
                        await new MySqlCommand("DELETE FROM Buch;", connection).ExecuteNonQueryAsync();
                    }
                    
                    var insertBuch = "INSERT INTO Buch (Titel) VALUES " +
                        string.Join(", ", Enumerable.Range(1, 50).Select(i => $"('Buch {i}')"));
                    await new MySqlCommand(insertBuch, connection).ExecuteNonQueryAsync();
                    Console.WriteLine("[INFO] 50 Bücher erstellt");
                }
                else
                {
                    Console.WriteLine("[INFO] Genug Bücher vorhanden, überspringe");
                }
                
                Console.WriteLine("[INFO] EnsureTestDataExists: ERFOLGREICH ABGESCHLOSSEN");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] EnsureTestDataExists fehlgeschlagen: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                throw; 
            }
        }

        [HttpGet("test-read")]
        public async Task<IActionResult> TestRead()
        {
            var sqlTime = await TestReadSql();
            var mongoTime = await TestReadMongo();
            
            return Ok(new { sql = sqlTime, mongo = mongoTime });
        }

        private async Task<long> TestCreateSql(int count)
        {
            var sw = Stopwatch.StartNew();
            
            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var values = new List<string>();
            for (int i = 0; i < count; i++)
            {
                int benutzerId = Rnd.Next(1, 11);
                int buchId = Rnd.Next(1, 51);
                string auslDatum = DateTime.Now.AddDays(-Rnd.Next(0, 365)).ToString("yyyy-MM-dd HH:mm:ss");
                string rueckDatum = "NULL";
                int istZurueck = 0;

                values.Add($"({benutzerId}, {buchId}, '{auslDatum}', {rueckDatum}, {istZurueck})");
            }

            var sql = "INSERT INTO Ausleihung (BenutzerId, BuchId, AusleihDatum, RueckgabeDatum, IstZurueckgegeben) VALUES " + 
                      string.Join(", ", values);
            
            var cmd = new MySqlCommand(sql, connection);
            await cmd.ExecuteNonQueryAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestCreateMongo(int count)
        {
            var sw = Stopwatch.StartNew();

            var ausleihungen = new List<Ausleihe>();
            for (int i = 0; i < count; i++)
            {
                ausleihungen.Add(new Ausleihe
                {
                    BenutzerId = Rnd.Next(1, 11).ToString(),
                    BuchId = Rnd.Next(1, 51).ToString(),
                    AusleihDatum = DateTime.Now.AddDays(-Rnd.Next(0, 365)),
                    RueckgabeDatum = null,
                    IstZurueckgegeben = false
                });
            }

            await _mongo.Ausleihungen.InsertManyAsync(ausleihungen);

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestReadSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM Ausleihung LIMIT 1000;", connection);
            var reader = await cmd.ExecuteReaderAsync();
            var count = 0;
            while (await reader.ReadAsync())
            {
                count++;
            }

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestReadMongo()
        {
            var sw = Stopwatch.StartNew();

            var result = await _mongo.Ausleihungen.Find(_ => true).Limit(1000).ToListAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestUpdateSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand(
                "UPDATE Ausleihung SET IstZurueckgegeben = 1, RueckgabeDatum = NOW() WHERE BenutzerId = 3 LIMIT 10;",
                connection);
            await cmd.ExecuteNonQueryAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestUpdateMongo()
        {
            var sw = Stopwatch.StartNew();

            var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "3");
            var update = Builders<Ausleihe>.Update
                .Set(x => x.IstZurueckgegeben, true)
                .Set(x => x.RueckgabeDatum, DateTime.Now);

            await _mongo.Ausleihungen.UpdateManyAsync(filter, update);

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestDeleteSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand("DELETE FROM Ausleihung WHERE BenutzerId = 7 LIMIT 10;", connection);
            await cmd.ExecuteNonQueryAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestDeleteMongo()
        {
            var sw = Stopwatch.StartNew();

            var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "7");
            await _mongo.Ausleihungen.DeleteManyAsync(filter);

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestFilterSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand("SELECT * FROM Ausleihung WHERE BenutzerId = 5;", connection);
            var reader = await cmd.ExecuteReaderAsync();
            var count = 0;
            while (await reader.ReadAsync()) count++;

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestFilterMongo()
        {
            var sw = Stopwatch.StartNew();

            var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "5");
            var result = await _mongo.Ausleihungen.Find(filter).ToListAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestProjectionSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand("SELECT BuchId, AusleihDatum FROM Ausleihung WHERE BenutzerId = 5;", connection);
            var reader = await cmd.ExecuteReaderAsync();
            var count = 0;
            while (await reader.ReadAsync()) count++;

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestProjectionMongo()
        {
            var sw = Stopwatch.StartNew();

            var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "5");
            var projection = Builders<Ausleihe>.Projection
                .Include(x => x.BuchId)
                .Include(x => x.AusleihDatum)
                .Exclude(x => x.Id);
            
            var result = await _mongo.Ausleihungen.Find(filter).Project(projection).ToListAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestSortSql()
        {
            var sw = Stopwatch.StartNew();

            var cs = MariaDbSetup.ConnectionString;
            await using var connection = new MySqlConnection(cs);
            await connection.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT BuchId, AusleihDatum FROM Ausleihung WHERE BenutzerId = 5 ORDER BY AusleihDatum DESC;",
                connection);
            var reader = await cmd.ExecuteReaderAsync();
            var count = 0;
            while (await reader.ReadAsync()) count++;

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        private async Task<long> TestSortMongo()
        {
            var sw = Stopwatch.StartNew();

            var filter = Builders<Ausleihe>.Filter.Eq(x => x.BenutzerId, "5");
            var sort = Builders<Ausleihe>.Sort.Descending(x => x.AusleihDatum);
            var projection = Builders<Ausleihe>.Projection
                .Include(x => x.BuchId)
                .Include(x => x.AusleihDatum)
                .Exclude(x => x.Id);
            
            var result = await _mongo.Ausleihungen
                .Find(filter)
                .Sort(sort)
                .Project(projection)
                .ToListAsync();

            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }

    public class ComparisonRequest
    {
        public int Count { get; set; }
    }

    public class ComparisonResults
    {
        public int Count { get; set; }
        public long SqlCreate { get; set; }
        public long MongoCreate { get; set; }
        public long SqlRead { get; set; }
        public long MongoRead { get; set; }
        public long SqlUpdate { get; set; }
        public long MongoUpdate { get; set; }
        public long SqlDelete { get; set; }
        public long MongoDelete { get; set; }
        
        public long SqlFilter { get; set; }
        public long MongoFilter { get; set; }
        public long SqlProjection { get; set; }
        public long MongoProjection { get; set; }
        public long SqlSort { get; set; }
        public long MongoSort { get; set; }
    }
}

