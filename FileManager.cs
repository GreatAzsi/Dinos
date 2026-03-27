using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinos
{
    internal class FileManager
    {
        public static List<Dino> Readfile(string fileName)
        {
            List<Dino> dinos = new List<Dino>();
            try
            {
                foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    dinos.Add(new Dino(line.Split(';')));
                }
            }
            catch (Exception error)
            {

                Console.WriteLine(error.Message);
            }
            return dinos;
        }
    }
}