using Microsoft.Data.SqlClient;
using PROJETO_FINAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJETO_FINAL.Repository
{
    public class CategoryRepository
    {
        private string connectionString = "Server=localhost;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True";
        public Category Create(Category category)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"INSERT INTO Categories (Name)
                             VALUES (@Name);
                             SELECT SCOPE_IDENTITY();";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", category.Name);
            var id = Convert.ToInt32(command.ExecuteScalar());
            category.Id = id;

            return category;
        }

        public Category? RetrievedById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Categories WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Category category = new Category
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString()
                };
                return category;
            }
            return null;
        }

        public List<Category> RetrieveAll()
        {
            List<Category> categories = new List<Category>();
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Categories";
            using SqlCommand command = new SqlCommand(sql, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Category category = new Category
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                    };
                    categories.Add(category);
                }
            }
            return categories;
        }

        public void Update(Category category)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE Categories
                             SET Name = @Name
                            WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", category.Name);
                    command.Parameters.AddWithValue("@Id", category.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Category? Delete(int id)
        {
            Category? categoryToDelete = RetrievedById(id);

            if (categoryToDelete == null)
                return null;

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string deleteCategorySql = "DELETE FROM Categories WHERE Id = @Id";

            using (SqlCommand categoryCommand = new SqlCommand(deleteCategorySql, connection))
            {
                categoryCommand.Parameters.AddWithValue("@Id", id);
                categoryCommand.ExecuteNonQuery();
            }
            return categoryToDelete;
        }
    }
}
