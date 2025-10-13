public class Character
{
    public Direction facing { get; set; }
    public (int X, int Y) position { get; set; }

    public Character()
    {
        facing = Direction.East;
        position = new(0, 0);
    }

    public void turnRight()
    {
        facing = facing switch //miss beetje rare manier van dit doen, maar maakt het erg readable. 
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            _ => throw new Exception("bro wat are you doin")
        };
    }

    public void turnLeft()
    {
        facing = facing switch
        {
            Direction.North => Direction.West,
            Direction.West => Direction.South,
            Direction.South => Direction.East,
            Direction.East => Direction.North,
            _ => throw new Exception("bro wat are you doin")

        };
    }

    public void moveForward(int steps)
    {
        position = facing switch
        {
            Direction.North => (position.X, position.Y + steps),
            Direction.West => (position.X - steps, position.Y),
            Direction.South => (position.X, position.Y - steps),
            Direction.East => (position.X + steps, position.Y),
            _ => throw new Exception("please stop doing impossible shit")
        };
    }
}

public enum Direction
{
    North,
    East,
    South,
    West
}