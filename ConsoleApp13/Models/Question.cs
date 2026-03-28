using System.Collections.Generic;
using System.Linq;

namespace QuizApp.Models
{
    public class Question
    {
        public string Text { get; set; } = "";
        public List<string> Answers { get; set; } = new List<string>();
        public List<int> CorrectIndexes { get; set; } = new List<int>();

        public bool CheckAnswer(List<int> userAnswers)
        {
            return CorrectIndexes.Count == userAnswers.Count &&
                   !CorrectIndexes.Except(userAnswers).Any();
        }
    }
}
