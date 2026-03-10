using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaConstructor.Classes
{
    // Основа для пиццы
    public class PizzaBase : MenuItem
    {
        public bool IsClassic { get; set; }

        public PizzaBase(string name, decimal price, bool isClassic = false) : base(name, price)
        {
            IsClassic = isClassic;
        }

        public string DisplayName => $"{Name} (основа, {Price} руб.)";
    }
}
