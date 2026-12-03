using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Day1
{
    internal class Day1
    {
        static void Main(string[] args)
        {
            string path = @"C:\AoC2026\Day1\input.txt";
            Dictionary<int,int> numbers = new Dictionary<int, int>();

            foreach (string line in File.ReadAllLines(path))
            {
                int number = Convert.ToInt32(line);
                if (numbers.ContainsKey(number)) 
                {
                    numbers[number] = numbers[number]+1;
                }
                else
                {
                    numbers.Add(number, 1);
                }
            }

            var highestFilteredNums = numbers.OrderByDescending(entry => entry.Value).Take(3).ToDictionary(pair => pair.Key, pair => pair.Value);
            var lowestFilteredNums = numbers.OrderBy(entry => entry.Value).Take(3).ToDictionary(pair => pair.Key, pair => pair.Value);
            int highestResult = 1;
            int lowestResult = 1;

            foreach (int number in highestFilteredNums.Keys)
            {
                highestResult *= number;
            }

            foreach (int number in lowestFilteredNums.Keys)
            {
                lowestResult *= number;
            }

            Console.WriteLine("Highest Result: " + highestResult);
            Console.WriteLine("Lowest Result: " + lowestResult);
        }
    }
}
