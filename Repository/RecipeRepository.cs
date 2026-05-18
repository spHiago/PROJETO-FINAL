using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PROJETO_FINAL.Models;

namespace PROJETO_FINAL.Repository
{
    public class RecipeRepository
    {
        private string connectionString = "Server=localhost;Database=RecipesDB;Trusted_Connection=True;TrustServerCertificate=True";
        public Recipe Create(Recipe recipe)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO Recipes (Title, PreparationMethod, PreparationTime, CategoryId, DifficultyId)
                              VALUES (@Title, @PreparationMethod, @PreparationTime, @CategoryId, @DifficultyId);
                             SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Title", recipe.Title);
                    command.Parameters.AddWithValue("@PreparationMethod", recipe.PreparationMethod);
                    command.Parameters.AddWithValue("@PreparationTime", recipe.PreparationTime);
                    command.Parameters.AddWithValue("@CategoryId", recipe.CategoryId);
                    command.Parameters.AddWithValue("@DifficultyId", recipe.DifficultyId);

                    var id = Convert.ToInt32(command.ExecuteScalar());
                    recipe.Id = id;
                }

                foreach (var ri in recipe.RecipeIngredient)
                {
                    string ingredientSql = @"INSERT INTO RecipeIngredients 
                                    (RecipeId, IngredientId, Quantity, Unit)
                                    VALUES (@RecipeId, @IngredientId, @Quantity, @Unit)";

                    using (SqlCommand ingredientCommand = new SqlCommand(ingredientSql, connection))
                    {
                        ingredientCommand.Parameters.AddWithValue("@RecipeId", recipe.Id);
                        ingredientCommand.Parameters.AddWithValue("@IngredientId", ri.IngredientId);
                        ingredientCommand.Parameters.AddWithValue("@Quantity", ri.Quantity);
                        ingredientCommand.Parameters.AddWithValue("@Unit", ri.Unit);

                        ingredientCommand.ExecuteNonQuery();
                    }
                }
            }
            return recipe;
        }

        public Recipe? RetrievedById(int id)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string sql = @"
        SELECT
            r.Id,
            r.Title,
            r.PreparationMethod,
            r.PreparationTime,
            r.CategoryId,
            r.DifficultyId,
            ri.Id AS RecipeIngredientId, 
            c.Name AS CategoryName,
            d.Name AS DifficultyName,
            i.Name AS IngredientName,
            ri.IngredientId,
            ri.Quantity,
            ri.Unit

            FROM Recipes r

            JOIN Categories c
            ON r.CategoryId = c.Id

             JOIN Difficulties d
            ON r.DifficultyId = d.Id

            LEFT JOIN RecipeIngredients ri
            ON r.Id = ri.RecipeId

            LEFT JOIN Ingredients i
            ON ri.IngredientId = i.Id
            WHERE r.Id = @Id";

            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = command.ExecuteReader();

            Recipe? recipe = null;

            while (reader.Read())
            {
                if (recipe == null)
                {
                    recipe = new Recipe
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        PreparationMethod = reader["PreparationMethod"].ToString(),
                        PreparationTime = Convert.ToInt32(reader["PreparationTime"]),
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        DifficultyId = Convert.ToInt32(reader["DifficultyId"]),

                        CategoryName = reader["CategoryName"].ToString(),
                        DifficultyName = reader["DifficultyName"].ToString(),

                        RecipeIngredient = new List<RecipeIngredient>(),


                    };
                }

                if (reader["RecipeIngredientId"] != DBNull.Value)
                {
                    RecipeIngredient recipeIngredient = new RecipeIngredient
                    {
                        Id = Convert.ToInt32(reader["RecipeIngredientId"]),
                        IngredientId = Convert.ToInt32(reader["IngredientId"]),
                        Quantity = Convert.ToDouble(reader["Quantity"]),
                        Unit = reader["Unit"].ToString()
                    };

                    recipe.RecipeIngredient.Add(recipeIngredient);
                }
            }

            return recipe;
        }

        public List<Recipe> RetrieveAll()
        {
            List<Recipe> recipes = new List<Recipe>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Recipes";
                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Recipe recipe = new Recipe
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            PreparationMethod = reader["PreparationMethod"].ToString(),
                            PreparationTime = Convert.ToInt32(reader["PreparationTime"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            DifficultyId = Convert.ToInt32(reader["DifficultyId"])
                        };
                        recipes.Add(recipe);
                    }
                }
            }
            return recipes;
        }

        public void Update(Recipe recipe)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE Recipes 
                             SET Title = @Title, 
                              PreparationMethod = @PreparationMethod,
                              PreparationTime = @PreparationTime,
                              CategoryId = @CategoryId, 
                            DifficultyId = @DifficultyId
                            WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", recipe.Id);
                    command.Parameters.AddWithValue("@Title", recipe.Title);
                    command.Parameters.AddWithValue("@PreparationMethod", recipe.PreparationMethod);
                    command.Parameters.AddWithValue("@PreparationTime", recipe.PreparationTime);
                    command.Parameters.AddWithValue("@CategoryId", recipe.CategoryId);
                    command.Parameters.AddWithValue("@DifficultyId", recipe.DifficultyId);
                    command.ExecuteNonQuery();
                }
            }
        }


        public Recipe? Delete(int id)
        {
            Recipe? recipeToDelete = RetrievedById(id);

            if (recipeToDelete == null)
                return null;

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            string deleteIngredientsSql = "DELETE FROM RecipeIngredients WHERE RecipeId = @Id";

            using (SqlCommand ingredientCommand = new SqlCommand(deleteIngredientsSql, connection))
            {
                ingredientCommand.Parameters.AddWithValue("@Id", id);
                ingredientCommand.ExecuteNonQuery();
            }

            string deleteRecipeSql = "DELETE FROM Recipes WHERE Id = @Id";

            using (SqlCommand recipeCommand = new SqlCommand(deleteRecipeSql, connection))
            {
                recipeCommand.Parameters.AddWithValue("@Id", id);
                recipeCommand.ExecuteNonQuery();
            }

            return recipeToDelete;
        }
    }
}

