using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaConstructor.Classes
{
    public class Ingredient : MenuItem
    {
        public Ingredient(string name, decimal price) : base(name, price)
        {
        }

        public string DisplayName => $"{Name} (+{Price} руб.)";
    }
}
