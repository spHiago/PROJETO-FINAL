using Microsoft.Data.SqlClient;
using PROJETO_FINAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJETO_FINAL.Repository
{
    public class RecipeIngredientsRepository
    {
        private string connectionString = "Server=localhost;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True";
        public RecipeIngredient Create(RecipeIngredient recipeIngredient)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO RecipeIngredients (RecipeId, IngredientId, Quantity, Unit)
                              VALUES (@RecipeId, @IngredientId, @Quantity, @Unit);
                             SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RecipeId", recipeIngredient.RecipeId);
                    command.Parameters.AddWithValue("@IngredientId", recipeIngredient.IngredientId);
                    command.Parameters.AddWithValue("@Quantity", recipeIngredient.Quantity);
                    command.Parameters.AddWithValue("@Unit", recipeIngredient.Unit);
                    var id = Convert.ToInt32(command.ExecuteScalar());
                    recipeIngredient.Id = id;
                }

            }
            return recipeIngredient;
        }

        public RecipeIngredient? RetrievedById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM RecipeIngredients WHERE Id = @Id";
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                RecipeIngredient recipeIngredient = new RecipeIngredient
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    RecipeId = Convert.ToInt32(reader["RecipeId"]),
                    IngredientId = Convert.ToInt32(reader["IngredientId"]),
                    Quantity = Convert.ToDouble(reader["Quantity"]),
                    Unit = reader["Unit"].ToString(),
                    IngredientName = reader["IngredientName"].ToString()
                };
                return recipeIngredient;
            }
            return null;
        }

        public List<RecipeIngredient> RetrieveAll()
        {
            List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            string sql = @"SELECT * FROM RecipeIngredients";
            using SqlCommand command = new SqlCommand(sql, connection);
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    RecipeIngredient recipeIngredient = new RecipeIngredient
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        RecipeId = Convert.ToInt32(reader["RecipeId"]),
                        IngredientId = Convert.ToInt32(reader["IngredientId"]),
                        Quantity = Convert.ToDouble(reader["Quantity"]),
                        Unit = reader["Unit"].ToString(),
                    };
                    recipeIngredients.Add(recipeIngredient);
                }
            }
            return recipeIngredients;
        }

        public void Update(RecipeIngredient recipeIngredient)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE RecipeIngredients
                             SET Quantity = @Quantity,
                            Unit = @Unit
                            WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Quantity", recipeIngredient.Quantity);
                    command.Parameters.AddWithValue("@Unit", recipeIngredient.Unit);
                    command.Parameters.AddWithValue("@Id", recipeIngredient.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public RecipeIngredient? Delete(int id)
        {
            RecipeIngredient? recipeIngredientToDelete = RetrievedById(id);

            if (recipeIngredientToDelete == null)
                return null;

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string recipeIngredientToDeleteQuery = "DELETE FROM RecipeIngredients WHERE Id = @Id";

            using (SqlCommand recipeIngredientToDeleteCommand = new SqlCommand(recipeIngredientToDeleteQuery, connection))
            {
                recipeIngredientToDeleteCommand.Parameters.AddWithValue("@Id", id);
                recipeIngredientToDeleteCommand.ExecuteNonQuery();
            }
            return recipeIngredientToDelete;
        }
    }
}
