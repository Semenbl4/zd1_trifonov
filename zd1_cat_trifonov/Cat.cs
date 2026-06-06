using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1_cat_trifonov
{
    class Cat
    {
        private string name;
        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                bool OnlyLetters = true;

                foreach (var ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                    }
                }

                if (OnlyLetters)
                {
                    name = value;
                }
                else if(value.Length == 0) 
                {
                    Console.WriteLine($"Пустая строка");
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя!!!");
                }
            }
        }
        private double ves;
        public double Ves
        {
            get
            {
                return ves;
            }

            set
            {
               if(value>0 || value < 30)
               {
                    ves=value;
               }
               else
               {
                    Console.WriteLine($"{name}: Вес длолжен быть от 0 до 30 кг!");
               }
            }
        }

        public Cat(string Catname)
        {
            Name=Catname;
        }

        public void VesInfo()
        {
            Console.WriteLine($"{name}: Вес - {ves} кг");
        }
        public void Meow()
        {

            Console.WriteLine($"{name}: МЯЯЯУУУ");
        }
    }
}
