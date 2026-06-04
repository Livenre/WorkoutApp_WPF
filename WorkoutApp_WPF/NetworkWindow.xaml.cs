using System.Windows;

namespace WorkoutApp
{
    public partial class NetworkWindow : Window
    {
        public NetworkWindow()
        {
            InitializeComponent();
        }

        private void SaveNetwork_Click(object sender, RoutedEventArgs e)
        {
            int selectedCount = lstAllExercises.SelectedItems.Count;

            if (selectedCount > 0)
            {
                MessageBox.Show($"Мережу успішно створено! Вона складається з {selectedCount} вправ.\n\nТепер ви можете виконувати їх циклічно.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Оберіть хоча б одну вправу для створення мережі!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}