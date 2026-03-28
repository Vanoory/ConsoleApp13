using System;

namespace QuizApp.Models
{
    public class User
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public DateTime BirthDate { get; set; }

        public override string ToString()
        {
            return $"{Login} | {BirthDate.ToShortDateString()}";
        }
    }
}
