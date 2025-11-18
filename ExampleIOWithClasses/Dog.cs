using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExampleIOWithClasses
{
    internal class Dog
    {
        public int Order { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }


        public Dog(int order, string name, int age)
        {
            Order = order;
            Name = name;
            Age = age;

        }

        public string DogInfo()
        {
            return $"My {Order} is {Name} and their age is {Age}! ";
        }

        public string ToCSV()
        {
            return $"\n{Order},{Name},{Age}";
        }
    }
}
