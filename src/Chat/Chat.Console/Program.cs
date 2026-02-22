using Chat.Console.Colleagues;
using Chat.Console.Mediator;

Console.WriteLine("=== Chat com Mediator Pattern ===\n");

var chatRoom = new ChatRoomMediator();

var alice = new ChatUser("Alice");
var bob = new ChatUser("Bob");
var carlos = new ChatUser("Carlos");
var diana = new ChatUser("Diana");

alice.SetMediator(chatRoom);
bob.SetMediator(chatRoom);
carlos.SetMediator(chatRoom);
diana.SetMediator(chatRoom);

alice.JoinChat();
bob.JoinChat();
carlos.JoinChat();
diana.JoinChat();

Console.WriteLine("\n=== Conversa ===");
alice.SendMessage("Olá, pessoal!");
bob.SendMessage("Oi, Alice!");

Console.WriteLine("\n=== Privado ===");
alice.SendPrivateMessage(bob, "Você viu o relatório?");

Console.WriteLine("\n=== Moderação ===");
alice.MuteUser(carlos);
carlos.SendMessage("Ainda posso falar?");

Console.WriteLine("\n=== Saída ===");
diana.LeaveChat();
alice.SendMessage("Diana saiu");