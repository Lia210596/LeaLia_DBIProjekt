using MySqlConnector;
using System.Threading.Tasks;

namespace DBI0_2_Web.Models;

public static class MariaDbSetup
{
    private const string ServerCs = "Server=localhost;Port=3306;User=root;Password=;";
    private const string DbCs = "Server=localhost;Port=3306;Database=bibliothek;User=root;Password=;";

    public static async Task EnsureDatabaseAndSchemaAsync()
    {
        await using var conn = new MySqlConnection(ServerCs);
        await conn.OpenAsync();

        var cmdDb = new MySqlCommand("CREATE DATABASE IF NOT EXISTS bibliothek;", conn);
        await cmdDb.ExecuteNonQueryAsync();

        await using var connDb = new MySqlConnection(DbCs);
        await connDb.OpenAsync();

        var sql = @"

        CREATE TABLE IF NOT EXISTS Benutzer (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            Name VARCHAR(100) NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Buch (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            Titel VARCHAR(200) NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Ausleihung (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            BenutzerId INT NOT NULL,
            BuchId INT NOT NULL,
            AusleihDatum DATETIME,
            RueckgabeDatum DATETIME,
            IstZurueckgegeben BOOLEAN NOT NULL,
            FOREIGN KEY (BenutzerId) REFERENCES Benutzer(Id),
            FOREIGN KEY (BuchId) REFERENCES Buch(Id)
        );";

        var cmdSchema = new MySqlCommand(sql, connDb);
        await cmdSchema.ExecuteNonQueryAsync();
    }

    public static string ConnectionString => DbCs;
}