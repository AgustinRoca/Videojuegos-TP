using Mono.Data.Sqlite;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class Database
{
    private string _connectionPath;
    private IDbConnection _connection;

    // El ranking se guarda donde Unity guarda los datos del jugador (en Windows,
    // %USERPROFILE%\AppData\LocalLow\DefaultCompany\TP-Videojuegos)
    public Database() : this($"{Application.persistentDataPath}/GameDb.s3db") { }

    public Database(string path)
    {
        this._connectionPath = $"URI=file:{path}";
        this._connection = new SqliteConnection(_connectionPath);

        //DropTableRanking();
        CreateTableRanking();
    }

    // Ejecuta una consulta que no devuelve filas. Los valores van como parámetros (@nombre), nunca dentro del texto
    private void PostQuery(string query, Dictionary<string, object> parameters = null)
    {
        try
        {
            _connection.Open();

            using (IDbCommand command = _connection.CreateCommand())
            {
                command.CommandText = query;
                if (parameters != null)
                {
                    foreach (var pair in parameters)
                    {
                        IDbDataParameter parameter = command.CreateParameter();
                        parameter.ParameterName = pair.Key;
                        parameter.Value = pair.Value;
                        command.Parameters.Add(parameter);
                    }
                }
                command.ExecuteNonQuery();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError(e);
        }
        finally
        {
            _connection.Close();
        }
    }

    private void CreateTableRanking()
    {
        string query = 
            "CREATE TABLE IF NOT EXISTS Ranking (" +
                "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Name VARCHAR(200) NOT NULL," +
                "Score INTEGER NOT NULL)";
        PostQuery(query);
    }

    private void DropTableRanking()
    {
        string query = "DROP TABLE IF EXISTS Ranking";
        PostQuery(query);
    }

    public void AddRankingRecord(RankingModel record)
    {
        string query = "INSERT INTO Ranking (Name, Score) VALUES (@name, @score)";
        PostQuery(query, new Dictionary<string, object> { { "@name", record.Name }, { "@score", record.Score } });
    }

    public List<RankingModel> GetAllRecords()
    {
        List<RankingModel> records = new List<RankingModel>();

        try
        {
            _connection.Open();

            IDbCommand command = _connection.CreateCommand();
            string query = "SELECT Name, Score FROM Ranking";
            command.CommandText = query;

            IDataReader response = command.ExecuteReader();
            while (response.Read())
            {
                RankingModel record = new RankingModel(
                    response.GetString(0),
                    response.GetInt32(1));

                records.Add(record);
            }

            response.Close();
            response = null;

            command.Dispose();
            command = null;
        }
        catch (System.Exception e)
        {
            Debug.LogError(e.Message);
        }
        finally
        {
            _connection.Close();
        }

        return records;
    }
}
