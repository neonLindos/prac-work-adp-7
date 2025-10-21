
public class RemoteControl
{
    private ICommand[] _onCommands;
    private ICommand[] _offCommands;
    private ICommand _lastCommand;

    public RemoteControl(int slots)
    {
        _onCommands = new ICommand[slots];
        _offCommands = new ICommand[slots];

        for (int i = 0; i < slots; i++)
        {
            _onCommands[i] = new NoCommand();
            _offCommands[i] = new NoCommand();
        }

        _lastCommand = new NoCommand();
    }

    public void SetCommand(int slot, ICommand onCommand, ICommand offCommand)
    {
        _onCommands[slot] = onCommand;
        _offCommands[slot] = offCommand;
    }

    public void PressOnButton(int slot)
    {
        _onCommands[slot].Execute();
        _lastCommand = _onCommands[slot];
    }

    public void PressOffButton(int slot)
    {
        _offCommands[slot].Execute();
        _lastCommand = _offCommands[slot];
    }

    public void PressUndoButton()
    {
        _lastCommand.Undo();
    }
}

public class NoCommand : ICommand
{
    public void Execute() => Console.WriteLine("Команда не назначена");
    public void Undo() => Console.WriteLine("Команда не назначена");
}