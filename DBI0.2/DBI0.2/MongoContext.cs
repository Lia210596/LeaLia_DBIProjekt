using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;

namespace DBI0_2;

public class MongoContext
{
    private readonly IMongoDatabase _db;

    public MongoContext()
    {
        try
        {
            Console.WriteLine("📡 Versuche Verbindung zu MongoDB auf 127.0.0.1:27017...");
            var settings = MongoClientSettings.FromConnectionString("mongodb://admin:secret@127.0.0.1:27017/?authSource=admin");
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
            settings.ConnectTimeout = TimeSpan.FromSeconds(5);
            
            var client = new MongoClient(settings);
            _db = client.GetDatabase("BibliothekDb");
            
            _db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
            Console.WriteLine("✓ MongoDB Verbindung erfolgreich!");
        }
        catch (MongoConnectionException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n❌ MONGODB VERBINDUNGSFEHLER:");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"Fehler: {ex.Message}");
            Console.WriteLine("\n🔍 MÖGLICHE URSACHEN:");
            Console.WriteLine("  1. MongoDB ist nicht installiert");
            Console.WriteLine("  2. MongoDB-Dienst läuft nicht");
            Console.WriteLine("  3. Falscher Port (erwartet: 27017)");
            Console.WriteLine("  4. Falsche Zugangsdaten (User: admin, Passwort: secret)");
            Console.WriteLine("\n💡 LÖSUNGEN:");
            Console.WriteLine("  • Prüfe Dienst: Get-Service -Name *mongo* | Start-Service");
            Console.WriteLine("  • Prüfe Port: netstat -ano | findstr :27017");
            Console.WriteLine("  • Docker: docker run -d -p 27017:27017 -e MONGO_INITDB_ROOT_USERNAME=admin -e MONGO_INITDB_ROOT_PASSWORD=secret mongo");
            Console.WriteLine("  • Standalone: Starte MongoDB-Dienst");
            Console.ResetColor();
            throw;
        }
        catch (TimeoutException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ MONGODB TIMEOUT: {ex.Message}");
            Console.WriteLine("MongoDB antwortet nicht. Bitte überprüfe, ob der Dienst läuft.");
            Console.ResetColor();
            throw;
        }
    }

    public IMongoCollection<Ausleihe> Ausleihungen =>
        _db.GetCollection<Ausleihe>("ausleihungen");
    
}

