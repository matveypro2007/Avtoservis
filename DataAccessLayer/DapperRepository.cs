using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using Dapper;
using Avtoservis.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// реализация репозитория на базе dapper с прямыми sql-запросами
    /// </summary>
    /// <typeparam name="T">тип сущности с идентификатором</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly string _connectionString = "Server=localhost\\SQLEXPRESS;Database=AvtoservisDb;Trusted_Connection=True;TrustServerCertificate=True;";
        private const string TableName = "Parts";

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// добавить сущность в хранилище
        /// </summary>
        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            using (var db = CreateConnection())
            {
                if (item is Part part)
                {
                    string sql = $"INSERT INTO {TableName} (Name, Category, Brand, Price, Count) VALUES (@Name, @Category, @Brand, @Price, @Count)";
                    db.Execute(sql, part);
                }
                else
                {
                    throw new NotSupportedException("Поддерживается только сущность Part.");
                }
            }
        }

        /// <summary>
        /// удалить сущность из хранилища по идентификатору
        /// </summary>
        public void Delete(int id)
        {
            using (var db = CreateConnection())
            {
                string sql = $"DELETE FROM {TableName} WHERE Id = @Id";
                db.Execute(sql, new { Id = id });
            }
        }

        /// <summary>
        /// получить список всех сущностей из хранилища
        /// </summary>
        public List<T> ReadAll()
        {
            using (var db = CreateConnection())
            {
                string sql = $"SELECT * FROM {TableName}";
                return db.Query<T>(sql).ToList();
            }
        }

        /// <summary>
        /// найти сущность в хранилище по идентификатору
        /// </summary>
        public T? ReadById(int id)
        {
            using (var db = CreateConnection())
            {
                string sql = $"SELECT * FROM {TableName} WHERE Id = @Id";
                return db.QueryFirstOrDefault<T>(sql, new { Id = id });
            }
        }

        /// <summary>
        /// обновить существующую сущность в хранилище
        /// </summary>
        public void Update(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            using (var db = CreateConnection())
            {
                if (item is Part part)
                {
                    string sql = $"UPDATE {TableName} SET Name = @Name, Category = @Category, Brand = @Brand, Price = @Price, Count = @Count WHERE Id = @Id";
                    db.Execute(sql, part);
                }
                else
                {
                    throw new NotSupportedException("Поддерживается только сущность Part.");
                }
            }
        }
    }
}
