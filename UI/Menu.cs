using PROJETO_FINAL.Models;
using PROJETO_FINAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJETO_FINAL.UI
{
    public class Menu
    {
        public static void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== INICIALIZANDO ===");
                Thread.Sleep(1000);
                Console.Clear();
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1 - Criar receitas");
                Console.WriteLine("2 - Buscar receita por ID");
                Console.WriteLine("3 - Listar receitas");
                Console.WriteLine("4 - Deletar receitas");
                Console.WriteLine("0 - Logout");
                Console.Write("Selecione uma opção: ");
                string option = Console.ReadLine();
                switch (option)
                {
                    case "1":
                        Console.Clear();
                        RecipeRepository repositoryCreate = new RecipeRepository();
                        Recipe recipeCreate = new Recipe();
                        Console.WriteLine("Titulo: ");
                        recipeCreate.Title = Console.ReadLine();
                        Console.WriteLine("Modo de Preparo:");
                        recipeCreate.PreparationMethod = Console.ReadLine();
                        Console.WriteLine("Tempo de Preparo: ");
                        recipeCreate.PreparationTime = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("ID da Categoria: ");
                        recipeCreate.CategoryId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("ID da Difficuldade: ");
                        recipeCreate.DifficultyId = Convert.ToInt32(Console.ReadLine());

                        recipeCreate.RecipeIngredient = new List<RecipeIngredient>();

                        repositoryCreate.Create(recipeCreate);
                        Console.WriteLine("Receita criada!");

                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();

                        RecipeRepository repositoryRetrieve = new RecipeRepository();
                        Console.WriteLine("Digite o ID da receita: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Recipe? recipeRetrieve = repositoryRetrieve.RetrievedById(id);
                        if (recipeRetrieve != null)
                        {
                            Console.WriteLine($"Receita: {recipeRetrieve.Title}");
                            Console.WriteLine($"Categoria: {recipeRetrieve.CategoryName}");
                            Console.WriteLine($"Dificuldade: {recipeRetrieve.DifficultyName}");
                            Console.WriteLine($"Tempo: {recipeRetrieve.PreparationTime} minutos");
                            Console.WriteLine("\nIngredientes:");

                            foreach (var ingredient in recipeRetrieve.RecipeIngredient)
                            {
                                Console.WriteLine(
                                    $"- {ingredient.IngredientName} | " +
                                    $"{ingredient.Quantity} {ingredient.Unit}"
                                );
                            }
                        }
                        else
                            Console.WriteLine("Receita nao encontrada");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        RecipeRepository repositoryRetrieveAll = new RecipeRepository();

                        List<Recipe> recipeList = repositoryRetrieveAll.RetrieveAll();
                        foreach (Recipe recipe in recipeList)
                        {
                            Console.WriteLine($"{recipe.Id} - {recipe.Title}");
                        }
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.Clear();
                        RecipeRepository repositoryDelete = new RecipeRepository();
                        Console.WriteLine("Digite o ID a ser deletado");
                        int idToDelete = Convert.ToInt32(Console.ReadLine());
                        Recipe? recipeDelete = repositoryDelete.RetrievedById(idToDelete);
                        if (recipeDelete != null)
                        {
                            repositoryDelete.Delete(idToDelete);
                            Console.WriteLine($"Receita {recipeDelete.Title} deletada.");
                            Console.ReadKey();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Receita nao encontrada.");
                            Console.ReadKey();
                            break;
                        }

                    case "0":
                        return;
                }
            }
        }
    }
}
