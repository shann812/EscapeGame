namespace EscapeRun
{
    public interface ICreature
    {
        string GetImageFileName();
        void Act();
    }

    public interface IPositionable
    {
        void SetPosition(int dx, int dy);
    }
}
