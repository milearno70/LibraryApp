using LibraryApp.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace LibraryApp.DataAccess
{
    public class AuthorRepository : IBaseRepository<Author>
    {
        private readonly string _connStr = DbConnectionFactory.ConnectionString;

        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, FullName, BirthYear FROM Authors", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Author
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            BirthYear = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2)
                        });
                    }
                }
            }
            return list;
        }

        public Author GetById(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, FullName, BirthYear FROM Authors WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Author
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            BirthYear = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2)
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Author entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Authors (FullName, BirthYear) VALUES (@FullName, @BirthYear)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@BirthYear", (object)entity.BirthYear ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Author entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Authors SET FullName = @FullName, BirthYear = @BirthYear WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@BirthYear", (object)entity.BirthYear ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Authors WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}