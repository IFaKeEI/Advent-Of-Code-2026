using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    internal class Day2
    {
        static void Main(string[] args)
        {
            string path = @"C:\AoC2026\Day2\input.txt";
            string instructions = File.ReadAllText(path);
            int distance = 0;

            //// Part 1

            char lastInstruction = 'r';

            foreach (char instruction in instructions)
            {
                distance += GetDistance(lastInstruction, instruction);
                lastInstruction = instruction;
            }

            Console.WriteLine($"Total distance: {distance}");

            //// Part 2

            Dictionary<char, int> groupedInstructions = new Dictionary<char, int>();

            foreach (char instruction in instructions)
            {
                if (groupedInstructions.ContainsKey(instruction))
                {
                    groupedInstructions[instruction] = groupedInstructions[instruction] + 1;
                }
                else
                {
                    groupedInstructions.Add(instruction, 1);
                }
            }

            distance = GetMaxDistance(groupedInstructions);
            Console.WriteLine($"Maximum achievable distance: {distance}");
        }


        static int GetDistance(char lastInstruction, char instruction)
        {
            char[] instructionSet = { 'r', 'o', 'y', 'g', 'b', 'v' };
            int index1 = Array.IndexOf(instructionSet, lastInstruction);
            int index2 = Array.IndexOf(instructionSet, instruction);
            int distance;

            if (index1 < index2)
            {
                distance = index2 - index1;
            }
            else
            {
                distance = instructionSet.Length - index1 + index2;
            }
            return distance;
        }

        static int GetMaxDistance(Dictionary<char, int> groupedInstructions)
        {
            char[] instructionSet = { 'r', 'o', 'y', 'g', 'b', 'v' };
            groupedInstructions = groupedInstructions.OrderBy(x => Array.IndexOf(instructionSet, x.Key)).ToDictionary(x => x.Key, x => x.Value);    
            List<char> givenInstructionSet = groupedInstructions.Keys.ToList();
            int totalDistance = 0;
            char lastChar = 'r';

            for (int i = 0; i < givenInstructionSet.Count(); i++)
            {
                char maxChar = 'r';
                int checkDistance;
                int maxDistance = 0;

                foreach (var instruction in groupedInstructions)
                {
                    checkDistance = GetDistance(lastChar, instruction.Key);
                    if (checkDistance > maxDistance)
                    {
                        maxDistance = checkDistance;
                        maxChar = instruction.Key;
                    }
                }
                totalDistance += maxDistance + (instructionSet.Count() * (groupedInstructions[maxChar]-1));
                lastChar = maxChar;
                groupedInstructions.Remove(maxChar);
            }
            return totalDistance;
        }
    }
}
