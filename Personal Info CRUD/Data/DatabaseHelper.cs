using System.Data.SQLite;
using PersonalInfoCRUD.Models;
using System.Collections.Generic;

namespace PersonalInfoCRUD.Data
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=personalinfo.db;Version=3;";

        public DatabaseHelper()
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = @"CREATE TABLE IF NOT EXISTS PersonalInfo (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FullName TEXT,
                            Address TEXT,
                            Email TEXT,
                            Phone TEXT)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // CREATE
        public void Add(PersonalInfo person)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = "INSERT INTO PersonalInfo (FullName, Address, Email, Phone) VALUES (@FullName, @Address, @Email, @Phone)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FullName", person.FullName);
            cmd.Parameters.AddWithValue("@Address", person.Address);
            cmd.Parameters.AddWithValue("@Email", person.Email);
            cmd.Parameters.AddWithValue("@Phone", person.Phone);
            cmd.ExecuteNonQuery();
        }

        // READ
        public List<PersonalInfo> GetAll()
        {
            List<PersonalInfo> list = new();
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = "SELECT * FROM PersonalInfo";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PersonalInfo
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Address = reader.GetString(2),
                    Email = reader.GetString(3),
                    Phone = reader.GetString(4)
                });
            }
            return list;
        }

        // UPDATE
        public void Update(PersonalInfo person)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = "UPDATE PersonalInfo SET FullName=@FullName, Address=@Address, Email=@Email, Phone=@Phone WHERE Id=@Id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", person.Id);
            cmd.Parameters.AddWithValue("@FullName", person.FullName);
            cmd.Parameters.AddWithValue("@Address", person.Address);
            cmd.Parameters.AddWithValue("@Email", person.Email);
            cmd.Parameters.AddWithValue("@Phone", person.Phone);
            cmd.ExecuteNonQuery();
        }

        // DELETE
        public void Delete(int id)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            string sql = "DELETE FROM PersonalInfo WHERE Id=@Id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
