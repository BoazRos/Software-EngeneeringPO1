public interface ICommand
{
    public abstract void Execute();
}

public class MoveCommand : ICommand
{
    private int steps;
    private GameState gameState;

    public MoveCommand(string[] args)
    {
        steps = int.Parse(args[0]);
        gameState = GameState.GetInstance();
    }

    public void Execute()
    {
        gameState.character.moveForward(steps);
    }

    public override string ToString() {
        return "Move " + steps;
    }
}

public class TurnCommand : ICommand
{
    private string direction;
    private GameState gameState;

    public TurnCommand(string[] args)
    {
        direction = args[0];
        gameState = GameState.GetInstance();
    }

    public void Execute()
    {
        if (direction == "right") gameState.character.turnRight();
        else if (direction == "left") gameState.character.turnLeft();
        else throw new Exception("Turn command doesnt have proper input");
    }

    public override string ToString() {
        return "Turn " + direction;
    }
}

public class RepeatCommand : ICommand
{
    private int times;
    private string[] body;
    private int baseIndentationBody;

    public RepeatCommand(int times, string[] body, int baseIndentationBody)
    {
        this.times = times;
        this.body = body;
        this.baseIndentationBody = baseIndentationBody;
    }

    public void Execute()
    {
        ScriptParser repeatParse = new ScriptParser(body, baseIndentationBody);

        for (int i = 0; i < times; i++) //loop over body x times and execute the command directly
        {
            foreach (ICommand cmd in repeatParse.commandList)
            {
                cmd.Execute();
            }
        }
    }

    public override string ToString()
    {
        string output = "";
        ScriptParser repeatParse = new ScriptParser(body, baseIndentationBody);

        for (int i = 0; i < times; i++) //loop over body x times and execute the command directly
        {
            foreach (ICommand cmd in repeatParse.commandList) {
                output += cmd.ToString() + ", ";
            }
        }
        return output;
    }
}