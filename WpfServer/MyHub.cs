using Microsoft.AspNetCore.SignalR;
using SimpleAuthSystem;
using System;
using System.Threading.Tasks;
using ZXing.QrCode.Internal;

namespace WpfServer
{
    public class MyHub : Hub
    {
        public async Task SendRequest(string incomingString)
        {
            // 1. Notify the Server UI that a message arrived
            ServerEvents.RaiseMessageReceived(incomingString);

            // 2. Send back a string and a boolean as the response

            Tuple<bool, string> ticketStatus = DatabaseManager.TapTicket(incomingString);

            bool successStatus = ticketStatus.Item1;
            string responseText = ticketStatus.Item2;

            await Clients.Caller.SendAsync("ReceiveResponse", responseText, successStatus);
        }

        // Inside MyHub.cs
        public async Task FetchData()
        {
            // Log it on the server UI
            ServerEvents.RaiseMessageReceived("Client requested JSON data (no input provided).");

            // Create a simple object to send as JSON
            var dataObject = new
            {
                Time = DateTime.Now.ToString("HH:mm:ss"),
                Message = "Here is your requested data",
                SystemStatus = "Healthy"
            };

            // Note: SignalR automatically converts C# objects to JSON strings!
            await Clients.Caller.SendAsync("ReceiveDataOnly", dataObject);
        }
    }

    // Simple static class to bridge the Hub and the WPF Window
    public static class ServerEvents
    {
        public static event Action<string>? OnMessageReceived;
        public static void RaiseMessageReceived(string msg) => OnMessageReceived?.Invoke(msg);
    }
}
