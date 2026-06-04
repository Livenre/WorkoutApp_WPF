using System;
using System.Collections.Generic;
using System.Windows;

namespace WorkoutApp
{
    public partial class PremiumPlanWindow : Window
    {
        public PremiumPlanWindow(int weeks, int frequency, double weight)
        {
            InitializeComponent();
            txtPlanHeader.Text = $"Програма на {weeks} тижнів. Тренувань на тиждень: {frequency}";

            GeneratePlan(weeks, frequency, weight);
        }

        private void GeneratePlan(int weeks, int frequency, double startWeight)
        {
            List<string> planList = new List<string>();
            double currentBaseWeight = startWeight * 0.4;

            for (int i = 1; i <= weeks; i++)
            {
                currentBaseWeight *= 1.02;

                string weekInfo = $"Тиждень {i}: {frequency} тренування. Робоча вага: {Math.Round(currentBaseWeight, 1)} кг";
                planList.Add(weekInfo);
            }

            lstPlan.ItemsSource = planList;
        }
    }
}