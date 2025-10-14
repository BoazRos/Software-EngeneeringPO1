public class GameState
{
    private static GameState? _instance;
    public Character character = new Character();

    private GameState() { }
    public static GameState GetInstance()
    {
        if (_instance == null)
        {
            _instance = new GameState();
        }
        return _instance;
    }
}