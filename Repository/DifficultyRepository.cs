using Microsoft.Data.SqlClient;
using PROJETO_FINAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJETO_FINAL.Repository
{
    public class DifficultyRepository
    {
        private string connectionString = "Server=localhost;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True";
        public Difficulty Create(Difficulty difficulty)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"INSERT INTO Difficulties (Name)
                             VALUES (@Name);
                             SELECT SCOPE_IDENTITY();";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", difficulty.Name);
            var id = Convert.ToInt32(command.ExecuteScalar());
            difficulty.Id = id;

            return difficulty;
        }

        public Difficulty? RetrievedById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Difficulties WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Difficulty difficulty = new Difficulty
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString()
                };
                return difficulty;
            }
            return null;
        }

        public List<Difficulty> RetrieveAll()
        {
            List<Difficulty> difficulties = new List<Difficulty>();
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Difficulties";
            using SqlCommand command = new SqlCommand(sql, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Difficulty difficulty = new Difficulty
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                    };
                    difficulties.Add(difficulty);
                }
            }
            return difficulties;
        }

        public void Update(Difficulty difficulty)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE Difficulties
                             SET Name = @Name
                            WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", difficulty.Name);
                    command.Parameters.AddWithValue("@Id", difficulty.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Difficulty? Delete(int id)
        {
            Difficulty? difficultyToDelete = RetrievedById(id);

            if (difficultyToDelete == null)
                return null;

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string deleteDifficultySql = "DELETE FROM Difficulties WHERE Id = @Id";

            using (SqlCommand difficultyCommand = new SqlCommand(deleteDifficultySql, connection))
            {
                difficultyCommand.Parameters.AddWithValue("@Id", id);
                difficultyCommand.ExecuteNonQuery();
            }
            return difficultyToDelete;
        }
    }
}
