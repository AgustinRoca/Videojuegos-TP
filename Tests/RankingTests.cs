using System;
using System.IO;

// Prueba el ranking fuera de Unity: guarda nombres con comillas y los vuelve a leer tal cual.
// CI la compila junto con Database.cs y RankingModel.cs y la corre con el Mono del editor.
public static class RankingTests
{
    private static int _failures = 0;

    public static int Main()
    {
        string path = Path.Combine(Path.GetTempPath(), $"ranking-{Guid.NewGuid()}.s3db");
        try
        {
            var db = new Database(path);
            db.AddRankingRecord(new RankingModel("O'Brien", 7));
            db.AddRankingRecord(new RankingModel("x', 0); DROP TABLE Ranking; --", 3));

            var records = db.GetAllRecords();
            Check(records.Count == 2, $"2 registros, hay {records.Count}");
            if (records.Count == 2)
            {
                Check(records[0].Name == "O'Brien" && records[0].Score == 7,
                    $"primero: {records[0].Name}, {records[0].Score}");
                Check(records[1].Name == "x', 0); DROP TABLE Ranking; --" && records[1].Score == 3,
                    $"segundo: {records[1].Name}, {records[1].Score}");
            }

            // Abrir la base otra vez no borra lo guardado
            Check(new Database(path).GetAllRecords().Count == 2, "la base se vació al reabrirla");
        }
        finally
        {
            File.Delete(path);
        }

        Console.WriteLine(_failures == 0 ? "OK" : $"{_failures} pruebas fallaron");
        return _failures == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            _failures++;
            Console.WriteLine("FALLA: " + message);
        }
    }
}
