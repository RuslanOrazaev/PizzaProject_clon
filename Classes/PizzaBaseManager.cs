using System;
using System.Collections.Generic;
using System.Linq;

namespace PizzaConstructor.Classes
{
    public static class PizzaBaseManager
    {
        public static List<PizzaBase> Bases = new List<PizzaBase>();

        static PizzaBaseManager()
        {
            Bases.Add(new PizzaBase("Классическая", 200, true));
            Bases.Add(new PizzaBase("Темная", 175));
            Bases.Add(new PizzaBase("Пепперони", 200));
            Bases.Add(new PizzaBase("Итальянская", 230));
        }

        public static bool AddBase(string name, decimal price, bool isClassic = false)
        {
            foreach (var b in Bases)
            {
                if (b.Name.ToLower() == name.ToLower())
                {
                    return false;
                }
            }

            //if (!isClassic)
            //{
            //    PizzaBase classicBase = null;



            //    foreach (var b in Bases)
            //    {
            //        if (b.IsClassic)
            //        {
            //            classicBase = b;
            //            break;
            //        }
            //    }

            //    if (classicBase != null)
            //    {
            //        decimal maxPrice = classicBase.Price * 1.2m;
            //        if (price > maxPrice)
            //        {
            //            return false;
            //        }
            //    }
            //}

            Bases.Add(new PizzaBase(name, price, isClassic));
            return true;
        }

        public static bool RemoveBase(PizzaBase pizzaBase)
        {
            if (pizzaBase.IsClassic)
            {
                int classicCount = 0;
                foreach (var b in Bases)
                {
                    if (b.IsClassic) classicCount++;
                }

                if (classicCount == 1)
                {
                    return false; // нельзя удалить единственную классическую основу
                }
            }

            return Bases.Remove(pizzaBase);
        }

        public static PizzaBase FindBase(string name)
        {
            foreach (var b in Bases)
            {
                if (b.Name.ToLower() == name.ToLower())
                {
                    return b;
                }
            }
            return null;
        }

        public static PizzaBase GetClassicBase()
        {
            foreach (var b in Bases)
            {
                if (b.IsClassic)
                {
                    return b;
                }
            }
            // нет классической, возвращаем первую
            return Bases.Count > 0 ? Bases[0] : null;
        }

        public static List<PizzaBase> GetAllBases()
        {
            return Bases;
        }
    }
}