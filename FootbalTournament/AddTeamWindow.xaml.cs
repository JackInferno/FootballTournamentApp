using System;
using System.Windows;

namespace FootbalTournament
{
    public partial class AddTeamWindow : Window
    {
        public Team CreatedTeam { get; private set; }

        public AddTeamWindow()
        {
            InitializeComponent();
        }
        public AddTeamWindow(Team teamToEdit) : this()
        {
            this.Title = "Редагувати параметри команди";

            NameInput.Text = teamToEdit.Name;
            CityInput.Text = teamToEdit.City;
            WinsInput.Text = teamToEdit.Wins.ToString();
            DrawsInput.Text = teamToEdit.Draws.ToString();
            LossesInput.Text = teamToEdit.Losses.ToString();
            GoalsScoredInput.Text = teamToEdit.GoalsScored.ToString();
            GoalsConcededInput.Text = teamToEdit.GoalsConceded.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameInput.Text) || string.IsNullOrWhiteSpace(CityInput.Text))
            {
                MessageBox.Show("Назва команди та місто обов'язкові для заповнення!",
                                "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(WinsInput.Text, out int wins) || wins < 0 ||
                !int.TryParse(DrawsInput.Text, out int draws) || draws < 0 ||
                !int.TryParse(LossesInput.Text, out int losses) || losses < 0 ||
                !int.TryParse(GoalsScoredInput.Text, out int goalsScored) || goalsScored < 0 ||
                !int.TryParse(GoalsConcededInput.Text, out int goalsConceded) || goalsConceded < 0)
            {
                MessageBox.Show("Статистичні показники повинні бути невід'ємними цілими числами!",
                                "Помилка введення даних", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CreatedTeam = new Team
            {
                Name = NameInput.Text.Trim(),
                City = CityInput.Text.Trim(),
                Wins = wins,
                Draws = draws,
                Losses = losses,
                GamesPlayed = wins + draws + losses,
                GoalsScored = goalsScored,
                GoalsConceded = goalsConceded
            };

            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}