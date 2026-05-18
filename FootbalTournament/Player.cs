namespace FootbalTournament
{
    public class Player : TeamMember
    {
        public string Position { get; set; }
        public int MatchesPlayed { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Поз: {Position} | Ігри: {MatchesPlayed} | Голи: {Goals} | Пас: {Assists}";
        }
    }
}