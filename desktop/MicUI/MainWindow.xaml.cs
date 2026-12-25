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
        LoadDevices();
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
        string? device = DeviceComboBox.SelectedItem as string;

        if (device == null) {
            StatusText.Text = "Please choose an output device";
            return;
        }

        try
        {
            receiver = new AudioReceiver();
            receiver.Start(5500, device);
            DeviceComboBox.IsEnabled = false;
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
        DeviceComboBox.IsEnabled = true;
        isReceiving = false;
        StatusText.Text = "Idle";
        StartStopButton.Content = "Start Receiving";
    }

    protected override void OnClosed(EventArgs e)
    {
        receiver?.Stop();
        base.OnClosed(e);
    }

    private void LoadDevices() {
        var devices = AudioReceiver.GetOutputDevices();
        DeviceComboBox.ItemsSource = devices;

        // pre select CABLE Input if it exists, so it works out of the box
        DeviceComboBox.SelectedItem = devices.FirstOrDefault(d => d.Contains("CABLE Input"));
    }
}