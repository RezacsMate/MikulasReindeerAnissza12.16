using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WpfApp1
{
    internal class Model
    {
        private string _fileName = "reindeer.txt";
        public List<string> LoadReindeers() 
        {
            return File.ReadAllLines(_fileName).ToList();
        }

        public void SaveReindeers(List<string> list)
        {
            File.WriteAllLines(_fileName, list);
        }
    }
}
