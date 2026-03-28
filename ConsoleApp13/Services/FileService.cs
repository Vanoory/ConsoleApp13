using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace QuizApp.Services
{
    public class FileService
    {
        public void Save(string path, List<string> data)
        {
            File.WriteAllLines(path, data);
        }

        public List<string> Load(string path)
        {
            if (!File.Exists(path))
                return new List<string>();

            return File.ReadAllLines(path).ToList();
        }
    }
}
