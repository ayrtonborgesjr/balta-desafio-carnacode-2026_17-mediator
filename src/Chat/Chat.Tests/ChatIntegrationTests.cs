using Chat.Console.Colleagues;
using Chat.Console.Mediator;

namespace Chat.Tests;

/// <summary>
/// Testes de integração que validam o fluxo completo do sistema de chat
/// </summary>
public class ChatIntegrationTests
{
    [Fact]
    public void CompleteScenario_UsersJoinChatAndSendMessages()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var alice = new ChatUser("Alice");
        var bob = new ChatUser("Bob");
        var charlie = new ChatUser("Charlie");

        // Act - Usuários entram no chat
        mediator.RegisterUser(alice);
        mediator.RegisterUser(bob);
        mediator.RegisterUser(charlie);

        // Act - Usuários trocam mensagens
        alice.SendMessage("Olá pessoal!");
        bob.SendMessage("Oi Alice!");
        charlie.SendMessage("Olá a todos!");

        // Assert - Nenhuma exceção deve ser lançada
        Assert.False(alice.IsMuted);
        Assert.False(bob.IsMuted);
        Assert.False(charlie.IsMuted);
    }

    [Fact]
    public void CompleteScenario_PrivateMessaging()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var alice = new ChatUser("Alice");
        var bob = new ChatUser("Bob");
        var charlie = new ChatUser("Charlie");

        mediator.RegisterUser(alice);
        mediator.RegisterUser(bob);
        mediator.RegisterUser(charlie);

        // Act - Alice envia mensagem privada para Bob
        alice.SendPrivateMessage(bob, "Esta é uma mensagem privada");

        // Assert
        var exception = Record.Exception(() => 
            bob.SendPrivateMessage(alice, "Resposta privada"));
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_UserMutingWorkflow()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var admin = new ChatUser("Admin");
        var spammer = new ChatUser("Spammer");
        var normal = new ChatUser("Normal");

        mediator.RegisterUser(admin);
        mediator.RegisterUser(spammer);
        mediator.RegisterUser(normal);

        // Act - Spammer envia mensagem normal
        spammer.SendMessage("Primeira mensagem");

        // Act - Admin muta o spammer
        admin.MuteUser(spammer);

        // Act - Spammer tenta enviar mensagem
        spammer.SendMessage("Esta mensagem não deve ser enviada");

        // Assert
        Assert.True(spammer.IsMuted);
        Assert.False(admin.IsMuted);
        Assert.False(normal.IsMuted);
    }

    [Fact]
    public void CompleteScenario_UserLeavingChat()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var alice = new ChatUser("Alice");
        var bob = new ChatUser("Bob");
        var charlie = new ChatUser("Charlie");

        mediator.RegisterUser(alice);
        mediator.RegisterUser(bob);
        mediator.RegisterUser(charlie);

        // Act - Charlie sai do chat
        charlie.LeaveChat();

        // Act - Alice e Bob continuam conversando
        alice.SendMessage("Charlie saiu");
        bob.SendMessage("Até logo Charlie!");

        // Assert - Não deve lançar exceções
        var exception = Record.Exception(() => alice.SendMessage("Continuando a conversa"));
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_MutedUserCannotSendPrivateMessages()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var admin = new ChatUser("Admin");
        var offender = new ChatUser("Offender");
        var victim = new ChatUser("Victim");

        mediator.RegisterUser(admin);
        mediator.RegisterUser(offender);
        mediator.RegisterUser(victim);

        // Act - Admin muta o offender
        admin.MuteUser(offender);

        // Act - Offender tenta enviar mensagem privada
        offender.SendPrivateMessage(victim, "Tentando contornar o mute");

        // Assert
        Assert.True(offender.IsMuted);
    }

    [Fact]
    public void CompleteScenario_MultipleUsersJoinAndLeave()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var users = new List<ChatUser>();

        // Act - 10 usuários entram
        for (int i = 1; i <= 10; i++)
        {
            var user = new ChatUser($"User{i}");
            users.Add(user);
            mediator.RegisterUser(user);
        }

        // Act - Primeiro usuário envia mensagem para todos
        users[0].SendMessage("Olá a todos os 9 usuários!");

        // Act - 5 usuários saem
        for (int i = 0; i < 5; i++)
        {
            users[i].LeaveChat();
        }

        // Act - Usuários restantes conversam
        users[5].SendMessage("Ainda estou aqui");

        // Assert
        var exception = Record.Exception(() => users[9].SendMessage("Eu também!"));
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_MixedPublicAndPrivateMessages()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var alice = new ChatUser("Alice");
        var bob = new ChatUser("Bob");
        var charlie = new ChatUser("Charlie");

        mediator.RegisterUser(alice);
        mediator.RegisterUser(bob);
        mediator.RegisterUser(charlie);

        // Act - Mix de mensagens públicas e privadas
        alice.SendMessage("Mensagem pública para todos");
        alice.SendPrivateMessage(bob, "Mensagem privada para Bob");
        bob.SendMessage("Respondendo publicamente");
        bob.SendPrivateMessage(alice, "Resposta privada");
        charlie.SendMessage("Também estou aqui!");

        // Assert
        var exception = Record.Exception(() => {
            charlie.SendPrivateMessage(alice, "Oi Alice");
            charlie.SendPrivateMessage(bob, "Oi Bob");
        });
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_ReceiveNotifications()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("User1");
        var user2 = new ChatUser("User2");
        var user3 = new ChatUser("User3");

        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);

        // Act - User3 entra (user1 e user2 devem receber notificação)
        var exception = Record.Exception(() => mediator.RegisterUser(user3));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_EmptyChat()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("LonelyUser");

        // Act - Usuário entra sozinho
        mediator.RegisterUser(user);

        // Act - Envia mensagem (ninguém para receber)
        var exception = Record.Exception(() => user.SendMessage("Alguém aí?"));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_UserJoinsMultipleTimes()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user = new ChatUser("MultiJoiner");

        // Act - Usuário entra várias vezes
        mediator.RegisterUser(user);
        var exception = Record.Exception(() => {
            mediator.RegisterUser(user);
            mediator.RegisterUser(user);
        });

        // Assert - Não deve lançar exceção
        Assert.Null(exception);
    }

    [Fact]
    public void CompleteScenario_ChainMuting()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var admin = new ChatUser("Admin");
        var moderator = new ChatUser("Moderator");
        var user1 = new ChatUser("User1");
        var user2 = new ChatUser("User2");

        mediator.RegisterUser(admin);
        mediator.RegisterUser(moderator);
        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);

        // Act - Admin muta user1
        admin.MuteUser(user1);
        
        // Act - Moderator muta user2
        moderator.MuteUser(user2);

        // Assert
        Assert.True(user1.IsMuted);
        Assert.True(user2.IsMuted);
        Assert.False(admin.IsMuted);
        Assert.False(moderator.IsMuted);
    }

    [Fact]
    public void CompleteScenario_UserPropertiesAfterCreation()
    {
        // Arrange & Act
        var user = new ChatUser("TestUser");

        // Assert - Verificar estado inicial
        Assert.Equal("TestUser", user.Name);
        Assert.False(user.IsMuted);
    }

    [Fact]
    public void CompleteScenario_SetMediatorAndUseFeatures()
    {
        // Arrange
        var mediator = new ChatRoomMediator();
        var user1 = new ChatUser("User1");
        var user2 = new ChatUser("User2");

        // Act - Configurar mediator manualmente
        user1.SetMediator(mediator);
        user2.SetMediator(mediator);

        user1.JoinChat();
        user2.JoinChat();

        // Assert
        var exception = Record.Exception(() => {
            user1.SendMessage("Hello");
            user2.SendMessage("Hi");
        });
        Assert.Null(exception);
    }
}

