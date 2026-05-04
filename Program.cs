using Microsoft.IdentityModel.Protocols;
using PROJETO_FINAL.Models;
using PROJETO_FINAL.Repository;

RecipeRepository repository = new RecipeRepository();

Recipe recipe = new Recipe
{
    Title = "Panquecas",
    PreparationMethod = "Nao lemro ao certo",
    PreparationTime = 30,
    CategoryId = 1,
    DifficultyId = 1,
    RecipeIngredient = new List<RecipeIngredient>
    {
        new RecipeIngredient
        {
            IngredientId = 1,
            Quantity = 200,
            Unit = "g"
        },
        new RecipeIngredient
        {
            IngredientId = 2,
            Quantity = 3,
            Unit = "unidade"
        }
    }
};

Console.WriteLine(recipe.RecipeIngredient.Count);
repository.Create(recipe);
Console.WriteLine("Receita criada com sucesso");


