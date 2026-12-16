using System.Collections.Generic;
using Dapper;
using System.Data;
using Microsoft.Data.Sqlite;
using Core;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация репозитория через Dapper
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
    public class DapperRepository : IRepository<Sim>
    {
        private readonly string _connectionString = "Data Source=C:\\Users\\Maydar\\source\\repos\\Sims1\\sims.db";

        /// <summary>
        /// Конструктор. Создает таблицу, если её нет
        /// </summary>
        public DapperRepository()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                // Dapper не создает таблицы сам, поэтому создаем вручную
                connection.Execute(@"
                    CREATE TABLE IF NOT EXISTS Sims (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT,
                        Age INTEGER,
                        Sex TEXT
                    )");
            }
        }

        /// <summary>
        /// Добавляет нового сима в базу данных.
        /// </summary>
        /// <param name="obj">Объект для добавления.</param>
        public void Create(Sim obj)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                string sql = "INSERT INTO Sims (Name, Age, Sex) VALUES (@Name, @Age, @Sex)";
                connection.Execute(sql, obj);
            }
        }

        /// <summary>
        /// Возвращает список всех симов из базы данных
        /// </summary>
        /// <returns>Коллекция объектов типа T</returns>
        public IEnumerable<Sim> ReadAll()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.Query<Sim>("SELECT * FROM Sims").AsList();
            }
        }

        /// <summary>
        /// Находит сима по его уникальному ID
        /// </summary>
        /// <param name="id">ID сима.</param>
        /// <returns>Найденный объект или null</returns>
        public Sim ReadById(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<Sim>("SELECT * FROM Sims WHERE Id = @Id", new { Id = id });
            }
        }

        /// <summary>
        /// Обновляет данные сима в базе
        /// </summary>
        /// <param name="obj">Объект с обновленными данными</param>
        public void Update(Sim obj)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                string script = "UPDATE Sims SET Name = @Name, Age = @Age, Sex = @Sex WHERE Id = @Id";
                connection.Execute(script, obj);
            }
        }

        /// <summary>
        /// Удаляет сима из базы данных
        /// </summary>
        /// <param name="obj">Объект для удаления</param>
        public void Delete(Sim obj)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Execute("DELETE FROM Sims WHERE Id = @Id", obj);
            }
        }
    }
}