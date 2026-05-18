using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJETO_FINAL.Models
{
    public class RecipeIngredient
    {
        public int Id { get; set; }

        public int RecipeId { get; set; }
        public int IngredientId { get; set; }

        public double Quantity { get; set; }
        public string? Unit { get; set; }
        public string? IngredientName { get; set; }

        public Recipe? Recipe { get; set; }
        public Ingredient? Ingredient { get; set; }
    }
}
