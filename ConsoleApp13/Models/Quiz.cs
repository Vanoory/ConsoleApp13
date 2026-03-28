using System.Collections.Generic;

namespace QuizApp.Models
{
    public class Quiz
    {
        public string Name { get; set; } = "";
        public List<Question> Questions { get; set; } = new List<Question>();
    }
}
