public interface ICommand
{
    void Execute(GameState gameState);
}

public abstract class Command
{
    public string[] arguments;
}

public class MoveCommand : Command, ICommand
{
    int steps;

    public MoveCommand(string[] args)
    {
        arguments = args;
        steps = int.Parse(args[0]);
    }

    public void Execute(GameState gameState)
    {
        return;
    }
}

public class TurnCommand : Command, ICommand
{
    string direction;
    public TurnCommand(string[] args)
    {
        arguments = args;
        direction = args[0];
    }

    public void Execute(GameState gameState)
    {
        return;
    }
}

public class RepeatCommand : Command, ICommand
{
    public RepeatCommand(string[] args)
    {
        arguments = args;
    }

    public void Execute(GameState gameState)
    {
        return;
    }
}