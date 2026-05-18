using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace FootbalTournament
{
    public partial class TournamentStatsWindow : Window
    {
        public TournamentStatsWindow(List<Team> teams)
        {
            InitializeComponent();

            if (teams == null || teams.Count == 0)
            {
                return;
            }
            int totalMatches = teams.Sum(t => t.GamesPlayed) / 2;
            TxtTotalMatches.Text = totalMatches.ToString();
            int totalGoals = teams.Sum(t => t.GoalsScored);
            TxtTotalGoals.Text = totalGoals.ToString();

            var bestAttackTeam = teams.OrderByDescending(t => t.GoalsScored).FirstOrDefault();
            if (bestAttackTeam != null)
            {
                TxtBestAttack.Text = $"{bestAttackTeam.Name} ({bestAttackTeam.GoalsScored} голів)";
            }

            var topScorer = teams
                .SelectMany(t => t.Players)
                .OrderByDescending(p => p.Goals)
                .FirstOrDefault();

            if (topScorer != null && topScorer.Goals > 0)
            {
                TxtTopScorer.Text = $"{topScorer.FirstName} {topScorer.LastName} ({topScorer.Goals} голів)";
            }
            else
            {
                TxtTopScorer.Text = "Гравці або голи відсутні";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}