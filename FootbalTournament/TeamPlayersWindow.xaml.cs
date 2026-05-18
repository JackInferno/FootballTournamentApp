using System.Windows;

namespace FootbalTournament
{
    public partial class TeamPlayersWindow : Window
    {
        private Team _currentTeam;

        public TeamPlayersWindow(Team selectedTeam)
        {
            InitializeComponent();

            _currentTeam = selectedTeam;

            TeamNameHeader.Text = $"СКЛАД КОМАНДИ: {_currentTeam.Name.ToUpper()} ({_currentTeam.City})";

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            PlayersGrid.ItemsSource = null;
            PlayersGrid.ItemsSource = _currentTeam.Players;
        }

        private void AddPlayer_Click(object sender, RoutedEventArgs e)
        {
            AddPlayerWindow addPlayerWin = new AddPlayerWindow(_currentTeam.GamesPlayed);
            addPlayerWin.Owner = this;

            if (addPlayerWin.ShowDialog() == true)
            {
                _currentTeam.AddPlayer(addPlayerWin.CreatedPlayer);
                RefreshGrid();
            }
        }

        private void DeletePlayer_Click(object sender, RoutedEventArgs e)
        {
            if (PlayersGrid.SelectedItem is Player selectedPlayer)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Ви дійсно хочете видалити гравця '{selectedPlayer.FirstName} {selectedPlayer.LastName}'?",
                    "Підтвердження видалення",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _currentTeam.Players.Remove(selectedPlayer);

                    RefreshGrid();
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, спочатку оберіть гравця в таблиці.",
                                "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditPlayer_Click(object sender, RoutedEventArgs e)
        {
            if (PlayersGrid.SelectedItem is Player selectedPlayer)
            {
                AddPlayerWindow editPlayerWin = new AddPlayerWindow(selectedPlayer, _currentTeam.GamesPlayed);
                editPlayerWin.Owner = this;

                if (editPlayerWin.ShowDialog() == true)
                {
                    selectedPlayer.FirstName = editPlayerWin.CreatedPlayer.FirstName;
                    selectedPlayer.LastName = editPlayerWin.CreatedPlayer.LastName;
                    selectedPlayer.Position = editPlayerWin.CreatedPlayer.Position;
                    selectedPlayer.MatchesPlayed = editPlayerWin.CreatedPlayer.MatchesPlayed;
                    selectedPlayer.Goals = editPlayerWin.CreatedPlayer.Goals;
                    selectedPlayer.Assists = editPlayerWin.CreatedPlayer.Assists;
                    selectedPlayer.YellowCards = editPlayerWin.CreatedPlayer.YellowCards;
                    selectedPlayer.RedCards = editPlayerWin.CreatedPlayer.RedCards;

                    RefreshGrid();
                    MessageBox.Show("Дані гравця успішно оновлено!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, спочатку оберіть гравця в таблиці для редагування.",
                                "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}