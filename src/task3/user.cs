 public interface IUser
    {
        string Name { get; }
        bool IsAdmin { get; }
        void ReceiveMessage(string channel, string from, string message);
        void ReceiveSystem(string channel, string message);
    }

// --- Реализация пользователя ---
public class User : IUser
{
    public string Name { get; }
    public bool IsAdmin { get; }

    private readonly IMediator _mediator;

    public User(string name, IMediator mediator, bool isAdmin = false)
    {
        Name = name;
        _mediator = mediator;
        IsAdmin = isAdmin;
    }

    public void Join(string channel)
    {
        _mediator.Register(channel, this);
    }

    public void Leave(string channel)
    {
        _mediator.Unregister(channel, this);
    }

    public void Send(string channel, string message)
    {
        _mediator.SendToChannel(channel, this, message);
    }

    public void SendPrivate(IUser to, string message)
    {
        _mediator.SendPrivate(this, to, message);
    }

    public void SendCrossChannel(string sourceChannel, string targetChannel, string message)
    {
        _mediator.SendToChannelFromOtherChannel(sourceChannel, targetChannel, this, message);
    }

    public void ReceiveMessage(string channel, string from, string message)
    {
        Console.WriteLine($"[{channel}] {from} -> {Name}: {message}");
    }

    public void ReceiveSystem(string channel, string message)
    {
        Console.WriteLine($"[{channel}] (system) -> {Name}: {message}");
    }
}