using System;
using System.Windows;
using System.Windows.Controls;

namespace FootbalTournament
{
    public partial class AddPlayerWindow : Window
    {
        public Player CreatedPlayer { get; private set; }

        private int _maxMatchesAllowed;

        public AddPlayerWindow(int maxMatchesAllowed)
        {
            InitializeComponent();
            _maxMatchesAllowed = maxMatchesAllowed;
        }

        public AddPlayerWindow(Player playerToEdit, int maxMatchesAllowed) : this(maxMatchesAllowed)
        {
            this.Title = "Редагувати параметри гравця";

            LastNameInput.Text = playerToEdit.LastName;
            FirstNameInput.Text = playerToEdit.FirstName;
            MatchesInput.Text = playerToEdit.MatchesPlayed.ToString();
            GoalsInput.Text = playerToEdit.Goals.ToString();
            AssistsInput.Text = playerToEdit.Assists.ToString();
            YellowCardsInput.Text = playerToEdit.YellowCards.ToString();
            RedCardsInput.Text = playerToEdit.RedCards.ToString();

            foreach (ComboBoxItem item in PositionInput.Items)
            {
                if (item.Content.ToString() == playerToEdit.Position)
                {
                    PositionInput.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameInput.Text) || string.IsNullOrWhiteSpace(LastNameInput.Text))
            {
                MessageBox.Show("Прізвище та ім'я гравця обов'язкові для заповнення!",
                                "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(MatchesInput.Text, out int matches) || matches < 0 ||
                !int.TryParse(GoalsInput.Text, out int goals) || goals < 0 ||
                !int.TryParse(AssistsInput.Text, out int assists) || assists < 0 ||
                !int.TryParse(YellowCardsInput.Text, out int yellow) || yellow < 0 ||
                !int.TryParse(RedCardsInput.Text, out int red) || red < 0)
            {
                MessageBox.Show("Усі статистичні показники мають бути невід'ємними цілими числами!",
                                "Помилка введення даних", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (matches > _maxMatchesAllowed)
            {
                MessageBox.Show($"Гравець не міг зіграти більше матчів, ніж уся команда!\nМаксимально допустима кількість для цієї команди: {_maxMatchesAllowed}",
                                "Помилка логіки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string position = (PositionInput.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Гравець";

            CreatedPlayer = new Player
            {
                FirstName = FirstNameInput.Text.Trim(),
                LastName = LastNameInput.Text.Trim(),
                Position = position,
                MatchesPlayed = matches,
                Goals = goals,
                Assists = assists,
                YellowCards = yellow,
                RedCards = red,
                BirthDate = DateTime.Now.AddYears(-22)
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