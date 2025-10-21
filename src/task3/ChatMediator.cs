using System;
using System.Collections.Generic;
using System.Linq;

public class ChatMediator : IMediator
{
    private readonly Dictionary<string, HashSet<IUser>> _channels = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, HashSet<string>> _blocked = new(StringComparer.OrdinalIgnoreCase); // channel -> set of blocked user names
    private readonly ILogger _logger;

    public ChatMediator(ILogger logger = null)
    {
        _logger = logger ?? new ConsoleLogger();
    }

    public void CreateChannel(string channel)
    {
        if (!_channels.ContainsKey(channel))
        {
            _channels[channel] = new HashSet<IUser>();
            _blocked[channel] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _logger.Info($"Создан канал '{channel}'");
        }
        else
        {
            _logger.Warn($"Попытка создать уже существующий канал '{channel}'");
        }
    }

    public void DeleteChannel(string channel)
    {
        if (_channels.Remove(channel))
        {
            _blocked.Remove(channel);
            _logger.Info($"Канал '{channel}' удалён");
        }
        else
        {
            _logger.Warn($"Нельзя удалить несуществующий канал '{channel}'");
        }
    }

    public void Register(string channel, IUser user)
    {
        EnsureChannelExists(channel);
        var members = _channels[channel];

        if (members.Contains(user))
        {
            _logger.Warn($"Пользователь '{user.Name}' уже в канале '{channel}'");
            return;
        }

        if (_blocked[channel].Contains(user.Name))
        {
            user.ReceiveSystem(channel, $"Вход запрещён: вы заблокированы в канале '{channel}'");
            _logger.Warn($"Заблокированный '{user.Name}' попытался присоединиться к '{channel}'");
            return;
        }

        members.Add(user);
        BroadcastSystem(channel, $"{user.Name} присоединился");
        _logger.Info($"Пользователь '{user.Name}' зарегистрирован в '{channel}'");
    }

    public void Unregister(string channel, IUser user)
    {
        if (!_channels.ContainsKey(channel))
        {
            _logger.Warn($"Попытка выйти из несуществующего канала '{channel}'");
            return;
        }

        var members = _channels[channel];
        if (members.Remove(user))
        {
            BroadcastSystem(channel, $"{user.Name} покинул канал");
            _logger.Info($"Пользователь '{user.Name}' вышел из '{channel}'");
        }
        else
        {
            _logger.Warn($"Пользователь '{user.Name}' не был в канале '{channel}'");
        }
    }

    public void SendToChannel(string channel, IUser from, string message, bool autoCreateChannel = true)
    {
        if (!_channels.ContainsKey(channel))
        {
            if (autoCreateChannel)
            {
                CreateChannel(channel);
                _logger.Warn($"Канал '{channel}' не существовал — создан автоматически");
            }
            else
                throw new ChannelNotFoundException(channel);
        }

        if (!_channels[channel].Any(u => string.Equals(u.Name, from.Name, StringComparison.OrdinalIgnoreCase)))
            throw new NotMemberException(from.Name, channel);

        if (_blocked[channel].Contains(from.Name))
            throw new BlockedException(from.Name, channel);

        foreach (var user in _channels[channel])
        {
            // Отправляем всем участникам, включая отправителя (можно настроить иначе)
            user.ReceiveMessage(channel, from.Name, message);
        }
        _logger.Info($"Отправлено в '{channel}' от '{from.Name}': {message}");
    }

    public void SendPrivate(IUser from, IUser to, string message)
    {
        // Без проверки членства: приватные можно отправлять всегда
        to.ReceiveMessage("(private)", from.Name, message);
        from.ReceiveMessage("(private)", from.Name, message); // подтверждение отправителю
        _logger.Info($"Приват от '{from.Name}' -> '{to.Name}': {message}");
    }

    public void SendToChannelFromOtherChannel(string sourceChannel, string targetChannel, IUser from, string message)
    {
        if (!_channels.ContainsKey(sourceChannel))
            throw new ChannelNotFoundException(sourceChannel);

        if (!_channels[sourceChannel].Any(u => string.Equals(u.Name, from.Name, StringComparison.OrdinalIgnoreCase)))
            throw new NotMemberException(from.Name, sourceChannel);

        // Поведение: если целевого канала нет — создаём (по требованию), иначе можно выбросить ошибку
        if (!_channels.ContainsKey(targetChannel))
        {
            CreateChannel(targetChannel);
            _logger.Warn($"Целевой канал '{targetChannel}' не существовал — создан автоматически при кросс-отправке");
        }

        if (_blocked[targetChannel].Contains(from.Name))
            throw new BlockedException(from.Name, targetChannel);

        foreach (var user in _channels[targetChannel])
            user.ReceiveMessage(targetChannel, $"{from.Name}@{sourceChannel}", message);

        _logger.Info($"Кросс-канал: {from.Name} из '{sourceChannel}' -> '{targetChannel}': {message}");
    }

    public void BlockUser(string channel, string adminName, string userName)
    {
        if (!_channels.ContainsKey(channel))
            throw new ChannelNotFoundException(channel);

        // проверяем — инициатор должен быть админ в этом канале
        var admin = _channels[channel].FirstOrDefault(u => string.Equals(u.Name, adminName, StringComparison.OrdinalIgnoreCase));
        if (admin == null || !admin.IsAdmin) throw new UnauthorizedAccessException($"'{adminName}' не админ в канале '{channel}'");

        _blocked[channel].Add(userName);
        // если пользователь сейчас в канале — удаляем и уведомляем
        var target = _channels[channel].FirstOrDefault(u => string.Equals(u.Name, userName, StringComparison.OrdinalIgnoreCase));
        if (target != null)
        {
            _channels[channel].Remove(target);
            target.ReceiveSystem(channel, $"Вы были заблокированы администратором '{adminName}' и удалены из канала '{channel}'");
        }
        BroadcastSystem(channel, $"Пользователь '{userName}' был временно заблокирован администратором '{adminName}'");
        _logger.Info($"'{userName}' заблокирован в '{channel}' админом '{adminName}'");
    }

    public void UnblockUser(string channel, string adminName, string userName)
    {
        if (!_channels.ContainsKey(channel))
            throw new ChannelNotFoundException(channel);

        var admin = _channels[channel].FirstOrDefault(u => string.Equals(u.Name, adminName, StringComparison.OrdinalIgnoreCase));
        if (admin == null || !admin.IsAdmin) throw new UnauthorizedAccessException($"'{adminName}' не админ в канале '{channel}'");

        if (_blocked[channel].Remove(userName))
        {
            BroadcastSystem(channel, $"Пользователь '{userName}' был разблокирован администратором '{adminName}'");
            _logger.Info($"'{userName}' разблокирован в '{channel}' админом '{adminName}'");
        }
        else
        {
            _logger.Warn($"Попытка разблокировать несуществующего в блок-листе '{userName}' в '{channel}'");
        }
    }

    public IEnumerable<string> ListChannels() => _channels.Keys.ToList();

    public IEnumerable<string> ListMembers(string channel)
    {
        if (!_channels.ContainsKey(channel))
            throw new ChannelNotFoundException(channel);
        return _channels[channel].Select(u => u.Name).ToList();
    }

    // --- Вспомогательные ---
    private void EnsureChannelExists(string channel)
    {
        if (!_channels.ContainsKey(channel))
            throw new ChannelNotFoundException(channel);
    }

    private void BroadcastSystem(string channel, string message)
    {
        if (!_channels.ContainsKey(channel)) return;
        foreach (var u in _channels[channel])
            u.ReceiveSystem(channel, message);
    }
}

// --- Исключения ---
public class ChannelNotFoundException : Exception
{
    public ChannelNotFoundException(string channel)
        : base($"Канал '{channel}' не найден") { }
}

public class NotMemberException : Exception
{
    public NotMemberException(string user, string channel)
        : base($"Пользователь '{user}' не состоит в канале '{channel}'") { }
}

public class BlockedException : Exception
{
    public BlockedException(string user, string channel)
        : base($"Пользователь '{user}' заблокирован в канале '{channel}'") { }
}
