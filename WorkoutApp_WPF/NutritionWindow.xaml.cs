using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Collections.ObjectModel;

namespace WorkoutApp
{
    public partial class NutritionWindow : Window
    {
        private int _dailyNorm;
        private int _totalEaten = 0;
        public ObservableCollection<FoodItem> EatenFoods { get; set; } = new ObservableCollection<FoodItem>();

        public NutritionWindow(int dailyNorm)
        {
            InitializeComponent();
            _dailyNorm = dailyNorm;
            txtNorm.Text = $"Денна норма: {_dailyNorm} ккал";
            lstFood.ItemsSource = EatenFoods;
            UpdateSummary();
        }

        private void AddFood_Click(object sender, RoutedEventArgs e)
        {
            string foodName = txtFoodName.Text.Trim();
            if (string.IsNullOrEmpty(foodName)) return;

            if (int.TryParse(txtFoodCalories.Text, out int calories) && calories > 0)
            {
                EatenFoods.Add(new FoodItem { Name = foodName, Calories = calories });
                _totalEaten += calories;
                UpdateSummary();

                txtFoodName.Text = "";
                txtFoodCalories.Text = "";
            }
            else
            {
                MessageBox.Show("Введіть коректну кількість калорій!");
            }
        }

        private void UpdateSummary()
        {
            int remaining = _dailyNorm - _totalEaten;

            if (remaining >= 0)
            {
                txtStatus.Text = $"Залишилось: {remaining} ккал (З'їдено: {_totalEaten})";
                txtStatus.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                txtStatus.Text = $"Перебір на: {System.Math.Abs(remaining)} ккал! (З'їдено: {_totalEaten})";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void ClearFood_Click(object sender, RoutedEventArgs e)
        {
            EatenFoods.Clear();
            _totalEaten = 0;
            UpdateSummary();
        }
    }
}
