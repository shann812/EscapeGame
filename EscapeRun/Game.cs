namespace EscapeRun
{
    internal class Game
    {
        public static Creature[,] Map;

        public static int MapWidth { get; private set; }
        public static int MapHeight { get; private set;  }
        public static int UserPoints { get; set; } = 0;
        public static bool IsGameRunning { get; private set; } = false;


        public static void CreateMap() => 
            Map = MapCreator.CreateMapFromFile();

        public static void SetMapWidthAndHeight()
        {
            MapWidth = Map.GetLength(0);
            MapHeight = Map.GetLength(1);
        }

        public static async Task StartGame(MapRenderer mapRenderer, int gameWorldStepInterval)
        {
            if (IsGameRunning)
                return;
            IsGameRunning = true;
            var gameplay = new Gameplay(mapRenderer, gameWorldStepInterval);
            await gameplay.Start();
        }

        public static void CharacterIsDead()
        {
            IsGameRunning = false;
            Gameplay.OpenBadEndScreen();
        }
        //не падобается что он тут и что не понятно
        //here i need to add end screen or something
    }
}