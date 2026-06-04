using System;
using System.Collections.Generic;
using System.Windows;

namespace WorkoutApp
{
    public partial class ExerciseWindow : Window
    {
        public ExerciseWindow(string muscleGroup, UserProfile profile)
        {
            InitializeComponent();
            txtTitle.Text = $"Вправи для групи: {muscleGroup}";

            LoadExercises(muscleGroup, profile);
        }

        private void LoadExercises(string muscleGroup, UserProfile profile)
        {
            List<Exercise> exercises = new List<Exercise>();

            int reps = profile.Level == "Новачок" ? 12 : profile.Level == "Середній" ? 10 : 8;
            int sets = profile.Level == "Новачок" ? 3 : 4;

            double weightCoefficient = profile.Gender == "Чоловік" ? 0.5 : 0.3;
            if (profile.Level == "Профі") weightCoefficient += 0.2;

            double recommendedWeight = Math.Round(profile.Weight * weightCoefficient, 1);
            string recText = $"Рекомендація: {sets} підходи по {reps} разів. Вага: {recommendedWeight} кг";

            if (muscleGroup == "Груди")
            {
                exercises.Add(new Exercise { Name = "Жим лежачи", Description = "Базова вправа для грудних м'язів.", ImageUrl = "https://dummyimage.com/100x100/ccc/000.png&text=Bench+Press", Recommendation = recText });
                exercises.Add(new Exercise { Name = "Віджимання", Description = "Класичні віджимання від підлоги.", ImageUrl = "https://dummyimage.com/100x100/ccc/000.png&text=Pushups", Recommendation = $"Рекомендація: 3 підходи на максимум разів. Вага: власна" });
            }
            else if (muscleGroup == "Спина")
            {
                exercises.Add(new Exercise { Name = "Підтягування", Description = "Широким хватом для найширших м'язів.", ImageUrl = "https://dummyimage.com/100x100/ccc/000.png&text=Pullups", Recommendation = $"Рекомендація: {sets} підходи по {reps - 2} разів. Вага: власна" });
                exercises.Add(new Exercise { Name = "Тяга штанги в нахилі", Description = "Розвиває товщину спини.", ImageUrl = "https://dummyimage.com/100x100/ccc/000.png&text=Row", Recommendation = recText });
            }
            else
            {
                exercises.Add(new Exercise { Name = $"Вправа на {muscleGroup} 1", Description = "Опис вправи з правильною технікою.", ImageUrl = "https://dummyimage.com/100x100/ccc/000.png&text=Exercise", Recommendation = recText });
            }

            lstExercises.ItemsSource = exercises;
        }
    }
}