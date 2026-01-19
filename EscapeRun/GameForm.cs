using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace EscapeRun
{
    public partial class GameForm : Form
    {
        private MapRenderer _mapRenderer;
        private Bitmap _backgroundTexture;
        private int cellSize = 50;

        public static GameForm Instance { get; set; }
        

        public GameForm()
        {
            Instance = this;
            InitializeComponent();
            Game.CreateMap();
            Game.SetMapWidthAndHeight();
            SetSizeToTheForm();
            AddBackgroundTexture();
            RenderMap();

            this.DoubleBuffered = true;
            this.KeyDown += OnKeyDown;
            this.Load += async (sender, e) => await StartGameAsync();
        }

        public Graphics GetGraphics()
           => this.CreateGraphics();

        private void SetSizeToTheForm()
            => this.ClientSize = new Size(Game.MapWidth * cellSize, Game.MapHeight * cellSize + 50);

        private void AddBackgroundTexture()
        {
            this.BackgroundImage = Image.FromFile("Images/Background.png");
            this.BackgroundImageLayout = ImageLayout.Tile;
        }

        private void RenderMap()
        {
            _mapRenderer = new MapRenderer(Game.MapWidth, cellSize, this);
            _mapRenderer.RenderMap();
            this.Paint += OnPaint;
        }

        private async Task StartGameAsync() //here i can add difficulty choose <500 >500
            => await Game.StartGame(_mapRenderer, 500);

        private void OnKeyDown(object sender, KeyEventArgs e) 
            => Gameplay.PlayerMove(e);

        private void OnPaint(object sender, PaintEventArgs e)
           => _mapRenderer.DrawAllMap(e.Graphics);
    }
}
