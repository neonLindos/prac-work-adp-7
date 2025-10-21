public interface IMediator
    {
        void CreateChannel(string channel);
        void DeleteChannel(string channel);
        void Register(string channel, IUser user);
        void Unregister(string channel, IUser user);
        void SendToChannel(string channel, IUser from, string message, bool autoCreateChannel = true);
        void SendPrivate(IUser from, IUser to, string message);
        void SendToChannelFromOtherChannel(string sourceChannel, string targetChannel, IUser from, string message);
        void BlockUser(string channel, string adminName, string userName);
        void UnblockUser(string channel, string adminName, string userName);
        IEnumerable<string> ListChannels();
        IEnumerable<string> ListMembers(string channel);
    }