namespace EscapeRun
{
    abstract class Creature : ICreature
    {
        public virtual void Act() { } 
        public abstract string GetImageFileName();     
    }

    public enum Direction
    {
        Right,
        Left,
        Up,
        Down
    }

    class Player : Creature, IPositionable
    {
        private bool _playerGetWireCutter = false;
        private PositionOnMap _playerPosition;

        public override void Act()
        {
            (var dx, var dy) = GetDestinationPosition();
            var destinationCell = Game.Map[dx, dy];
            if (!CanMoveTo(destinationCell))
                return;

            if (IsDestinationCellSpecial(destinationCell))
                ActWithSpecialCell(destinationCell);

            Gameplay.IsPlayerHidding = IsPlayerHiding(destinationCell);
            if (Gameplay.IsPlayerHidding)
            {
                HidePlayer(dx, dy);
                return;
            }

            MovePlayer(dx, dy);
        }

        public override string GetImageFileName()
            => _playerGetWireCutter ? "Images/PlayerWithCutter.png" : "Images/Player.png";

        public void SetPosition(int dx, int dy)
            => _playerPosition = new PositionOnMap(dx, dy);

        private bool CanMoveTo(Creature destinationCell)
            => (destinationCell == null || destinationCell is Revo || destinationCell is Enemy || destinationCell is Bush || destinationCell is WireCutter
                   || PlayerGetCutterAndCellIsWire(destinationCell));

        private bool PlayerGetCutterAndCellIsWire(Creature destinationCell)
            => destinationCell is Wire && _playerGetWireCutter;

        private bool IsDestinationCellSpecial(Creature destinationCell)
            => (destinationCell is Revo || destinationCell is Enemy || destinationCell is WireCutter);

        private bool IsPlayerHiding(Creature destinationCell)
            => destinationCell is Bush;

        private (int, int) GetDestinationPosition()
        {
            var dx = _playerPosition.X;
            var dy = _playerPosition.Y;
            switch (Gameplay.PressedKey)
            {
                case Keys.W:
                case Keys.Up:
                    dy--;
                    break;

                case Keys.S:
                case Keys.Down:
                    dy++;
                    break;

                case Keys.A:
                case Keys.Left:
                    dx--;
                    break;

                case Keys.D:
                case Keys.Right:
                    dx++;
                    break;
            }
            return (dx, dy);
        }

        private void ActWithSpecialCell(Creature destinationCell)
        {
            switch (destinationCell)
            {
                case Revo:
                    Game.UserPoints++;
                    Gameplay.SpawnNewRevo();
                    Gameplay.UpdateUserPointsCount();
                    return;

                case Enemy:
                    Game.CharacterIsDead();
                    return;

                case WireCutter:
                    _playerGetWireCutter = true;
                    Gameplay.DrawCollectedItem(new WireCutter());
                    return;
            }
        }

        private void HidePlayer(int dx, int dy)
        {
            if (Game.Map[_playerPosition.X, _playerPosition.Y] is Bush)
                Gameplay.DrawUsualBush(_playerPosition.X, _playerPosition.Y);
            else
            {
                Gameplay.HideCreature(_playerPosition.X, _playerPosition.Y);
                Game.Map[_playerPosition.X, _playerPosition.Y] = null;
            }
            _playerPosition.X = dx;
            _playerPosition.Y = dy;
            Gameplay.DrawPlayerInBush(dx, dy);
        }

        private void MovePlayer(int dx, int dy)
        {
            MakeStep(new PositionOnMap(dx, dy));
            SetNewPlayerPosition(dx, dy);
        }
            
        private void MakeStep(PositionOnMap newPosition)
            => Gameplay.ChangeMapAfterSomeoneMove(_playerPosition, newPosition, this);

        private void SetNewPlayerPosition(int dx, int dy)
        {
            SetPosition(dx, dy);
            Gameplay.PlayerPosition.X = dx;
            Gameplay.PlayerPosition.Y = dy;
        }
    }

    class Enemy : Creature, IPositionable
    {
        private PositionOnMap _position;
        private bool _isChasing = false;

        private int _remainingSteps = 0;
        private Direction _directionToMove;
        private (Direction direction, int dx, int dy)[] _movementVectors = new (Direction direction, int dx, int dy)[]
        {
            (Direction.Right, 1, 0), 
            (Direction.Left, -1, 0), 
            (Direction.Down, 0, 1), 
            (Direction.Up, 0, -1)
        };

        public override void Act()
        {
            if (_remainingSteps < 1)
                GetNewRoute();
            (var dx, var dy) = GetDestinationPosition();
            var destinationCell = Game.Map[dx, dy];
            if (!CanMoveTo(destinationCell))
            {
                GetNewRoute();
                return;
            }
            if (IsDestinationCellSpecial(destinationCell))
                ActWithSpecialCell(destinationCell);
            MakeStep(dx, dy);
            CheckIsEnemySawPlayer();
            SetPosition(dx, dy);
            _remainingSteps--;
        }

        public override string GetImageFileName()
            => _isChasing ? "Images/EnemyWithAlertSign.png" : "Images/Enemy.png";

        public void SetPosition(int dx, int dy)
            => _position = new PositionOnMap(dx, dy);

        private void GetNewRoute()
        {
            _directionToMove = GetRandomDirection();
            _remainingSteps = GetRandomStepCount();
        }

        private Random _random = new Random();
        private Direction GetRandomDirection()
        {
            var emptyDiretions = GetEmptyDirections();
            if (emptyDiretions.Count < 1)
                return _directionToMove;
            var randomIndex = _random.Next(0, emptyDiretions.Count);

            return emptyDiretions[randomIndex];
        }

        private List<Direction> GetEmptyDirections()
        {
            var emptyDirections = new List<Direction>();
            foreach (var (direction, dx, dy) in _movementVectors)
                if (CanMoveTo(Game.Map[_position.X + dx, _position.Y + dy]))
                    emptyDirections.Add(direction);

            return emptyDirections;
        }

        private int GetRandomStepCount()
            => _random.Next(1, 5);

        private (int, int) GetDestinationPosition()
            => _isChasing ? GetDestinationPositionChase() : GetDestinationPositionPatrol();

        private (int, int) GetDestinationPositionChase()
        {
            var gapX = Math.Abs(Gameplay.PlayerPosition.X - _position.X);
            var gapY = Math.Abs(Gameplay.PlayerPosition.Y - _position.Y);
            var prioritySortedVectors = _movementVectors
                .OrderByDescending(v => gapX > gapY ? Math.Abs(v.dx) : Math.Abs(v.dy));

            foreach (var (_, dx, dy) in prioritySortedVectors)
            {
                var newX = _position.X + dx;
                var newY = _position.Y + dy;

                bool isMovingTowardsPlayer =
                    (dx > 0 && Gameplay.PlayerPosition.X > _position.X) ||
                    (dx < 0 && Gameplay.PlayerPosition.X < _position.X) ||
                    (dy > 0 && Gameplay.PlayerPosition.Y > _position.Y) ||
                    (dy < 0 && Gameplay.PlayerPosition.Y < _position.Y);

                if (isMovingTowardsPlayer && CanMoveTo(Game.Map[newX, newY]))
                    return (newX, newY);
            }

            return (_position.X, _position.Y);
        }

        private (int, int) GetDestinationPositionPatrol()
        {
            foreach (var (direction, dx, dy) in _movementVectors)
                if (direction == _directionToMove)
                    return (_position.X + dx, _position.Y + dy);

            return (_position.X, _position.Y);
        }

        private bool CanMoveTo(Creature destinationCell)
            => (destinationCell == null || destinationCell is Revo || destinationCell is Player);

        private bool IsDestinationCellSpecial(Creature destinationCell)
            => destinationCell is Revo || destinationCell is Player; //можно добавить что враг убивает cutter и он спавнится как рево

        private void ActWithSpecialCell(Creature destinationCell)
        {
            switch(destinationCell)
            {
                case Player:
                    Game.CharacterIsDead();
                    break;
                case Revo:
                    Gameplay.SpawnNewRevo();
                    break;
            }
        }

        private void MakeStep(int dx, int dy)
        {
            var newPosition = new PositionOnMap(dx, dy);
            Gameplay.ChangeMapAfterSomeoneMove(_position, newPosition, this);
        }

        private void CheckIsEnemySawPlayer()
        {
            if (Gameplay.IsPlayerHidding)
            {
                _isChasing = false;
                return;
            }

            if ((Math.Abs(_position.X - Gameplay.PlayerPosition.X) <= 2 && Math.Abs(_position.Y - Gameplay.PlayerPosition.Y) <= 2) 
                && !_isChasing)
            {
                _isChasing = true;
            }
        }
    }



    class Revo : Creature
    {
        public override string GetImageFileName() 
            => "Images/Revo.png";
    }

    class Wire : Creature
    {
        public override string GetImageFileName() 
            => "Images/Wire.png";
    }

    class Tree : Creature
    {
        public override string GetImageFileName()
            => "Images/Tree.png";
    }
     
    class WireCutter : Creature
    {
        public override string GetImageFileName() 
            => "Images/Cutter.png";
    }

    class Bush : Creature
    {
        public override string GetImageFileName()
            => "Images/Bush.png";
    }
}
