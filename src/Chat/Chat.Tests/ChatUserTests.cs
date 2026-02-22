using Chat.Console.Colleagues;
using Chat.Console.Interfaces;

namespace Chat.Tests;

public class ChatUserTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        // Arrange & Act
        var user = new ChatUser("João");

        // Assert
        Assert.Equal("João", user.Name);
    }

    [Fact]
    public void Constructor_ShouldInitializeIsMutedAsFalse()
    {
        // Arrange & Act
        var user = new ChatUser("Maria");

        // Assert
        Assert.False(user.IsMuted);
    }

    [Fact]
    public void SetMediator_ShouldSetMediator()
    {
        // Arrange
        var user = new ChatUser("Pedro");
        var mediator = new MockMediator();

        // Act
        user.SetMediator(mediator);
        user.JoinChat();

        // Assert
        Assert.True(mediator.RegisterUserCalled);
    }

    [Fact]
    public void JoinChat_ShouldCallMediatorRegisterUser()
    {
        // Arrange
        var user = new ChatUser("Ana");
        var mediator = new MockMediator();
        user.SetMediator(mediator);

        // Act
        user.JoinChat();

        // Assert
        Assert.True(mediator.RegisterUserCalled);
        Assert.Equal(user, mediator.RegisteredUser);
    }

    [Fact]
    public void JoinChat_WithoutMediator_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Carlos");

        // Act & Assert
        var exception = Record.Exception(() => user.JoinChat());
        Assert.Null(exception);
    }

    [Fact]
    public void LeaveChat_ShouldCallMediatorRemoveUser()
    {
        // Arrange
        var user = new ChatUser("Lucia");
        var mediator = new MockMediator();
        user.SetMediator(mediator);

        // Act
        user.LeaveChat();

        // Assert
        Assert.True(mediator.RemoveUserCalled);
        Assert.Equal(user, mediator.RemovedUser);
    }

    [Fact]
    public void LeaveChat_WithoutMediator_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Fernando");

        // Act & Assert
        var exception = Record.Exception(() => user.LeaveChat());
        Assert.Null(exception);
    }

    [Fact]
    public void SendMessage_ShouldCallMediatorSendMessage()
    {
        // Arrange
        var user = new ChatUser("Julia");
        var mediator = new MockMediator();
        user.SetMediator(mediator);
        var message = "Olá a todos!";

        // Act
        user.SendMessage(message);

        // Assert
        Assert.True(mediator.SendMessageCalled);
        Assert.Equal(message, mediator.SentMessage);
        Assert.Equal(user, mediator.MessageSender);
    }

    [Fact]
    public void SendMessage_WithoutMediator_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Roberto");

        // Act & Assert
        var exception = Record.Exception(() => user.SendMessage("Teste"));
        Assert.Null(exception);
    }

    [Fact]
    public void SendPrivateMessage_ShouldCallMediatorSendPrivateMessage()
    {
        // Arrange
        var sender = new ChatUser("Alice");
        var recipient = new ChatUser("Bob");
        var mediator = new MockMediator();
        sender.SetMediator(mediator);
        var message = "Mensagem privada";

        // Act
        sender.SendPrivateMessage(recipient, message);

        // Assert
        Assert.True(mediator.SendPrivateMessageCalled);
        Assert.Equal(message, mediator.PrivateMessage);
        Assert.Equal(sender, mediator.PrivateMessageSender);
        Assert.Equal(recipient, mediator.PrivateMessageRecipient);
    }

    [Fact]
    public void SendPrivateMessage_WithoutMediator_ShouldNotThrowException()
    {
        // Arrange
        var sender = new ChatUser("Carol");
        var recipient = new ChatUser("Dave");

        // Act & Assert
        var exception = Record.Exception(() => sender.SendPrivateMessage(recipient, "Teste"));
        Assert.Null(exception);
    }

    [Fact]
    public void MuteUser_ShouldCallMediatorMuteUser()
    {
        // Arrange
        var requester = new ChatUser("Admin");
        var target = new ChatUser("Spammer");
        var mediator = new MockMediator();
        requester.SetMediator(mediator);

        // Act
        requester.MuteUser(target);

        // Assert
        Assert.True(mediator.MuteUserCalled);
        Assert.Equal(requester, mediator.MuteRequester);
        Assert.Equal(target, mediator.MuteTarget);
    }

    [Fact]
    public void MuteUser_WithoutMediator_ShouldNotThrowException()
    {
        // Arrange
        var requester = new ChatUser("User1");
        var target = new ChatUser("User2");

        // Act & Assert
        var exception = Record.Exception(() => requester.MuteUser(target));
        Assert.Null(exception);
    }

    [Fact]
    public void IsMuted_CanBeSetToTrue()
    {
        // Arrange
        var user = new ChatUser("TestUser");

        // Act
        user.IsMuted = true;

        // Assert
        Assert.True(user.IsMuted);
    }

    [Fact]
    public void ReceiveMessage_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Receiver");

        // Act & Assert
        var exception = Record.Exception(() => user.ReceiveMessage("Sender", "Hello"));
        Assert.Null(exception);
    }

    [Fact]
    public void ReceivePrivateMessage_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Receiver");

        // Act & Assert
        var exception = Record.Exception(() => user.ReceivePrivateMessage("Sender", "Secret message"));
        Assert.Null(exception);
    }

    [Fact]
    public void ReceiveNotification_ShouldNotThrowException()
    {
        // Arrange
        var user = new ChatUser("Receiver");

        // Act & Assert
        var exception = Record.Exception(() => user.ReceiveNotification("System notification"));
        Assert.Null(exception);
    }

    // Mock do Mediator para testes
    private class MockMediator : IChatMediator
    {
        public bool RegisterUserCalled { get; private set; }
        public ChatUser? RegisteredUser { get; private set; }

        public bool RemoveUserCalled { get; private set; }
        public ChatUser? RemovedUser { get; private set; }

        public bool SendMessageCalled { get; private set; }
        public string? SentMessage { get; private set; }
        public ChatUser? MessageSender { get; private set; }

        public bool SendPrivateMessageCalled { get; private set; }
        public string? PrivateMessage { get; private set; }
        public ChatUser? PrivateMessageSender { get; private set; }
        public ChatUser? PrivateMessageRecipient { get; private set; }

        public bool MuteUserCalled { get; private set; }
        public ChatUser? MuteRequester { get; private set; }
        public ChatUser? MuteTarget { get; private set; }

        public void RegisterUser(ChatUser user)
        {
            RegisterUserCalled = true;
            RegisteredUser = user;
        }

        public void RemoveUser(ChatUser user)
        {
            RemoveUserCalled = true;
            RemovedUser = user;
        }

        public void SendMessage(string message, ChatUser sender)
        {
            SendMessageCalled = true;
            SentMessage = message;
            MessageSender = sender;
        }

        public void SendPrivateMessage(string message, ChatUser sender, ChatUser recipient)
        {
            SendPrivateMessageCalled = true;
            PrivateMessage = message;
            PrivateMessageSender = sender;
            PrivateMessageRecipient = recipient;
        }

        public void MuteUser(ChatUser requester, ChatUser target)
        {
            MuteUserCalled = true;
            MuteRequester = requester;
            MuteTarget = target;
        }
    }
}

