using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaConstructor.Classes
{
    public static class IngredientManager
    {
        public static List<Ingredient> Ingredients = new List<Ingredient>();

        static IngredientManager()
        {
            Ingredients.Add(new Ingredient("Сыр", 15));
            Ingredients.Add(new Ingredient("Помидоры", 12));
            Ingredients.Add(new Ingredient("Грибы", 10));
            Ingredients.Add(new Ingredient("Оливки", 25));
            Ingredients.Add(new Ingredient("Огурцы", 20));
            Ingredients.Add(new Ingredient("Шпинат", 22));
            Ingredients.Add(new Ingredient("Колбаски", 14));
            Ingredients.Add(new Ingredient("Зелень", 28));
            Ingredients.Add(new Ingredient("Лук", 30));
        }

        public static bool AddIngredient(string name, decimal price)
        {
            foreach (var ing in Ingredients)
            {
                if (ing.Name.ToLower() == name.ToLower())
                {
                    return false;
                }
            }

            Ingredients.Add(new Ingredient(name, price));
            return true;
        }

        public static bool RemoveIngredient(Ingredient ingredient)
        {
            return Ingredients.Remove(ingredient);
        }

        public static Ingredient FindIngredient(string name)
        {
            foreach (var ing in Ingredients)
            {
                if (ing.Name.ToLower() == name.ToLower())
                {
                    return ing;
                }
            }
            return null;
        }

        public static List<Ingredient> GetAllIngredients()
        {
            return Ingredients;
        }

        public static List<Ingredient> FilterIngredients(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                return Ingredients;
            }

            List<Ingredient> result = new List<Ingredient>();
            foreach (var ing in Ingredients)
            {
                if (ing.Name.ToLower().Contains(searchText.ToLower()))
                {
                    result.Add(ing);
                }
            }
            return result;
        }
    }
}