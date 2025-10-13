public interface ICommand
{
    void Execute(GameState gameState);
}

public abstract class Command : ICommand
{
    public string[] arguments;
    public abstract void Execute(GameState gameState);
}

public class MoveCommand : Command
{
    int steps;

    public MoveCommand(string[] args)
    {
        arguments = args;
        steps = int.Parse(args[0]);
    }

    public override void Execute(GameState gameState)
    {
        gameState.character.moveForward(steps);
        Program.textTrace.Add("Move " + string.Join(" ", arguments));
    }
}

public class TurnCommand : Command
{
    string direction;
    public TurnCommand(string[] args)
    {
        arguments = args;
        direction = args[0];
    }

    public override void Execute(GameState gameState)
    {
        if (direction == "right") gameState.character.turnRight();
        if (direction == "left") gameState.character.turnLeft();
        Program.textTrace.Add("Turn " + string.Join(" ", arguments));
    }
}