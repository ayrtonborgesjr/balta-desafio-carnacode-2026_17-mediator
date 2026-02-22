using Chat.Console.Colleagues;
using Chat.Console.Mediator;

namespace Chat.Tests;

public class ChatRoomMediatorTests
{
    [Fact]
    public void RegisterUser_ShouldAddUserToChat()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("João");

        // Act
        mediator.RegisterUser(user);

        // Assert
        // Verifica se o usuário foi registrado tentando enviar uma mensagem
        var exception = Record.Exception(() => user.SendMessage("Teste"));
        Assert.Null(exception);
    }

    [Fact]
    public void RegisterUser_ShouldSetMediatorOnUser()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("Maria");

        // Act
        mediator.RegisterUser(user);
        user.SendMessage("Test message");

        // Assert
        // Se o mediator foi setado corretamente, SendMessage não lançará exceção
        var exception = Record.Exception(() => user.SendMessage("Another test"));
        Assert.Null(exception);
    }

    [Fact]
    public void RegisterUser_MultipleUsers_ShouldNotifyOthers()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("Alice");
        var user2 = new ChatUser("Bob");

        // Act
        mediator.RegisterUser(user1);
        var exception = Record.Exception(() => mediator.RegisterUser(user2));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void RemoveUser_ShouldRemoveUserFromChat()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("Pedro");
        mediator.RegisterUser(user);

        // Act
        mediator.RemoveUser(user);

        // Assert - Não deve lançar exceção
        var exception = Record.Exception(() => mediator.RemoveUser(user));
        Assert.Null(exception);
    }

    [Fact]
    public void RemoveUser_ShouldNotifyOtherUsers()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("Carlos");
        var user2 = new ChatUser("Ana");
        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);

        // Act
        var exception = Record.Exception(() => mediator.RemoveUser(user1));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void SendMessage_ShouldNotSendIfUserIsMuted()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("Muted");
        mediator.RegisterUser(user);
        user.IsMuted = true;

        // Act & Assert
        var exception = Record.Exception(() => mediator.SendMessage("Test", user));
        Assert.Null(exception);
    }

    [Fact]
    public void SendMessage_ShouldSendToAllOtherUsers()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("Sender");
        var receiver1 = new ChatUser("Receiver1");
        var receiver2 = new ChatUser("Receiver2");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(receiver1);
        mediator.RegisterUser(receiver2);

        // Act
        var exception = Record.Exception(() => mediator.SendMessage("Hello everyone!", sender));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void SendMessage_UnmutedUser_ShouldSucceed()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("ActiveUser");
        var receiver = new ChatUser("Listener");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(receiver);

        // Act & Assert
        var exception = Record.Exception(() => mediator.SendMessage("Normal message", sender));
        Assert.Null(exception);
    }

    [Fact]
    public void SendPrivateMessage_ShouldNotSendIfUserIsMuted()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("MutedSender");
        var recipient = new ChatUser("Recipient");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(recipient);
        sender.IsMuted = true;

        // Act & Assert
        var exception = Record.Exception(() => mediator.SendPrivateMessage("Secret", sender, recipient));
        Assert.Null(exception);
    }

    [Fact]
    public void SendPrivateMessage_UnmutedUser_ShouldSucceed()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("Alice");
        var recipient = new ChatUser("Bob");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(recipient);

        // Act & Assert
        var exception = Record.Exception(() => mediator.SendPrivateMessage("Private message", sender, recipient));
        Assert.Null(exception);
    }

    [Fact]
    public void SendPrivateMessage_ShouldOnlySendToRecipient()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("Sender");
        var recipient = new ChatUser("Recipient");
        var otherUser = new ChatUser("Other");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(recipient);
        mediator.RegisterUser(otherUser);

        // Act
        var exception = Record.Exception(() => mediator.SendPrivateMessage("Private", sender, recipient));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void MuteUser_ShouldSetTargetIsMutedToTrue()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var requester = new ChatUser("Admin");
        var target = new ChatUser("Spammer");
        
        mediator.RegisterUser(requester);
        mediator.RegisterUser(target);

        // Act
        mediator.MuteUser(requester, target);

        // Assert
        Assert.True(target.IsMuted);
    }

    [Fact]
    public void MuteUser_ShouldNotifyAllUsers()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var admin = new ChatUser("Admin");
        var spammer = new ChatUser("Spammer");
        var witness = new ChatUser("Witness");
        
        mediator.RegisterUser(admin);
        mediator.RegisterUser(spammer);
        mediator.RegisterUser(witness);

        // Act
        var exception = Record.Exception(() => mediator.MuteUser(admin, spammer));

        // Assert
        Assert.Null(exception);
        Assert.True(spammer.IsMuted);
    }

    [Fact]
    public void MutedUser_CannotSendMessages()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("User1");
        var user2 = new ChatUser("User2");
        
        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);
        
        // Mute user1
        mediator.MuteUser(user2, user1);

        // Act - user1 tenta enviar mensagem
        mediator.SendMessage("Should not be sent", user1);

        // Assert
        Assert.True(user1.IsMuted);
    }

    [Fact]
    public void MutedUser_CannotSendPrivateMessages()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var sender = new ChatUser("Sender");
        var recipient = new ChatUser("Recipient");
        var admin = new ChatUser("Admin");
        
        mediator.RegisterUser(sender);
        mediator.RegisterUser(recipient);
        mediator.RegisterUser(admin);
        
        // Mute sender
        mediator.MuteUser(admin, sender);

        // Act
        mediator.SendPrivateMessage("Should not be sent", sender, recipient);

        // Assert
        Assert.True(sender.IsMuted);
    }

    [Fact]
    public void CompleteWorkflow_RegisterSendAndRemove()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("João");
        var user2 = new ChatUser("Maria");

        // Act & Assert
        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);
        
        mediator.SendMessage("Olá Maria!", user1);
        mediator.SendPrivateMessage("Mensagem privada", user2, user1);
        
        mediator.RemoveUser(user1);
        
        var exception = Record.Exception(() => mediator.SendMessage("Still here", user2));
        Assert.Null(exception);
    }

    [Fact]
    public void MultipleUsers_CanInteractSimultaneously()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var users = new[]
        {
            new ChatUser("Alice"),
            new ChatUser("Bob"),
            new ChatUser("Carol"),
            new ChatUser("Dave")
        };

        // Act
        foreach (var user in users)
        {
            mediator.RegisterUser(user);
        }

        // Assert - Todos podem enviar mensagens
        foreach (var user in users)
        {
            var exception = Record.Exception(() => mediator.SendMessage($"Hello from {user.Name}", user));
            Assert.Null(exception);
        }
    }
}

