// Свет
public class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

public class LightOffCommand : ICommand
{
    private Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo() => _light.On();
}

// Кондиционер
public class ACOnCommand : ICommand
{
    private AirConditioner _ac;
    public ACOnCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.On();
    public void Undo() => _ac.Off();
}

public class ACOffCommand : ICommand
{
    private AirConditioner _ac;
    public ACOffCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.Off();
    public void Undo() => _ac.On();
}

// Телевизор
public class TVOnCommand : ICommand
{
    private TV _tv;
    public TVOnCommand(TV tv) => _tv = tv;
    public void Execute() => _tv.On();
    public void Undo() => _tv.Off();
}

public class TVOffCommand : ICommand
{
    private TV _tv;
    public TVOffCommand(TV tv) => _tv = tv;
    public void Execute() => _tv.Off();
    public void Undo() => _tv.On();
}


public class MacroCommand : ICommand
{
    private List<ICommand> _commands;
    public MacroCommand(List<ICommand> commands) => _commands = commands;

    public void Execute()
    {
        foreach (var command in _commands)
            command.Execute();
    }

    public void Undo()
    {
        for (int i = _commands.Count - 1; i >= 0; i--)
            _commands[i].Undo();
    }
}