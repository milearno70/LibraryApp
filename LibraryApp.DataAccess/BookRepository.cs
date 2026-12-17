using LibraryApp.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        private readonly string _connStr = DbConnectionFactory.ConnectionString;

        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Title, PublishedYear, AuthorId FROM Books", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            PublishedYear = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                            AuthorId = reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Title, PublishedYear, AuthorId FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            PublishedYear = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                            AuthorId = reader.GetInt32(3)
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Book entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Books (Title, PublishedYear, AuthorId) VALUES (@Title, @PublishedYear, @AuthorId)", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@PublishedYear", (object)entity.PublishedYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Books SET Title = @Title, PublishedYear = @PublishedYear, AuthorId = @AuthorId WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@PublishedYear", (object)entity.PublishedYear ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}