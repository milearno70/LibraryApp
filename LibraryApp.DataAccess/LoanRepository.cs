using LibraryApp.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        private readonly string _connStr = DbConnectionFactory.ConnectionString;

        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, BookId, MemberId, LoanDate, ReturnDate FROM Loans", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Loan
                        {
                            Id = reader.GetInt32(0),
                            BookId = reader.GetInt32(1),
                            MemberId = reader.GetInt32(2),
                            LoanDate = reader.GetDateTime(3),
                            ReturnDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4)
                        });
                    }
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, BookId, MemberId, LoanDate, ReturnDate FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Loan
                        {
                            Id = reader.GetInt32(0),
                            BookId = reader.GetInt32(1),
                            MemberId = reader.GetInt32(2),
                            LoanDate = reader.GetDateTime(3),
                            ReturnDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4)
                        };
                    }
                }
            }
            return null;
        }

        public void Add(Loan entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Loans SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}