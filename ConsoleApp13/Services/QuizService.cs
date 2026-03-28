using QuizApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizApp.Services
{
    public class QuizService
    {
        private List<Quiz> _quizzes = new List<Quiz>();
        private List<Result> _results = new List<Result>();

        public QuizService()
        {
            Seed();
        }

        private void Seed()
        {
            _quizzes.Add(new Quiz
            {
                Name = "History",
                Questions = new List<Question>
                {
                    new Question
                    {
                        Text = "When WW2 started?",
                        Answers = new List<string> { "1939", "1941", "1914" },
                        CorrectIndexes = new List<int> { 0 }
                    }
                }
            });

            _quizzes.Add(new Quiz
            {
                Name = "Mixed",
                Questions = _quizzes.SelectMany(q => q.Questions).ToList()
            });
        }

        public void StartQuiz(User user)
        {
            Console.WriteLine("Choose quiz:");
            foreach (var q in _quizzes)
                Console.WriteLine(q.Name);

            string name = Console.ReadLine();

            var quiz = _quizzes.FirstOrDefault(q => q.Name == name);
            if (quiz == null) return;

            int score = 0;

            foreach (var question in quiz.Questions.Take(20))
            {
                Console.WriteLine(question.Text);

                for (int i = 0; i < question.Answers.Count; i++)
                    Console.WriteLine($"{i}: {question.Answers[i]}");

                var input = Console.ReadLine()
                    .Split(' ')
                    .Select(int.Parse)
                    .ToList();

                if (question.CheckAnswer(input))
                    score++;
            }

            Console.WriteLine($"Score: {score}");

            _results.Add(new Result
            {
                UserLogin = user.Login,
                QuizName = quiz.Name,
                Score = score
            });
        }

        public void ShowMyResults(User user)
        {
            var res = _results.Where(r => r.UserLogin == user.Login);

            foreach (var r in res)
                Console.WriteLine(r);
        }

        public void ShowTop(string quizName)
        {
            var top = _results.Where(r => r.QuizName == quizName)
                              .OrderByDescending(r => r.Score)
                              .Take(20);

            foreach (var r in top)
                Console.WriteLine(r);
        }
    }
}
