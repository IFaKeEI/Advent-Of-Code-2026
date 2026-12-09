using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;


namespace Day3
{
    internal class Day3
    {
        static void Main(string[] args)
        {
            string path = "/home/dschreiter/Projects/Advent-Of-Code-2026/Day3/input.txt";
            Dictionary<Array, char> map = new Dictionary<Array, char>();

            FillMap(map, path);
            int squareCount = Part1(map);
            int squareCountPart2 = Part2(map);

            Console.WriteLine($"Number of squares found: {squareCount / 2}"); // vydelit 2 protoze kazdy ctverec pocitam z praveho a leveho rohu -> jsem linej to upravit
            Console.WriteLine($"Number of squares found in Part 2: {squareCountPart2}");
        }

        static void FillMap(Dictionary<Array, char> map, string path)
        {
            StreamReader sr = new StreamReader(path);
            string line = sr.ReadLine();
            int row = 0;

            while (line != null)
            {
                row++;
                int column = 0;

                foreach (char c in line)
                {
                    column++;
                    if (c == '#')
                    {
                        map.Add(new int[] { row, column }, c);
                    }
                }
                line = sr.ReadLine();
            }
            sr.Close();
        }

        static int Part1(Dictionary<Array, char> map)
        {
            // pro dany zaznam potrebuju checknout jestli na radku x existuje dalsi '#' a pokud ano, tak najit na stejnych y souradnicich dalsi '#' na jakekoliv x souradnici
            int squareCount = 0;
            foreach (var entry in map)
            {
                int[] coordinates = (int[])entry.Key;
                int topLeftCornerX = coordinates[0];
                int topLeftCornerY = coordinates[1];

                // najdi další '#' na stejném řádku (kde x je stejne jako u leveho rohu a y je odlisne)
                bool foundTopRightCorner = map.Keys.Cast<int[]>()
                    .Any(key => key[0] == topLeftCornerX && key[1] != topLeftCornerY);

                if (foundTopRightCorner)
                {
                    // pokud existuje další '#' na stejném řádku, načteme všechna '#' na stejném řádku a hledáme pro ně další rohy možných čtverců
                    int topRightCornerX = topLeftCornerX;
                    var possibleTopRightCorners = map.Keys.Cast<int[]>()
                        .Where(key => key[0] == topLeftCornerX && key[1] != topLeftCornerY)
                        .Select(key => key[1])
                        .ToList();

                    foreach (var topRightCornerY in possibleTopRightCorners)
                    {
                        // pro každý možný pravý horní roh, hledáme odpovídající levý dolní roh, pokud najdeme aspoň jeden, pokračujeme hledáním pravého dolního rohu
                        bool foundBottomLeftCorner = map.Keys.Cast<int[]>()
                            .Any(key => key[0] != topLeftCornerX && key[1] == topLeftCornerY);

                        var possibleBottomLeftCorners = map.Keys.Cast<int[]>()
                            .Where(key => key[0] != topLeftCornerX && key[1] == topLeftCornerY)
                            .Select(key => key[0])
                            .ToList();

                        foreach (var bottomLeftCornerX in possibleBottomLeftCorners)
                        {
                            // pro každý možný levý dolní roh, hledáme pravý dolní roh, pokud najdeme, ověříme že jde o čtverec
                            int bottomLeftCornerY = topLeftCornerY;
                            bool foundBottomRightCorner = map.Keys.Cast<int[]>()
                                .Any(key => key[0] == bottomLeftCornerX && key[1] == topRightCornerY);

                            if (foundBottomRightCorner)
                            {
                                int bottomRightCornerX = bottomLeftCornerX;
                                int bottomRightCornerY = map.Keys.Cast<int[]>()
                                    .Where(key => key[0] == bottomLeftCornerX && key[1] == topRightCornerY)
                                    .Select(key => key[1])
                                    .FirstOrDefault();
                                if (topRightCornerY - topLeftCornerY == bottomLeftCornerX - topLeftCornerX)
                                {
                                    squareCount++;
                                }
                            }
                        }
                    }
                }
            }
            return squareCount;
        }

        static int Part2(Dictionary<Array, char> map)
        {
            int squareCount = 0;
            Dictionary<(Vector2, Vector2, Vector2, Vector2), bool> countedSquares = new Dictionary<(Vector2, Vector2, Vector2, Vector2), bool>();
            foreach (var entry in map)
            {
                int[] coordinates = (int[])entry.Key;
                Vector2 topLeftCornerV = new Vector2(coordinates[0], coordinates[1]);

                bool foundTopRightCorner = map.Keys.Cast<int[]>()
                    .Any(key => key[0] != coordinates[0] && key[1] != coordinates[1]);

                if (foundTopRightCorner)
                {
                    var possibleTopRightCorners = map.Keys.Cast<int[]>()
                        .Where(key => key[0] != coordinates[0] || key[1] != coordinates[1])
                        .Select(key => new Vector2(key[0], key[1]))
                        .ToList();

                    foreach (var topRightCornerV in possibleTopRightCorners)
                    {
                        bool foundBottomLeftCorner = map.Keys.Cast<int[]>()
                            .Any(key => (Math.Abs((new Vector2(key[0], key[1]) - topLeftCornerV).X) + Math.Abs((new Vector2(key[0], key[1]) - topLeftCornerV).Y))
                                == (Math.Abs((topRightCornerV - topLeftCornerV).X) + Math.Abs((topRightCornerV - topLeftCornerV).Y))
                                && ((key[0] != coordinates[0] || key[1] != coordinates[1]) && (key[0] != topRightCornerV.X || key[1] != topRightCornerV.Y)));

                        if (foundBottomLeftCorner)
                        {
                            var possibleBottomLeftCorners = map.Keys.Cast<int[]>()
                                .Where(key => (Math.Abs((new Vector2(key[0], key[1]) - topLeftCornerV).X) + Math.Abs((new Vector2(key[0], key[1]) - topLeftCornerV).Y))
                                == (Math.Abs((topRightCornerV - topLeftCornerV).X) + Math.Abs((topRightCornerV - topLeftCornerV).Y))
                                && ((key[0] != coordinates[0] || key[1] != coordinates[1]) && (key[0] != topRightCornerV.X || key[1] != topRightCornerV.Y)))
                                .Select(key => new Vector2(key[0], key[1]))
                                .ToList();

                            foreach (var bottomLeftCornerV in possibleBottomLeftCorners)
                            {
                                bool foundBottomRightCorner = map.Keys.Cast<int[]>()
                                    .Any(key => key[0] == topRightCornerV.X + (bottomLeftCornerV.X - topLeftCornerV.X) && key[1] == topRightCornerV.Y + (bottomLeftCornerV.Y - topLeftCornerV.Y));

                                if (foundBottomRightCorner)
                                {
                                    var bottomRightCornerV = new Vector2(topRightCornerV.X + (bottomLeftCornerV.X - topLeftCornerV.X), topRightCornerV.Y + (bottomLeftCornerV.Y - topLeftCornerV.Y));

                                    if ((topLeftCornerV - bottomRightCornerV).Length() == (topRightCornerV - bottomLeftCornerV).Length())
                                    {
                                        var squareCorners = new List<Vector2> { topLeftCornerV, topRightCornerV, bottomLeftCornerV, bottomRightCornerV }.OrderBy(v => v.X).ThenBy(v => v.Y).ToList();
                                        var key = (squareCorners[0], squareCorners[1], squareCorners[2], squareCorners[3]);
                                        if (!countedSquares.ContainsKey(key))
                                        {
                                            squareCount++;
                                            countedSquares.Add(key, true);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(string.Join("\n", countedSquares.Keys.Select(k => $"[{string.Join(", ", k)}]")));
            return squareCount;
        }
    }
}