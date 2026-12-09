using System;
using System.Collections.Generic;
using System.Text;

namespace LINQDemo
{
    internal class Person
    {
        public string Name { get; set; }
        public string City { get; set; }
        public int Age { get; set; }    

        public Person(string name, int age, string city)
        {
            Name = name;
            Age = age;
            City = city;
        }

        public static List<Person> GetPersons()
        {
            List<Person> persons = new();
            
            persons.Add(new Person("Johansson", 36, "Stockholm"));
            persons.Add(new Person("Andersson", 42, "Göteborg"));
            persons.Add(new Person("Pettersson", 17, "Malmö"));
            persons.Add(new Person("Carlsson", 56, "Stockholm"));
            persons.Add(new Person("Björk", 19, "Göteborg"));
            persons.Add(new Person("Bergman", 72, "Malmö"));
            persons.Add(new Person("Nilsson", 36, "Sundsvall"));
            persons.Add(new Person("Ali", 18, "Stockholm"));
            
            return persons;
        }

    }
}
