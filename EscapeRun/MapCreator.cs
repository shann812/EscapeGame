namespace EscapeRun
{
    internal static class MapCreator
    {
        public static Creature[,] CreateMapFromFile()
        {
            var lines = ReadMapFile("map1.txt");
            var rows = lines.Length;
            var cols = lines[0].Length;
            var map = new Creature[rows, cols];

            for (var i = 0; i < rows; i++)
                for (var j = 0; j < cols; j++)
                    map[i, j] = GetCreatureByChar(lines[i][j], i, j); // если строки != столбцы исключение из-за map[j, i]
            return map;
        }

        private static string[] ReadMapFile(string path) 
            => File.ReadAllLines(path);

        private static Creature? GetCreatureByChar(char ch, int dx, int dy)
        {
            Creature? creature = ch switch
            {
                'P' => new Player(),
                'T' => new Tree(),
                'W' => new Wire(),
                'E' => new Enemy(),
                'C' => new WireCutter(),
                'R' => new Revo(),
                'B' => new Bush(),
                ' ' => null,
                _ => throw new Exception($"Wrong char on map ({ch})")
            };

            if (creature is IPositionable positionable)
                positionable.SetPosition(dx, dy);

            return creature;
        }
    }
}
