namespace task04;

// Крейсер - медленный, но мощный
public class Cruiser : ISpaceship
{
    private int _angle = 0;
    private int _pos = 0;

    public int Speed => 50;
    public int FirePower => 100;

    public void MoveForward()
    {
        _pos += Speed;
    }

    public void Rotate(int angle)
    {
        _angle += angle;
        if (_angle >= 360)
            _angle -= 360;
        if (_angle < 0)
            _angle += 360;
    }

    public void Fire()
    {
        // без Console.WriteLine
    }

    public int GetPos() => _pos;
    public int GetAngle() => _angle;
}