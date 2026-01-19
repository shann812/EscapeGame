using System.Drawing.Drawing2D;

namespace EscapeRun
{
    internal class MapRenderer
    {
        private Bitmap _buffer;
        private int _cellSize;
        private readonly PositionOnMap bonusPaintPosition;
        public GameForm _targetControl { get; private set; }

        public MapRenderer(int mapSize, int cellSize, GameForm targetControl)
        {
            _cellSize = cellSize;
            _buffer = new Bitmap(mapSize * cellSize, mapSize * cellSize + 50);
            _targetControl = targetControl;
            bonusPaintPosition = new PositionOnMap(0, Game.MapHeight);
        }

        public void RenderMap()
        {
            for (int x = 0; x < Game.MapWidth; x++)
            {
                for (int y = 0; y < Game.MapHeight; y++)
                {
                    if (Game.Map[x, y] == null)
                        continue;
                    var texturePath = Game.Map[x, y].GetImageFileName();
                    RenderCell(x, y, texturePath);
                }
            }
            RenderBonuses(0);
        }

        public void RenderCell(int x, int y, string texturePath)
        {
            using (var graphics = Graphics.FromImage(_buffer))
            using (var texture = Image.FromFile(texturePath))
                graphics.DrawImage(texture, x * _cellSize, y * _cellSize, _cellSize, _cellSize);
        }

        public void DrawAllMap(Graphics graphics)
            => graphics.DrawImage(_buffer, 0, 0);

        public void ClearCell(int x, int y)
        {
            using (Graphics graphics = Graphics.FromImage(_buffer))
            {
                graphics.SmoothingMode = SmoothingMode.None;
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.None;

                TextureBrush brush = new TextureBrush(Image.FromFile("Images/Background.png"));
                graphics.FillRectangle(brush, x * _cellSize, y * _cellSize, _cellSize, _cellSize);
            }
        }


        public void DrawCell(int x, int y)
        {
            _targetControl.Invalidate(new Rectangle(x * _cellSize, y * _cellSize, _cellSize, _cellSize));
        }

        public void RenderBonuses(int collectedBonuses)
        {
            using (var graphics = Graphics.FromImage(_buffer))
            using (var bonusImage = Image.FromFile("Images/Revo.png"))
            {
                graphics.DrawImage(bonusImage, bonusPaintPosition.X * _cellSize, bonusPaintPosition.Y * _cellSize, _cellSize, _cellSize);
                graphics.DrawString($"x {collectedBonuses}", new Font("Arial", 16), Brushes.White, (bonusPaintPosition.X + 1) * _cellSize, bonusPaintPosition.Y * _cellSize);
            }
        }

        public void RenderAndDrawColectedItems(Creature colectedItem)
        { 
            //сюда можно добавить логику если больше 1 собрано то двигать, но пока 1 только
            int collectedX = Game.MapWidth-1;
            int collectedY = Game.MapHeight;
            var texturePath = colectedItem.GetImageFileName();

            using (var graphics = Graphics.FromImage(_buffer))
            using (var bonusImage = Image.FromFile(texturePath))
            {
                graphics.DrawImage(bonusImage, collectedX * _cellSize, collectedY * _cellSize, _cellSize, _cellSize);
            }
            DrawCell(Game.MapWidth - 1, Game.MapHeight);
        }

        public void UpdateUserPointsCount(int collectedBonuses)
        {
            ClearCell(bonusPaintPosition.X + 1, bonusPaintPosition.Y);

            using (var graphics = Graphics.FromImage(_buffer))
                graphics.DrawString($"x {collectedBonuses}", new Font("Arial", 16), Brushes.White, (bonusPaintPosition.X + 1) * _cellSize, bonusPaintPosition.Y * _cellSize);
            DrawCell(bonusPaintPosition.X + 1, bonusPaintPosition.Y);
        }
    }
}
