using FootbalTournament;
using System.Collections.Generic;
using System.Linq;

namespace FootbalTournament
{
    public class Team
    {
        public string Name { get; set; }
        public string City { get; set; }
        public List<Player> Players { get; set; } = new List<Player>();

        public int GamesPlayed { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int GoalsScored { get; set; }
        public int GoalsConceded { get; set; }
        public int Points => (Wins * 3) + (Draws * 1);
        public int GoalDifference => GoalsScored - GoalsConceded;

        public void AddPlayer(Player player)
        {
            Players.Add(player);
        }
    }
}