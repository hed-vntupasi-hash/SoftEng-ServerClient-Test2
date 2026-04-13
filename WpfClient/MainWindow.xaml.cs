using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace WpfClient;

public partial class MainWindow : Window
{
    private HubConnection _connection;









    class Type
    {
        public int id { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
    }

    class Event
    {
        public int id { get; set; }
        public string name { get; set; }
        public DateOnly start_date { get; set; }
        public DateOnly end_date { get; set; }
    }

    class TicketPurchase
    {
        public Type[] types { get; set; }
        public Event[] events { get; set; }
    }
    private int[] ticketIds;
    private string[] ticketTypes;
    private decimal[] ticketPrices;

    private int[] eventIds;
    private string[] events;
    private DateOnly[] startDates;
    private DateOnly[] endDates;














    public MainWindow()
    {
        InitializeComponent();

        // 1. Setup Connection (Use Server IP if on different machines)
        _connection = new HubConnectionBuilder()
            .WithUrl("http://192.168.1.50:5000/requestHub")
            .WithAutomaticReconnect()
            .Build();







        _connection.On<string>("TicketPurchaseInfoResponse", (text) =>
        {
            Dispatcher.Invoke(() =>
            {
                TicketPurchase ticketPurchase = JsonSerializer.Deserialize<TicketPurchase>
                (
                    text,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
                ticketIds = ticketPurchase.types.Select(s => s.id).ToArray();
                ticketTypes = ticketPurchase.types.Select(s => s.name).ToArray();
                ticketPrices = ticketPurchase.types.Select(s => s.price).ToArray();

                eventIds = ticketPurchase.events.Select(s => s.id).ToArray();
                events = ticketPurchase.events.Select(s => s.name).ToArray(); ;
                startDates = ticketPurchase.events.Select(s => s.start_date).ToArray(); ;
                endDates = ticketPurchase.events.Select(s => s.end_date).ToArray(); ;

                //ResponseLabel.Text = text;
            });
        });












        // 2. Define what happens when the server sends a response
        _connection.On<string, bool>("ReceiveResponse", (text, flag) =>
        {
            Dispatcher.Invoke(() =>
            {
                ResponseLabel.Text = text;
                StatusLabel.Text = $"Boolean: {flag}";
            });
        });

        _connection.On<object>("ReceiveDataOnly", (data) =>
        {
            Dispatcher.Invoke(() =>
            {
                // 'data' comes in as a JsonElement/Object
                ResponseLabel.Text = "Received Data: " + data.ToString();
            });
        });

        StartConnection();
    }

    private async void StartConnection()
    {
        try { await _connection.StartAsync(); }
        catch (Exception ex) { MessageBox.Show($"Connection Error: {ex.Message}"); }
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        if (_connection.State == HubConnectionState.Connected)
        {
            await _connection.InvokeAsync("SendRequest", InputTextBox.Text);
        }
    }
    private async void Fetch_Click(object sender, RoutedEventArgs e)
    {
        if (_connection.State == HubConnectionState.Connected)
        {
            // Calling the method with NO parameters
            await _connection.InvokeAsync("FetchData");
        }
    }
}