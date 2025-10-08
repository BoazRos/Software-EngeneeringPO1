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
        return;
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
        return;
    }
}