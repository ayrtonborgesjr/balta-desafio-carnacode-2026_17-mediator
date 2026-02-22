using Chat.Console.Colleagues;

namespace Chat.Console.Interfaces;

public interface IChatMediator
{
    void RegisterUser(ChatUser user);
    void RemoveUser(ChatUser user);
    void SendMessage(string message, ChatUser sender);
    void SendPrivateMessage(string message, ChatUser sender, ChatUser recipient);
    void MuteUser(ChatUser requester, ChatUser target);
}