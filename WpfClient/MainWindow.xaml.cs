using Microsoft.AspNetCore.SignalR.Client;
using System.Windows;

namespace WpfClient;

public partial class MainWindow : Window
{
    private HubConnection _connection;

    public MainWindow()
    {
        InitializeComponent();

        // 1. Setup Connection (Use Server IP if on different machines)
        _connection = new HubConnectionBuilder()
            .WithUrl("http://192.168.1.50:5000/requestHub")
            .WithAutomaticReconnect()
            .Build();

        // 2. Define what happens when the server sends a response
        _connection.On<string, bool>("ReceiveResponse", (text, flag) =>
        {
            Dispatcher.Invoke(() =>
            {
                ResponseLabel.Text = text;
                StatusLabel.Text = $"Boolean: {flag}";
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
}