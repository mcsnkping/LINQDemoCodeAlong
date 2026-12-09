using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
