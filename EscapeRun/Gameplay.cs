namespace EscapeRun
{
    internal class Gameplay
    {
        public static Keys PressedKey { get; private set; }
        public static bool IsPlayerHidding { get; set; } = false;
        public static PositionOnMap PlayerPosition;
        private static MapRenderer _mapRenderer;
        private static Player _player;

        readonly int _gameWorldStepInterval;
        private static Random _random = new Random();

        public Gameplay(MapRenderer mapRenderer, int gameWorldStepInterval = 500)
        {
            _mapRenderer = mapRenderer;
            _gameWorldStepInterval = gameWorldStepInterval;
        }

        public async Task Start()
        {
            FindPlayerOnMapAndWritePosition();
            await GameWorldStepLoop();
        }

        private async Task GameWorldStepLoop()
        {
            while (Game.IsGameRunning)
            {
                GameWorldStep();
                await Task.Delay(_gameWorldStepInterval);
            }
        }

        private void GameWorldStep()
        {
            if (GameForm.Instance != null)
            {
                GameForm.Instance.Invoke(() =>
                {
                    var enemies = Game.Map
                        .Cast<Creature>().ToArray()
                        .Where(cell => cell is Enemy)
                        .Cast<Enemy>()
                        .ToList();

                    enemies.ForEach(enemy => enemy.Act());
                });
            }
        }

        public static void PlayerMove(KeyEventArgs e)
        {
            PressedKey = e.KeyCode;
            _player.Act();
        }

        private static void FindPlayerOnMapAndWritePosition()
        {
            for (var i = 0; i < Game.MapWidth; i++)
                for (int j = 0; j < Game.MapHeight; j++)
                    if (Game.Map[i, j] is Player)
                    {
                        PlayerPosition = new PositionOnMap(i, j);
                        _player = (Player)Game.Map[i, j];
                        return;
                    }
            throw new Exception("There isn't player on the map");
        }

        public static void ChangeMapAfterSomeoneMove(PositionOnMap previousPosition, PositionOnMap newPosition, Creature stepCreature)
        {
            Game.Map[newPosition.X, newPosition.Y] = stepCreature;
            _mapRenderer.ClearCell(newPosition.X, newPosition.Y);
            _mapRenderer.RenderCell(newPosition.X, newPosition.Y, stepCreature.GetImageFileName());
            _mapRenderer.DrawCell(newPosition.X, newPosition.Y);


            if (Game.Map[previousPosition.X, previousPosition.Y] is Bush)
            {
                DrawUsualBush(previousPosition.X, previousPosition.Y);
                return;
            }

            _mapRenderer.ClearCell(previousPosition.X, previousPosition.Y);
            Game.Map[previousPosition.X, previousPosition.Y] = null;
            _mapRenderer.DrawCell(previousPosition.X, previousPosition.Y);
        }

        public static void DrawUsualBush(int dx, int dy)
        {
            _mapRenderer.RenderCell(dx, dy, "Images/Bush.png");
            _mapRenderer.DrawCell(dx, dy);
        }

        public static void DrawPlayerInBush(int dx, int dy)
        {
            _mapRenderer.RenderCell(dx, dy, "Images/BushWithPlayer.png");
            _mapRenderer.DrawCell(dx, dy);
        }

        public static void SpawnNewRevo()
        {
            Task.Run(async () =>
            {
                await WaitRandomTimeBeforeSpawn();

                var emptySpaces = GetEmptySpacesOnMap();
                if (emptySpaces.Count < 1)
                    return;

                var randomIndex = _random.Next(0, emptySpaces.Count);
                var randomEmptySpace = emptySpaces[randomIndex];

                _mapRenderer._targetControl.Invoke(() =>
                    SpawnNewRevoOnMap(randomEmptySpace.X, randomEmptySpace.Y)
                );
            });
        }

        private static async Task WaitRandomTimeBeforeSpawn()
        {
            var randomTime = _random.Next(2000, 6000);
            await Task.Delay(randomTime);
        }

        private static List<PositionOnMap> GetEmptySpacesOnMap()
        {
            var emptySpacesList = new List<PositionOnMap>();
            for (int i = 0; i < Game.MapWidth; i++)
                for (int j = 0; j < Game.MapHeight; j++)
                    if (Game.Map[i, j] == null)
                        emptySpacesList.Add(new PositionOnMap(i, j));
            return emptySpacesList;
        }

        private static void SpawnNewRevoOnMap(int dx, int dy)
        {
            var revo = new Revo();
            Game.Map[dx, dy] = new Revo();
            _mapRenderer.RenderCell(dx, dy, revo.GetImageFileName());
            _mapRenderer.DrawCell(dx, dy);
        }

        public static void HideCreature(int dx, int dy)
        {
            _mapRenderer.ClearCell(dx, dy);
            _mapRenderer.DrawCell(dx, dy);
        }

        public static void DrawCollectedItem(Creature creature)
            => _mapRenderer.RenderAndDrawColectedItems(creature);

        public static void UpdateUserPointsCount()
            => _mapRenderer.UpdateUserPointsCount(Game.UserPoints);

        public static void OpenBadEndScreen()
        {
            GameForm.Instance.Invoke(() =>
            {
                GameForm.Instance.Hide();

                var badEndForm = new BadEndForm();
                badEndForm.Show();

                badEndForm.FormClosed += (s, args) => GameForm.Instance.Close();
            });
        }
    }
}
