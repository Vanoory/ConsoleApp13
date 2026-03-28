namespace QuizApp.Models
{
    public class Result
    {
        public string UserLogin { get; set; } = "";
        public string QuizName { get; set; } = "";
        public int Score { get; set; }

        public override string ToString()
        {
            return $"{UserLogin} - {QuizName} - {Score}";
        }
    }
}
