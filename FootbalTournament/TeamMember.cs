using System;

namespace FootbalTournament
{
    public abstract class TeamMember
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }

        public virtual string GetInfo()
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            return $"{FirstName} {LastName} (Вік: {age})";
        }
    }
}