using Chat.Console.Colleagues;
using Chat.Console.Interfaces;

namespace Chat.Console.Mediator;

public class ChatRoomMediator : IChatMediator
{
    private readonly List<ChatUser> _users = new();
    private readonly List<string> _messageLog = new();

    public void RegisterUser(ChatUser user)
    {
        _users.Add(user);
        user.SetMediator(this);

        NotifyAll($"{user.Name} entrou no grupo", user);
        System.Console.WriteLine($"[Sistema] {user.Name} entrou no chat");
    }

    public void RemoveUser(ChatUser user)
    {
        _users.Remove(user);
        NotifyAll($"{user.Name} saiu do grupo", user);
        System.Console.WriteLine($"[Sistema] {user.Name} saiu do chat");
    }

    public void SendMessage(string message, ChatUser sender)
    {
        if (sender.IsMuted)
        {
            System.Console.WriteLine($"[{sender.Name}] ❌ Você está mutado");
            return;
        }

        _messageLog.Add($"{sender.Name}: {message}");

        foreach (var user in _users.Where(u => u != sender))
        {
            user.ReceiveMessage(sender.Name, message);
        }
    }

    public void SendPrivateMessage(string message, ChatUser sender, ChatUser recipient)
    {
        if (sender.IsMuted)
        {
            System.Console.WriteLine($"[{sender.Name}] ❌ Você está mutado");
            return;
        }

        recipient.ReceivePrivateMessage(sender.Name, message);
        _messageLog.Add($"(Privado) {sender.Name} → {recipient.Name}: {message}");
    }

    public void MuteUser(ChatUser requester, ChatUser target)
    {
        target.IsMuted = true;
        NotifyAll($"{target.Name} foi mutado por {requester.Name}", requester);
    }

    private void NotifyAll(string notification, ChatUser? except = null)
    {
        foreach (var user in _users)
        {
            if (user != except)
                user.ReceiveNotification(notification);
        }
    }
}