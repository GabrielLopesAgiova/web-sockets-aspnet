using System.Net.WebSockets;
using System.Text;

// Console.Write("Digite o seu nome: ");
// var name = Console.ReadLine();

using var webSocketClient = new ClientWebSocket();

await webSocketClient.ConnectAsync(
    new Uri("ws://localhost:5257/"), cancellationToken: CancellationToken.None);

var buffer = new byte[1024];

// _ = Task.Run(async () =>
// {
//     
//     var message = Console.ReadLine();
//     if (message != string.Empty)
//     {
//         await webSocketClient.SendAsync(
//             Encoding.UTF8.GetBytes($"{name}: {message}"), 
//             WebSocketMessageType.Text, 
//             true, 
//             CancellationToken.None);
//     }
// });


while (webSocketClient.State == WebSocketState.Open)
{
    
    var result = await webSocketClient.ReceiveAsync(buffer, CancellationToken.None);

    if (result.MessageType == WebSocketMessageType.Close)
        await webSocketClient.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
    else 
        Console.WriteLine(Encoding.ASCII.GetString(buffer));
    
}
