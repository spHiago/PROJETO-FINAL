using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PROJETO_FINAL.Models;

namespace PROJETO_FINAL.Repository

{
    public class IngredientRepository
    {
        private string connectionString = "Server=localhost;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True";
        public Ingredient Create(Ingredient ingredient)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"INSERT INTO Ingredients (Name)
                             VALUES (@Name);
                             SELECT SCOPE_IDENTITY();";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", ingredient.Name);
            var id = Convert.ToInt32(command.ExecuteScalar());
            ingredient.Id = id;

            return ingredient;
        }

        public Ingredient? RetrievedById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Ingredients WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Ingredient ingredient = new Ingredient
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString()
                };
                return ingredient;
            }
            return null;
        }

        public List<Ingredient> RetrieveAll()
        {
            List<Ingredient> ingredients = new List<Ingredient>();
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM Ingredients";
            using SqlCommand command = new SqlCommand(sql, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Ingredient ingredient = new Ingredient
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                    };
                    ingredients.Add(ingredient);
                }
            }
            return ingredients;
        }

        public void Update(Ingredient ingredient)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE Ingredients
                             SET Name = @Name
                            WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", ingredient.Name);
                    command.Parameters.AddWithValue("@Id", ingredient.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Ingredient? Delete(int id)
        {
            Ingredient? ingredientToDelete = RetrievedById(id);

            if (ingredientToDelete == null)
                return null;

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string deleteIngredientsSql = "DELETE FROM Ingredients WHERE Id = @Id";

            using (SqlCommand ingredientCommand = new SqlCommand(deleteIngredientsSql, connection))
            {
                ingredientCommand.Parameters.AddWithValue("@Id", id);
                ingredientCommand.ExecuteNonQuery();
            }
            return ingredientToDelete;
        }
    }
}
