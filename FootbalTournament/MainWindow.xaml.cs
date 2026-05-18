using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Linq;
using System.ComponentModel;
using System.Windows.Data;

namespace FootbalTournament
{
    public partial class MainWindow : Window
    {
        private DataManager _dataManager;
        private ObservableCollection<Team> _teams;

        public MainWindow()
        {
            InitializeComponent();

            _dataManager = new DataManager();
            _teams = new ObservableCollection<Team>();

            UpdateGrid();
        }

        private void UpdateGrid()
        {
            if (TournamentGrid.ItemsSource != _teams)
            {
                TournamentGrid.ItemsSource = _teams;
            }
        }

        private void MenuOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON файли (*.json)|*.json|Всі файли (*.*)|*.*";
            openFileDialog.Title = "Оберіть файл бази турніру";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _teams = new ObservableCollection<Team>(_dataManager.LoadData(openFileDialog.FileName));
                    UpdateGrid();
                    StatusText.Text = $"Завантажено базу: {openFileDialog.FileName}";

                    MessageBox.Show("Дані успішно завантажено!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка читання", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON файли (*.json)|*.json|Всі файли (*.*)|*.*";
            saveFileDialog.Title = "Зберегти базу турніру як...";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    _dataManager.SaveData(_teams.ToList(), saveFileDialog.FileName);
                    StatusText.Text = $"Збережено в: {saveFileDialog.FileName}";
                    MessageBox.Show("Дані успішно збережено!", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void MenuAddTeam_Click(object sender, RoutedEventArgs e)
        {
            AddTeamWindow addWindow = new AddTeamWindow();

            addWindow.Owner = this;

            if (addWindow.ShowDialog() == true)
            {
                Team newTeam = addWindow.CreatedTeam;

                _teams.Add(newTeam);

                StatusText.Text = $"Команду '{newTeam.Name}' успішно додано до турніру.";
            }
        }

        private void MenuAbout_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow aboutWin = new AboutWindow();
            aboutWin.Owner = this;
            aboutWin.ShowDialog();
        }

        private void TournamentGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Team selectedTeam = TournamentGrid.SelectedItem as Team;

            if (selectedTeam != null)
            {
                TeamPlayersWindow playersWindow = new TeamPlayersWindow(selectedTeam);
                playersWindow.Owner = this;
                playersWindow.ShowDialog();
            }
        }

        private void SearchInput_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (TournamentGrid.ItemsSource == null) return;

            ICollectionView view = CollectionViewSource.GetDefaultView(TournamentGrid.ItemsSource);

            string filterText = SearchInput.Text.ToLower();

            view.Filter = item =>
            {
                if (string.IsNullOrWhiteSpace(filterText)) return true;

                if (item is Team team)
                {
                    return team.Name.ToLower().Contains(filterText);
                }

                return false;
            };
        }

        private void MenuDeleteTeam_Click(object sender, RoutedEventArgs e)
        {
            if (TournamentGrid.SelectedItem is Team selectedTeam)
            {
                MessageBoxResult result = MessageBox.Show(
                    $"Ви дійсно хочете видалити команду '{selectedTeam.Name}' та всіх її гравців?\nЦю дію неможливо скасувати.",
                    "Підтвердження видалення",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _teams.Remove(selectedTeam);
                    StatusText.Text = $"Команду '{selectedTeam.Name}' успішно видалено.";
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, спочатку клікніть на команду в таблиці, яку хочете видалити.",
                                "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MenuEditTeam_Click(object sender, RoutedEventArgs e)
        {
            if (TournamentGrid.SelectedItem is Team selectedTeam)
            {
                AddTeamWindow editWindow = new AddTeamWindow(selectedTeam);
                editWindow.Owner = this;

                if (editWindow.ShowDialog() == true)
                {
                    selectedTeam.Name = editWindow.CreatedTeam.Name;
                    selectedTeam.City = editWindow.CreatedTeam.City;
                    selectedTeam.Wins = editWindow.CreatedTeam.Wins;
                    selectedTeam.Draws = editWindow.CreatedTeam.Draws;
                    selectedTeam.Losses = editWindow.CreatedTeam.Losses;
                    selectedTeam.GamesPlayed = editWindow.CreatedTeam.GamesPlayed;
                    selectedTeam.GoalsScored = editWindow.CreatedTeam.GoalsScored;
                    selectedTeam.GoalsConceded = editWindow.CreatedTeam.GoalsConceded;

                    TournamentGrid.Items.Refresh();

                    StatusText.Text = $"Дані команди '{selectedTeam.Name}' успішно оновлено.";
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, спочатку оберіть команду в таблиці для редагування.",
                                "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MenuStats_Click(object sender, RoutedEventArgs e)
        {
            List<Team> teamsList = _teams.ToList();

            TournamentStatsWindow statsWin = new TournamentStatsWindow(teamsList);
            statsWin.Owner = this;
            statsWin.ShowDialog();
        }
    }
}