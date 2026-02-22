using Chat.Console.Interfaces;

namespace Chat.Console.Colleagues;

public class ChatUser
{
    private IChatMediator? _mediator;

    public string Name { get; }
    public bool IsMuted { get; set; }

    public ChatUser(string name)
    {
        Name = name;
    }

    public void SetMediator(IChatMediator mediator)
    {
        _mediator = mediator;
    }

    public void JoinChat()
    {
        _mediator?.RegisterUser(this);
    }

    public void LeaveChat()
    {
        _mediator?.RemoveUser(this);
    }

    public void SendMessage(string message)
    {
        System.Console.WriteLine($"[{Name}] Enviando: {message}");
        _mediator?.SendMessage(message, this);
    }

    public void SendPrivateMessage(ChatUser recipient, string message)
    {
        System.Console.WriteLine($"[{Name}] Enviando privado para {recipient.Name}");
        _mediator?.SendPrivateMessage(message, this, recipient);
    }

    public void MuteUser(ChatUser target)
    {
        _mediator?.MuteUser(this, target);
    }

    public void ReceiveMessage(string senderName, string message)
    {
        System.Console.WriteLine($"  → [{Name}] Recebeu de {senderName}: {message}");
    }

    public void ReceivePrivateMessage(string senderName, string message)
    {
        System.Console.WriteLine($"  → [{Name}] 🔒 Privado de {senderName}: {message}");
    }

    public void ReceiveNotification(string notification)
    {
        System.Console.WriteLine($"  → [{Name}] ℹ️ {notification}");
    }
}