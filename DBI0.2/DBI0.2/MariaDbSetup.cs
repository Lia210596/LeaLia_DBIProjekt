using MySqlConnector;
using System;
using System.Threading.Tasks;

namespace DBI0_2;

public static class MariaDbSetup
{
    private const string ServerCs = "Server=127.0.0.1;Port=3306;User=root;Password=;AllowUserVariables=True;ConnectionTimeout=5;";
    private const string DbCs = "Server=127.0.0.1;Port=3306;Database=bibliothek;User=root;Password=;AllowUserVariables=True;";

    public static async Task EnsureDatabaseAndSchemaAsync()
    {
        try
        {
            Console.WriteLine("📡 Versuche Verbindung zu MariaDB auf 127.0.0.1:3306...");
            await using var conn = new MySqlConnection(ServerCs);
            await conn.OpenAsync();
            Console.WriteLine("✓ Verbindung erfolgreich!");

            Console.WriteLine("📦 Erstelle Datenbank 'bibliothek'...");
            var cmdDb = new MySqlCommand("CREATE DATABASE IF NOT EXISTS bibliothek;", conn);
            await cmdDb.ExecuteNonQueryAsync();
            Console.WriteLine("✓ Datenbank bereit");

            await using var connDb = new MySqlConnection(DbCs);
            await connDb.OpenAsync();

            Console.WriteLine("📋 Erstelle Tabellen...");
            
            var cmdBenutzer = new MySqlCommand(@"
                CREATE TABLE IF NOT EXISTS Benutzer (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Name VARCHAR(100) NOT NULL
                );", connDb);
            await cmdBenutzer.ExecuteNonQueryAsync();

            var cmdBuch = new MySqlCommand(@"
                CREATE TABLE IF NOT EXISTS Buch (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Titel VARCHAR(200) NOT NULL
                );", connDb);
            await cmdBuch.ExecuteNonQueryAsync();

            var cmdAusleihung = new MySqlCommand(@"
                CREATE TABLE IF NOT EXISTS Ausleihung (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    BenutzerId INT NOT NULL,
                    BuchId INT NOT NULL,
                    AusleihDatum DATETIME,
                    RueckgabeDatum DATETIME,
                    IstZurueckgegeben BOOLEAN NOT NULL DEFAULT FALSE,
                    FOREIGN KEY (BenutzerId) REFERENCES Benutzer(Id),
                    FOREIGN KEY (BuchId) REFERENCES Buch(Id)
                );", connDb);
            await cmdAusleihung.ExecuteNonQueryAsync();

            Console.WriteLine("✓ Alle Tabellen erstellt");
        }
        catch (MySqlException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n❌ MARIADB VERBINDUNGSFEHLER:");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine($"Fehler: {ex.Message}");
            Console.WriteLine("\n🔍 MÖGLICHE URSACHEN:");
            Console.WriteLine("  1. MariaDB/MySQL ist nicht installiert");
            Console.WriteLine("  2. Der Dienst läuft nicht");
            Console.WriteLine("  3. Falscher Port (erwartet: 3306)");
            Console.WriteLine("  4. Falsche Zugangsdaten (User: root, Passwort: leer)");
            Console.WriteLine("\n💡 LÖSUNGEN:");
            Console.WriteLine("  • Prüfe Dienst: Get-Service -Name *mysql* | Start-Service");
            Console.WriteLine("  • Prüfe Port: netstat -ano | findstr :3306");
            Console.WriteLine("  • XAMPP: Starte MySQL im Control Panel");
            Console.WriteLine("  • Standalone: Starte MariaDB/MySQL-Dienst");
            Console.ResetColor();
            throw;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ UNERWARTETER FEHLER: {ex.Message}");
            Console.ResetColor();
            throw;
        }
    }

    public static string ConnectionString => DbCs;
}