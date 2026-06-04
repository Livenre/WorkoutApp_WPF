using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WorkoutApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MuscleGroup_Click(object sender, RoutedEventArgs e)
        {
            Button? btn = sender as Button;
            string selectedMuscle = btn.Content.ToString();

            double.TryParse(txtWeight.Text, out double weight);

            UserProfile profile = new UserProfile
            {
                Gender = (cmbGender.SelectedItem as ComboBoxItem).Content.ToString(),
                Weight = weight > 0 ? weight : 70,
                Level = "Середній"
            };

            ExerciseWindow exWindow = new ExerciseWindow(selectedMuscle, profile);
            exWindow.Show();
        }

        private void OpenNutrition_Click(object sender, RoutedEventArgs e)
        {
            double.TryParse(txtWeight.Text, out double weight);
            double.TryParse(txtHeight.Text, out double height);
            double.TryParse(txtAge.Text, out double age);

            if (weight <= 0) weight = 70;
            if (height <= 0) height = 175;
            if (age <= 0) age = 20;

            bool isMale = (cmbGender.SelectedItem as ComboBoxItem).Content.ToString() == "Чоловік";

            double bmr = (10 * weight) + (6.25 * height) - (5 * age);
            bmr = isMale ? bmr + 5 : bmr - 161;

            double activityCoeff = 1.2;
            int activityIndex = cmbActivity.SelectedIndex;
            if (activityIndex == 1) activityCoeff = 1.375;
            else if (activityIndex == 2) activityCoeff = 1.55;

            double tdee = bmr * activityCoeff;

            int goalIndex = cmbGoal.SelectedIndex;
            if (goalIndex == 0) tdee -= 400;
            else if (goalIndex == 2) tdee += 400;

            int dailyNorm = (int)Math.Round(tdee);

            NutritionWindow nutritionWindow = new NutritionWindow(dailyNorm);
            nutritionWindow.Show();
        }

        private void GeneratePremiumPlan_Click(object sender, RoutedEventArgs e)
        {
            int weeks = 4;
            if (cmbPeriod.SelectedIndex == 1) weeks = 12;
            else if (cmbPeriod.SelectedIndex == 2) weeks = 24;
            else if (cmbPeriod.SelectedIndex == 3) weeks = 48;

            int frequency = int.Parse((cmbFreq.SelectedItem as ComboBoxItem).Content.ToString());
            double.TryParse(txtWeight.Text, out double userWeight);
            if (userWeight <= 0) userWeight = 70;

            PremiumPlanWindow planWindow = new PremiumPlanWindow(weeks, frequency, userWeight);
            planWindow.Show();
        }

        private void OpenNetwork_Click(object sender, RoutedEventArgs e)
        {
            NetworkWindow netWindow = new NetworkWindow();
            netWindow.Show();
        }
    }

    public class UserProfile
    {
        public string Gender { get; set; }
        public double Weight { get; set; }
        public string Level { get; set; }
    }

    public class Exercise
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Recommendation { get; set; }
    }

    public class FoodItem
    {
        public string Name { get; set; }
        public int Calories { get; set; }
        public string DisplayText => $"{Name} — {Calories} ккал";
    }

}