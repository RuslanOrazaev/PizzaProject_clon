using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaConstructor.Classes
{
    public static class PizzaManager
    {
        public static List<Pizza> Pizzas = new List<Pizza>();

        static PizzaManager()
        {
            PizzaBase classic  = PizzaBaseManager.FindBase("Классическая");
            PizzaBase dark     = PizzaBaseManager.FindBase("Темная");
            PizzaBase peperoni = PizzaBaseManager.FindBase("Пепперони");
            PizzaBase italian  = PizzaBaseManager.FindBase("Итальянская");

            if (classic != null)
                Pizzas.Add(new Pizza("Классическая", classic));

            if (dark != null)
                Pizzas.Add(new Pizza("Темная", dark));

            if (peperoni != null)
                Pizzas.Add(new Pizza("Пепперони", peperoni));

            if (italian != null)
                Pizzas.Add(new Pizza("Итальянская", italian));
        }

        public static bool AddPizza(Pizza pizza)
        {
            foreach (var p in Pizzas)
            {
                if (p.Name.ToLower() == pizza.Name.ToLower())
                {
                    return false;
                }
            }

            Pizzas.Add(pizza);
            return true;
        }

        public static bool RemovePizza(Pizza pizza)
        {
            return Pizzas.Remove(pizza);
        }

        public static Pizza FindPizza(string name)
        {
            foreach (var p in Pizzas)
            {
                if (p.Name.ToLower() == name.ToLower())
                {
                    return p;
                }
            }
            return null;
        }

        public static List<Pizza> GetAllPizzas()
        {
            return Pizzas;
        }

        public static List<Pizza> FindPizzasWithIngredient(string ingredientName)
        {
            List<Pizza> result = new List<Pizza>();

            foreach (var pizza in Pizzas)
            {
                foreach (var ing in pizza.Ingredients)
                {
                    if (ing.Name.ToLower() == ingredientName.ToLower())
                    {
                        result.Add(pizza);
                        break;
                    }
                }
            }

            return result;
        }

        public static List<Pizza> FindPizzasWithBase(string baseName)
        {
            List<Pizza> result = new List<Pizza>();

            foreach (var pizza in Pizzas)
            {
                if (pizza.Base.Name.ToLower() == baseName.ToLower())
                {
                    result.Add(pizza);
                }
            }

            return result;
        }
    }
}
