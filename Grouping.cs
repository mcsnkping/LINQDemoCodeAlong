using System;
using System.Collections.Generic;
using System.Text;

namespace LINQDemo
{
    internal class Grouping
    {
        public static void GroupEvenOdd()
        {
            List<int> numbers = new List<int> { 3, 14, 12, 1100, 99, 23, 44, 95, 32, 61 };

            //var evenOddGroups = numbers.GroupBy(number => number % 2 == 0 ? "jämnt tal" : "ojämnt tal");
            var evenOddGroups = numbers.GroupBy(number => number % 3);

            foreach(var group in evenOddGroups)
            {
                Console.WriteLine($"Grupp: {group.Key}, ");
                foreach(var myNumber in group)
                {
                    Console.WriteLine("\t" + myNumber);
                }
            }
        }

        public static void GroupPeople()
        {
            var persons = Person.GetPersons();
            var personsGroup = persons.GroupBy(p => p.City);
            foreach(var group in personsGroup)
            {
                Console.WriteLine($"Stand: {group.Key}");
                foreach(var person in group)
                {
                    Console.WriteLine($"\t {person.Name.PadRight(8)} \t {person.City}");
                }
            }

        }
    }
}
