using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Channels;

namespace LINQDemo
{
    internal class Demo
    {
        public static void SwearFilter()
        {
            string[] strings = "Det var en gång en förbaskad jäkla gubbe".Split(" ");
            var selectedStrings = from myString in strings
                                  where myString != "förbaskad" && myString != "jäkla"
                                  select myString;

            foreach (var s in selectedStrings)
            {
                Console.Write(s + " ");
            }
        }

        public static void SomePeople()
        {
            List<Person> persons = Person.GetPersons();
            var resultsPersonQuery = from person in persons
                                     where
                                     person.Age > 20 && person.City == "Stockholm" || person.City == "Malmö"
                                     select person;

            foreach (var person in resultsPersonQuery)
            {
                Console.WriteLine($"{person.Name.PadRight(8)} \t {person.Age} \t {person.City}");
            }

            Console.WriteLine("----LAMBDA BELOW------");

            var resultPersonLambda = persons
                                                .Where(person => person.Age > 20 && (person.City == "Stockholm" || person.City == "Malmö"))
                                                .OrderBy(persons => persons.Name);



            foreach (var person in resultPersonLambda)
            {
                Console.WriteLine($"{person.Name.PadRight(8)} \t {person.Age} \t {person.City}");
            }

        }

        public static void EvenNumbers()
        {
            int[] numbers = new int[] { 3, 16, 22, 4, 3, 66, 55, 34, 32, 14, 57 };

            var evenNumbersQuery = from myNum in numbers
                                   where myNum % 2 == 0
                                   orderby myNum descending
                                   select myNum;

            foreach(int number in evenNumbersQuery)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("---------LAMBDA BELOW---------");

            var evenNumbersLambda = numbers
                .Where(MyNum => MyNum % 2 == 0)
                .OrderByDescending(MyNum => MyNum);
            



            foreach (int number in evenNumbersLambda)
            {
                Console.WriteLine(number);
            }

        }

    }
}
