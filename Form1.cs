using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PizzaConstructor.Classes;

namespace PizzaConstructor
{
    public partial class Form1 : Form
    {
        private class IngredientItem
        {
            public string Name { get; set; }
            public int Quantity { get; set; } = 1;

            public IngredientItem(string name)
            {
                Name = name;
            }
        }

        private class PizzaOrderItem
        {
            public string BaseName { get; set; }
            public List<IngredientItem> Ingredients { get; set; } = new List<IngredientItem>();
            public int Quantity { get; set; } = 1;

            public void AddIngredient(string ingredientName)
            {
                var existing = Ingredients.FirstOrDefault(i => i.Name == ingredientName);
                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    Ingredients.Add(new IngredientItem(ingredientName));
                }
            }

            public bool RemoveIngredient(string ingredientName)
            {
                var existing = Ingredients.FirstOrDefault(i => i.Name == ingredientName);
                if (existing != null)
                {
                    if (existing.Quantity > 1)
                    {
                        existing.Quantity--;
                        return true;
                    }
                    else
                    {
                        return Ingredients.Remove(existing);
                    }
                }
                return false;
            }

            public int GetIngredientCount(string ingredientName)
            {
                var existing = Ingredients.FirstOrDefault(i => i.Name == ingredientName);
                return existing?.Quantity ?? 0;
            }

            public decimal GetPrice()
            {
                decimal total = 0;

                var pizzaBase = PizzaBaseManager.FindBase(BaseName);
                if (pizzaBase != null)
                    total += pizzaBase.Price;

                foreach (var ing in Ingredients)
                {
                    var ingredient = IngredientManager.FindIngredient(ing.Name);
                    if (ingredient != null)
                        total += ingredient.Price * ing.Quantity;
                }

                return total * Quantity;
            }

            public override string ToString()
            {
                string ingredients = "";
                if (Ingredients.Count > 0)
                {
                    var ingList = new List<string>();
                    foreach (var ing in Ingredients)
                    {
                        ingList.Add($"{ing.Name} x{ing.Quantity}");
                    }
                    ingredients = $", {string.Join(", ", ingList)}";
                }
                else
                {
                    ingredients = " без ингредиентов";
                }

                return $"{BaseName}{ingredients} x{Quantity} = {GetPrice():0.##} руб.";
            }
        }

        private List<PizzaOrderItem> orderItems = new List<PizzaOrderItem>();
        private PizzaOrderItem currentPizza = null;
        private Dictionary<string, decimal> price = new Dictionary<string, decimal>();

        public Form1()
        {
            InitializeComponent();

            LoadPricesFromManagers();

            this.text_check.ReadOnly = true;
            this.text_check.ScrollBars = ScrollBars.Vertical;
            this.text_check.WordWrap = true;
            this.text_check.BackColor = Color.White;

            this.text_price.ReadOnly = true;
            this.text_price.TextAlign = HorizontalAlignment.Right;
            this.text_price.BackColor = Color.White;

            this.text_num_cheese.BackColor = Color.White;
            this.text_num_tomato.BackColor = Color.White;
            this.text_num_mushrooms.BackColor = Color.White;
            this.text_num_olive.BackColor = Color.White;
            this.text_num_cucumbers.BackColor = Color.White;
            this.text_num_spinach.BackColor = Color.White;
            this.text_num_sausages.BackColor = Color.White;
            this.text_num_salad.BackColor = Color.White;
            this.text_num_onion.BackColor = Color.White;

            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void LoadPricesFromManagers()
        {
            price.Clear();

            foreach (var baseItem in PizzaBaseManager.Bases)
            {
                price[baseItem.Name] = baseItem.Price;
            }

            foreach (var ing in IngredientManager.Ingredients)
            {
                price[ing.Name] = ing.Price;
            }
        }

        private void UpdateOrderDisplay()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("══════════ ЗАКАЗ ══════════");
            sb.AppendLine();

            if (orderItems.Count == 0 && currentPizza == null)
            {
                sb.AppendLine("Заказ пуст");
            }
            else
            {
                for (int i = 0; i < orderItems.Count; i++)
                {
                    sb.AppendLine($"#{i + 1} {orderItems[i].ToString()}");
                }

                if (currentPizza != null && !string.IsNullOrEmpty(currentPizza.BaseName))
                {
                    sb.AppendLine();
                    sb.AppendLine("─── ТЕКУЩАЯ ПИЦЦА ───");
                    sb.AppendLine($"Основа: {currentPizza.BaseName}");

                    if (currentPizza.Ingredients.Count > 0)
                    {
                        sb.AppendLine("Ингредиенты:");
                        foreach (var ing in currentPizza.Ingredients)
                        {
                            sb.AppendLine($"  {ing.Name} x{ing.Quantity}");
                        }
                    }
                    else
                    {
                        sb.AppendLine("Ингредиенты: не добавлены");
                    }

                    sb.AppendLine($"Стоимость: {currentPizza.GetPrice():0.##} руб.");
                }

                decimal total = 0;
                foreach (var item in orderItems)
                    total += item.GetPrice();

                if (currentPizza != null && !string.IsNullOrEmpty(currentPizza.BaseName))
                    total += currentPizza.GetPrice();

                sb.AppendLine();
                sb.AppendLine("──────────────────────────");
                sb.AppendLine($"ИТОГО: {total:0.##} руб.");

                this.text_price.Text = $"{total:0.##} руб.";
            }

            this.text_check.Text = sb.ToString();
        }

        private void UpdateIngredientCounters()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (var pizza in orderItems)
            {
                foreach (var ing in pizza.Ingredients)
                {
                    if (counts.ContainsKey(ing.Name))
                        counts[ing.Name] += ing.Quantity * pizza.Quantity;
                    else
                        counts[ing.Name] = ing.Quantity * pizza.Quantity;
                }
            }

            if (currentPizza != null)
            {
                foreach (var ing in currentPizza.Ingredients)
                {
                    if (counts.ContainsKey(ing.Name))
                        counts[ing.Name] += ing.Quantity * currentPizza.Quantity;
                    else
                        counts[ing.Name] = ing.Quantity * currentPizza.Quantity;
                }
            }

            this.text_num_cheese.Text = counts.ContainsKey("Сыр") ? counts["Сыр"].ToString() : "";
            this.text_num_tomato.Text = counts.ContainsKey("Помидоры") ? counts["Помидоры"].ToString() : "";
            this.text_num_mushrooms.Text = counts.ContainsKey("Грибы") ? counts["Грибы"].ToString() : "";
            this.text_num_olive.Text = counts.ContainsKey("Оливки") ? counts["Оливки"].ToString() : "";
            this.text_num_cucumbers.Text = counts.ContainsKey("Огурцы") ? counts["Огурцы"].ToString() : "";
            this.text_num_spinach.Text = counts.ContainsKey("Шпинат") ? counts["Шпинат"].ToString() : "";
            this.text_num_sausages.Text = counts.ContainsKey("Колбаски") ? counts["Колбаски"].ToString() : "";
            this.text_num_salad.Text = counts.ContainsKey("Зелень") ? counts["Зелень"].ToString() : "";
            this.text_num_onion.Text = counts.ContainsKey("Лук") ? counts["Лук"].ToString() : "";
        }

        private void AddPizzaToOrder()
        {
            if (currentPizza != null && !string.IsNullOrEmpty(currentPizza.BaseName))
            {
                orderItems.Add(currentPizza);
                currentPizza = null;
            }
        }

        private void pb_add_classic_Click(object sender, EventArgs e)
        {
            AddPizzaToOrder();
            currentPizza = new PizzaOrderItem();
            currentPizza.BaseName = "Классическая";
            UpdateOrderDisplay();
        }

        private void pb_add_dark_Click(object sender, EventArgs e)
        {
            AddPizzaToOrder();
            currentPizza = new PizzaOrderItem();
            currentPizza.BaseName = "Темная";
            UpdateOrderDisplay();
        }

        private void pb_add_peperoni_Click(object sender, EventArgs e)
        {
            AddPizzaToOrder();
            currentPizza = new PizzaOrderItem();
            currentPizza.BaseName = "Пепперони";
            UpdateOrderDisplay();
        }

        private void pb_add_italian_Click(object sender, EventArgs e)
        {
            AddPizzaToOrder();
            currentPizza = new PizzaOrderItem();
            currentPizza.BaseName = "Итальянская";
            UpdateOrderDisplay();
        }


        private void pb_delete_classic_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить последнюю классическую пиццу?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            bool removed = false;

            // Сначала проверяем текущую пиццу
            if (currentPizza != null && currentPizza.BaseName == "Классическая")
            {
                currentPizza = null;
                removed = true;
            }
            else
            {
                // Ищем последнюю пиццу с основой "Классическая" в заказе
                for (int i = orderItems.Count - 1; i >= 0; i--)
                {
                    if (orderItems[i].BaseName == "Классическая")
                    {
                        orderItems.RemoveAt(i);
                        removed = true;
                        break;
                    }
                }
            }

            if (removed)
            {
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
            else
            {
                MessageBox.Show("Классическая пицца не найдена в заказе");
            }
        }

        private void pb_delete_black_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить последнюю темную пиццу?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            bool removed = false;

            if (currentPizza != null && currentPizza.BaseName == "Темная")
            {
                currentPizza = null;
                removed = true;
            }
            else
            {
                for (int i = orderItems.Count - 1; i >= 0; i--)
                {
                    if (orderItems[i].BaseName == "Темная")
                    {
                        orderItems.RemoveAt(i);
                        removed = true;
                        break;
                    }
                }
            }

            if (removed)
            {
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
            else
            {
                MessageBox.Show("Темная пицца не найдена в заказе");
            }
        }

        private void pb_delete_peperoni_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить последнюю пепперони?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            bool removed = false;

            if (currentPizza != null && currentPizza.BaseName == "Пепперони")
            {
                currentPizza = null;
                removed = true;
            }
            else
            {
                for (int i = orderItems.Count - 1; i >= 0; i--)
                {
                    if (orderItems[i].BaseName == "Пепперони")
                    {
                        orderItems.RemoveAt(i);
                        removed = true;
                        break;
                    }
                }
            }

            if (removed)
            {
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
            else
            {
                MessageBox.Show("Пепперони не найдена в заказе");
            }
        }

        private void pb_delete_italyan_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Удалить последнюю итальянскую пиццу?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            bool removed = false;

            if (currentPizza != null && currentPizza.BaseName == "Итальянская")
            {
                currentPizza = null;
                removed = true;
            }
            else
            {
                for (int i = orderItems.Count - 1; i >= 0; i--)
                {
                    if (orderItems[i].BaseName == "Итальянская")
                    {
                        orderItems.RemoveAt(i);
                        removed = true;
                        break;
                    }
                }
            }

            if (removed)
            {
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
            else
            {
                MessageBox.Show("Итальянская пицца не найдена в заказе");
            }
        }




        private void pb_add_cheese_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Сыр");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_tomato_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Помидоры");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_mushrooms_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Грибы");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_olive_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Оливки");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_cucumbers_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Огурцы");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_spinach_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Шпинат");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_sausages_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Колбаски");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_salad_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Зелень");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_add_onion_Click(object sender, EventArgs e)
        {
            if (currentPizza == null || string.IsNullOrEmpty(currentPizza.BaseName))
            {
                MessageBox.Show("Сначала выберите основу для пиццы!");
                return;
            }

            currentPizza.AddIngredient("Лук");
            UpdateOrderDisplay();
            UpdateIngredientCounters();
        }

        private void pb_delete_cheese_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Сыр");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_tomato_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Помидоры");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_mushrooms_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Грибы");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_olive_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Оливки");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_cucumbers_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Огурцы");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_spinach_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Шпинат");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_sausages_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Колбаски");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_salad_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Зелень");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_delete_onion_Click(object sender, EventArgs e)
        {
            if (currentPizza != null)
            {
                currentPizza.RemoveIngredient("Лук");
                UpdateOrderDisplay();
                UpdateIngredientCounters();
            }
        }

        private void pb_checkout_Click(object sender, EventArgs e)
        {
            AddPizzaToOrder();

            if (orderItems.Count == 0)
            {
                MessageBox.Show("Заказ пуст!");
                return;
            }

            decimal total = 0;
            foreach (var item in orderItems)
            {
                total += item.GetPrice();
            }

            string message = $"ЗАКАЗ ОФОРМЛЕН!\n\n";
            message += $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}\n";
            message += $"Позиций: {orderItems.Count}\n";
            message += $"Сумма: {total:0.##} руб.\n\n";
            message += "Спасибо за покупку!";

            MessageBox.Show(message, "Оформление заказа",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            orderItems.Clear();
            currentPizza = null;


            UpdateOrderDisplay();
            UpdateIngredientCounters();


            this.text_price.Text = "0 руб.";


            StringBuilder sb = new StringBuilder();
            sb.AppendLine("══════════ ЗАКАЗ ══════════");
            sb.AppendLine();
            sb.AppendLine("Заказ пуст");
            this.text_check.Text = sb.ToString();
        }

        private void pb_clear_order_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Очистить весь заказ?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                orderItems.Clear();
                currentPizza = null;
                UpdateOrderDisplay();
                UpdateIngredientCounters();
                this.text_price.Text = "0 руб.";
            }
        }

    }
}