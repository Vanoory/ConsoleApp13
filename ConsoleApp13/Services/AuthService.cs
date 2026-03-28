using QuizApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuizApp.Services
{
    public class AuthService
    {
        private List<User> _users = new List<User>();
        private FileService _file = new FileService();
        private string path = "users.txt";

        public AuthService()
        {
            Load();
        }

        public User Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            return _users.FirstOrDefault(u => u.Login == login && u.Password == pass);
        }

        public void Register()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            if (_users.Any(u => u.Login == login))
            {
                Console.WriteLine("Login exists!");
                return;
            }

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            Console.Write("Birth date (yyyy-mm-dd): ");
            DateTime bd = DateTime.Parse(Console.ReadLine());

            _users.Add(new User
            {
                Login = login,
                Password = pass,
                BirthDate = bd
            });

            Save();
        }

        public void ChangeSettings(User user)
        {
            Console.Write("New password: ");
            user.Password = Console.ReadLine();

            Console.Write("New birth date: ");
            user.BirthDate = DateTime.Parse(Console.ReadLine());

            Save();
        }

        private void Save()
        {
            var data = _users.Select(u =>
                $"{u.Login}|{u.Password}|{u.BirthDate}");

            _file.Save(path, data.ToList());
        }

        private void Load()
        {
            var data = _file.Load(path);

            foreach (var line in data)
            {
                var p = line.Split('|');

                _users.Add(new User
                {
                    Login = p[0],
                    Password = p[1],
                    BirthDate = DateTime.Parse(p[2])
                });
            }
        }
    }
}
