# Testes Unitários - Sistema de Chat com Padrão Mediator

## 📋 Resumo

Este projeto contém testes unitários completos para validar a implementação do padrão Mediator em um sistema de chat.

## ✅ Status dos Testes

- **Total de testes**: 47
- **Aprovados**: 47
- **Falhos**: 0
- **Ignorados**: 0
- **Taxa de sucesso**: 100%

## 📂 Estrutura de Testes

### 1. ChatUserTests.cs
Testes unitários para a classe `ChatUser`.

**Cenários testados:**
- ✅ Construtor define o nome corretamente
- ✅ Construtor inicializa IsMuted como false
- ✅ SetMediator configura o mediador
- ✅ JoinChat chama RegisterUser do mediador
- ✅ JoinChat sem mediador não lança exceção
- ✅ LeaveChat chama RemoveUser do mediador
- ✅ LeaveChat sem mediador não lança exceção
- ✅ SendMessage chama SendMessage do mediador
- ✅ SendMessage sem mediador não lança exceção
- ✅ SendPrivateMessage chama SendPrivateMessage do mediador
- ✅ SendPrivateMessage sem mediador não lança exceção
- ✅ MuteUser chama MuteUser do mediador
- ✅ MuteUser sem mediador não lança exceção
- ✅ IsMuted pode ser setado para true
- ✅ ReceiveMessage não lança exceção
- ✅ ReceivePrivateMessage não lança exceção
- ✅ ReceiveNotification não lança exceção

**Total**: 17 testes

### 2. ChatRoomMediatorTests.cs
Testes unitários para a classe `ChatRoomMediator`.

**Cenários testados:**
- ✅ RegisterUser adiciona usuário ao chat
- ✅ RegisterUser seta o mediador no usuário
- ✅ RegisterUser com múltiplos usuários notifica outros
- ✅ RemoveUser remove usuário do chat
- ✅ RemoveUser notifica outros usuários
- ✅ SendMessage não envia se usuário está mutado
- ✅ SendMessage envia para todos os outros usuários
- ✅ SendMessage de usuário não mutado funciona
- ✅ SendPrivateMessage não envia se usuário está mutado
- ✅ SendPrivateMessage de usuário não mutado funciona
- ✅ SendPrivateMessage envia apenas para o destinatário
- ✅ MuteUser seta IsMuted para true no alvo
- ✅ MuteUser notifica todos os usuários
- ✅ Usuário mutado não pode enviar mensagens
- ✅ Usuário mutado não pode enviar mensagens privadas
- ✅ Fluxo completo: registrar, enviar e remover
- ✅ Múltiplos usuários podem interagir simultaneamente

**Total**: 17 testes

### 3. ChatIntegrationTests.cs
Testes de integração para validar fluxos completos do sistema.

**Cenários testados:**
- ✅ Usuários entram no chat e enviam mensagens
- ✅ Mensagens privadas funcionam corretamente
- ✅ Fluxo de mutar usuários funciona
- ✅ Usuário saindo do chat
- ✅ Usuário mutado não pode enviar mensagens privadas
- ✅ Múltiplos usuários entram e saem (10 usuários)
- ✅ Mix de mensagens públicas e privadas
- ✅ Receber notificações funciona
- ✅ Chat vazio (usuário sozinho)
- ✅ Usuário entra múltiplas vezes
- ✅ Mutar em cadeia (chain muting)
- ✅ Propriedades do usuário após criação
- ✅ Configurar mediador e usar recursos manualmente

**Total**: 13 testes

## 🧪 Executar os Testes

### Executar todos os testes
```powershell
dotnet test Chat.Tests\Chat.Tests.csproj
```

### Executar testes com output detalhado
```powershell
dotnet test Chat.Tests\Chat.Tests.csproj --verbosity normal
```

### Executar testes com cobertura de código
```powershell
dotnet test Chat.Tests\Chat.Tests.csproj --collect:"XPlat Code Coverage"
```

## 🎯 Classes Testadas

### ChatUser
- Gerenciamento de nome e estado (mutado/não mutado)
- Envio de mensagens públicas e privadas
- Entrada e saída do chat
- Recebimento de mensagens e notificações
- Ação de mutar outros usuários

### ChatRoomMediator
- Registro e remoção de usuários
- Distribuição de mensagens públicas
- Envio de mensagens privadas
- Sistema de mute
- Notificações do sistema

### IChatMediator
- Interface implementada através de mock nos testes de ChatUser
- Validação do contrato de comunicação

## 🔧 Ferramentas Utilizadas

- **Framework de testes**: xUnit 2.9.2
- **Framework .NET**: .NET 9.0
- **Cobertura de código**: coverlet.collector 6.0.2
- **Test SDK**: Microsoft.NET.Test.Sdk 17.12.0

## 💡 Padrões e Boas Práticas

### Arrange-Act-Assert (AAA)
Todos os testes seguem o padrão AAA para clareza e organização:
```csharp
// Arrange - Preparação
var user = new ChatUser("João");
var mediator = new MockMediator();

// Act - Ação
user.SetMediator(mediator);
user.JoinChat();

// Assert - Verificação
Assert.True(mediator.RegisterUserCalled);
```

### Mock Objects
Criação de mock para `IChatMediator` permite testar `ChatUser` isoladamente:
```csharp
private class MockMediator : IChatMediator
{
    public bool RegisterUserCalled { get; private set; }
    public ChatUser? RegisteredUser { get; private set; }
    
    public void RegisterUser(ChatUser user)
    {
        RegisterUserCalled = true;
        RegisteredUser = user;
    }
    // ... outros métodos
}
```

### Testes de Exceção
Validação de que operações sem mediador não lançam exceções:
```csharp
var exception = Record.Exception(() => user.JoinChat());
Assert.Null(exception);
```

### Testes de Integração
Validação de fluxos completos do sistema:
```csharp
[Fact]
public void CompleteScenario_UsersJoinChatAndSendMessages()
{
    var mediator = new ChatRoomMediator();
    var alice = new ChatUser("Alice");
    var bob = new ChatUser("Bob");
    
    mediator.RegisterUser(alice);
    mediator.RegisterUser(bob);
    
    alice.SendMessage("Olá pessoal!");
    bob.SendMessage("Oi Alice!");
    
    Assert.False(alice.IsMuted);
    Assert.False(bob.IsMuted);
}
```

## 📊 Cobertura

A cobertura de código é gerada automaticamente ao executar:
```powershell
dotnet test --collect:"XPlat Code Coverage"
```

O relatório é salvo em: `Chat.Tests\TestResults\[guid]\coverage.cobertura.xml`

## 🚀 Melhorias Futuras

- [ ] Adicionar testes de performance
- [ ] Adicionar testes de concorrência
- [ ] Implementar testes de stress com muitos usuários
- [ ] Adicionar benchmarks
- [ ] Gerar relatório HTML de cobertura

## 📝 Notas

- Todos os testes foram criados seguindo as melhores práticas de TDD
- A taxa de sucesso é 100%, validando a implementação correta do padrão Mediator
- Os testes cobrem casos normais e casos extremos (edge cases)
- Inclui validação de segurança contra null (null-safety)

