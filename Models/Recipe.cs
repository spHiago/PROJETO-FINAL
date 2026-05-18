using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PROJETO_FINAL.Models;

namespace PROJETO_FINAL.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? PreparationMethod { get; set; }
        public int PreparationTime { get; set; }
        public int CategoryId { get; set; }
        public int DifficultyId { get; set; }
        public string? CategoryName { get; set; }
        public string? DifficultyName { get; set; }

        public Category? Category { get; set; }
        public Difficulty? Difficulty { get; set; }
        public List <RecipeIngredient> RecipeIngredient { get; set; }
    }
}
