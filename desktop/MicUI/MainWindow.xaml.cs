using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;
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
            SetStatus("Please choose an output device", Brushes.IndianRed);
            return;
        }

        try
        {
            receiver = new AudioReceiver();
            receiver.Start(5500, device);
            DeviceComboBox.IsEnabled = false;
            isReceiving = true;
            // "Listening", not "Receiving": AudioReceiver can't tell us yet if audio is arriving
            SetStatus("Listening on port 5500", Brushes.MediumSeaGreen);
            StartStopButton.Content = "Stop Receiving";
        }
        catch (Exception ex)
        {
            // Start() may have claimed the port before failing, so release it for the next try
            receiver?.Stop();
            receiver = null;
            SetStatus($"Error: {ex.Message}", Brushes.IndianRed);
        }
    }

    private void StopReceiving()
    {
        receiver?.Stop();
        receiver = null;
        DeviceComboBox.IsEnabled = true;
        isReceiving = false;
        SetStatus("Idle", Brushes.Gray);
        StartStopButton.Content = "Start Receiving";
    }

    private void SetStatus(string text, Brush color)
    {
        StatusText.Text = text;
        StatusDot.Fill = color;
        // lets screen readers announce the new status
        UIElementAutomationPeer.CreatePeerForElement(StatusText).RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    protected override void OnClosed(EventArgs e)
    {
        receiver?.Stop();
        base.OnClosed(e);
    }

    // refresh on open, so devices plugged in after launch show up
    private void DeviceComboBox_DropDownOpened(object? sender, EventArgs e) => LoadDevices();

    private void LoadDevices() {
        var previous = DeviceComboBox.SelectedItem as string;
        var devices = AudioReceiver.GetOutputDevices();
        var cable = devices.FirstOrDefault(d => d.Contains("CABLE Input"));
        DeviceComboBox.ItemsSource = devices;

        // keep the user's choice, otherwise pre select CABLE Input so it works out of the box
        DeviceComboBox.SelectedItem = devices.Contains(previous!) ? previous : cable;
        CableHint.Visibility = cable == null ? Visibility.Visible : Visibility.Collapsed;
    }
}
