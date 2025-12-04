using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;

namespace DBI0_2_Web.Models
{
    public class MongoContext
    {
        private readonly IMongoDatabase _db;

        public MongoContext()
        {
            try
            {
                Console.WriteLine("📡 Web: Verbinde zu MongoDB auf 127.0.0.1:27017...");
                var settings = MongoClientSettings.FromConnectionString("mongodb://admin:secret@127.0.0.1:27017/?authSource=admin");
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                settings.ConnectTimeout = TimeSpan.FromSeconds(5);
                
                var client = new MongoClient(settings);
                _db = client.GetDatabase("BibliothekDb");
                
                _db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
                Console.WriteLine("✓ Web: MongoDB Verbindung erfolgreich!");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Web: MongoDB FEHLER: {ex.Message}");
                Console.WriteLine("Stelle sicher, dass MongoDB läuft auf 127.0.0.1:27017");
                Console.ResetColor();
                throw;
            }
        }

        public IMongoCollection<Ausleihe> Ausleihungen =>
            _db.GetCollection<Ausleihe>("ausleihungen");
    }
}

