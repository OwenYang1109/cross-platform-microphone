using System.Windows;
using MicCore;

namespace MicUI;

public partial class MainWindow : Window
{
    private AudioReceiver? receiver;
    private bool isReceiving = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void StartStopButton_Click(object sender, RoutedEventArgs e)
    {
        if (isReceiving)
            StopReceiving();
        else
            StartReceiving();
    }

    private void StartReceiving()
    {
        string? device = AudioReceiver.GetOutputDevices()
            .FirstOrDefault(d => d.Contains("CABLE Input"));

        if (device == null)
        {
            StatusText.Text = "CABLE Input not found. Is VB-CABLE installed?";
            return;
        }

        try
        {
            receiver = new AudioReceiver();
            receiver.Start(5500, device);
            isReceiving = true;
            StatusText.Text = "Receiving on port 5500...";
            StartStopButton.Content = "Stop Receiving";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private void StopReceiving()
    {
        receiver?.Stop();
        receiver = null;
        isReceiving = false;
        StatusText.Text = "Idle";
        StartStopButton.Content = "Start Receiving";
    }

    protected override void OnClosed(EventArgs e)
    {
        receiver?.Stop();
        base.OnClosed(e);
    }
}