using QuizApp.Models;
using QuizApp.Services;
using System;

namespace QuizApp
{
    class Program
    {
        static void Main()
        {
            AuthService auth = new AuthService();
            QuizService quiz = new QuizService();

            User currentUser = null;

            while (true)
            {
                Console.WriteLine("\n1.Login 2.Register");
                string c = Console.ReadLine();

                if (c == "1")
                {
                    currentUser = auth.Login();
                    if (currentUser != null) break;
                }
                else if (c == "2")
                {
                    auth.Register();
                }
            }

            while (true)
            {
                Console.WriteLine("\n1.Start Quiz");
                Console.WriteLine("2.My Results");
                Console.WriteLine("3.Top 20");
                Console.WriteLine("4.Settings");
                Console.WriteLine("0.Exit");

                string c = Console.ReadLine();

                switch (c)
                {
                    case "1":
                        quiz.StartQuiz(currentUser);
                        break;
                    case "2":
                        quiz.ShowMyResults(currentUser);
                        break;
                    case "3":
                        Console.Write("Quiz name: ");
                        quiz.ShowTop(Console.ReadLine());
                        break;
                    case "4":
                        auth.ChangeSettings(currentUser);
                        break;
                    case "0":
                        return;
                }
            }
        }
    }
}
