using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dinos
{
    internal class Dino
    {
        public string name { get; set; }
        public string color { get; set; }
        public double weight { get; set; }
        public int age { get; set; }
        public string type { get; set; }
        public bool adopted { get; set; }

        public Dino(string name, string color, double weight, int age, string type, bool adopted)
        {
            this.name = name;
            this.color = color;
            this.weight = weight;
            this.age = age;
            this.type = type;
            this.adopted = adopted;
        }
        public Dino(string[] data)
        {
            this.name = data[0];
            this.color = data[1];
            this.weight = double.Parse(data[2]);
            this.age = int.Parse(data[3]);
            this.type = data[4];
            this.adopted = bool.Parse(data[5]);
        }
        public override string ToString()
        {
            return $"Name: {name}, Color: {color}, Weight:{weight}, Age: {age}, Type:{type}, Adopted:{adopted}";
        }
        public bool adopting()
        {
            if(adopted == true)
            {
                return true ;
            }
            return true ;
        }
        public double eating(double foodweight)
        {
           weight += foodweight;
            return weight;
        }
        public void AgeUp(int addto) {
            age += addto;
            
        }
        public void Rename(string newName) {
            if (adopted == true) {
             name = newName;
            }
        
        }
    }
}
