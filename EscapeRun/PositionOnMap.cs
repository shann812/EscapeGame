namespace EscapeRun
{
    internal class PositionOnMap
    {
        private int _x, _y;
        public int X
        {
            get => _x;
            set
            {
                CheckIsPosititionIsPositive(value);
                _x = value;
            }
        }

        public int Y {
            get => _y; 
            set 
            {
                CheckIsPosititionIsPositive(value);
                _y = value;
            } 
        }

        public PositionOnMap(int x, int y)
        {
            CheckIsPosititionIsPositive(x, y);
            X = x;
            Y = y;
        }

        private void CheckIsPosititionIsPositive(int value1, int value2 = 0)
        {
            if (value1 < 0 || value2 < 0)
                throw new Exception("Map position cannot be lower then 0");
        }
    }
}
