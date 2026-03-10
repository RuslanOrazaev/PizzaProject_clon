using PizzaConstructor;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaConstructor.Classes
{
    public class Pizza : MenuItem
    {
        public PizzaBase        Base { get; set; }
        public List<Ingredient> Ingredients { get; set; }

        public Pizza(string name, PizzaBase pizzaBase) : base(name, pizzaBase.Price)
        {
            Base        = pizzaBase;
            Ingredients = new List<Ingredient>();
            UpdatePrice();
        }

        public void AddIngredient(Ingredient ingredient)
        {
            if (!Ingredients.Contains(ingredient))
            {
                Ingredients.Add(ingredient);
                UpdatePrice();
            }
        }

        public void RemoveIngredient(Ingredient ingredient)
        {
            if (Ingredients.Remove(ingredient))
            {
                UpdatePrice();
            }
        }

        public void UpdatePrice()
        {
            Price = Base.Price + Ingredients.Sum(i => i.Price);
        }

        public bool ContainsIngredient(string ingredientName)
        {
            return Ingredients.Any(i => i.Name.Equals(ingredientName, StringComparison.OrdinalIgnoreCase));
        }

        public override string ToString()
        {
            string ingredients = Ingredients.Any()
                ? string.Join(", ", Ingredients.Select(i => i.Name))
                : "без ингредиентов";
            return $"{Name} (основа: {Base.Name}, {ingredients}) - {Price} руб.";
        }
    }
}
