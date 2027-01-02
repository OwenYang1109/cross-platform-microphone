using NAudio.Wave;
using System.Net;
using System.Net.Sockets;
using NAudio.CoreAudioApi;

namespace MicCore;

/// <summary>
/// Listens on a given UDP port for incoming audio and plays it
/// through a specified output device. Intended to output into a
/// virtual audio device (VB-CABLE) so other apps can pick up
/// the received audio as a real microphone input.
/// </summary>

public class AudioReceiver
{   
    private UdpClient? receiver;
    private WasapiOut? waveOut;
    private uint expectedSequenceNumber = 0;
    private bool isRunning = false;

    // Define Start method for DesktopReceiver.cs 
    // Starts listening on the given UDP port and plays
    // incoming audio through the given output device.
    // parameters are port number(5500) and name of 
    // output device(CABLE Input (VB-Audio Virtual Cable))
    public void Start(int port, string outputDeviceName)
    {
        // 1. Find the device (no side effects yet).
        var enumerator = new MMDeviceEnumerator();
        MMDevice? device = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
            .FirstOrDefault(d => d.FriendlyName == outputDeviceName);

        if (device == null)
        {
            throw new ArgumentException($"Device '{outputDeviceName}' not found.");
        }

        // 2. Claim the port (the step most likely to fail) before starting any audio.
        receiver = new UdpClient(port);

        // 3. Play into that exact device object, not an index number.
        var waveFormat = new WaveFormat(48000, 1);
        var buffer = new BufferedWaveProvider(waveFormat);
        waveOut = new WasapiOut(device, AudioClientShareMode.Shared, false, 100);
        waveOut.Init(buffer);
        waveOut.Play();

        isRunning = true;

        // Runs on a background thread so Start() doesn't block the caller
        // Loops until Stop() sets isRunning to false, receiving one UDP
        // packet at a time and feeding it straight into the playback buffer.
        Task.Run(() =>
        {
            while (isRunning)
            {
                // try catch block in case of exception in audioReceiver 
                // background loop(network drops, etc)
                try {
                    IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                    byte[] rawData = receiver.Receive(ref remoteEndPoint);
                    uint seqNum = BitConverter.ToUInt32(rawData, 0);

                    byte[] audioData = new byte[rawData.Length - 4];
                    Console.WriteLine($"Received {audioData.Length} bytes, seq {seqNum}");
                    Array.Copy(rawData, 4, audioData, 0, audioData.Length);

                    if(seqNum != expectedSequenceNumber) {
                        Console.WriteLine($"Packet loss detected — expected {expectedSequenceNumber}, got {seqNum}");
                    }
                    expectedSequenceNumber = seqNum + 1;
                    //Console.WriteLine($"Received {data.Length} bytes");
                    buffer.AddSamples(audioData, 0, audioData.Length);
                } catch(Exception ex) when(isRunning) {
                    Console.WriteLine($"Receive error: {ex.Message}");
                }
            }
        });
    }

    // Stops receiving and playback
    public void Stop()
    {
        isRunning = false;
        receiver?.Close();
        waveOut?.Stop();
        waveOut?.Dispose();
    }

    // Intended for Input and Output Device selection menu in UI.
    // Returns the friendly names of all active output devices Windows
    // currently sees (e.g. speakers, headphones, "CABLE Input"). Used to
    // populate a device picker in the UI, and to get an exact name to
    // pass into Start().
    public static List<string> GetOutputDevices() {
        var enumerator = new MMDeviceEnumerator();
        var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);
        return devices.Select(d => d.FriendlyName).ToList();
    }

    /// <summary>
    /// Returns the loudest sample in a block of 16-bit audio,
    /// from 0.0 (silence) to 1.0 (maximum). Used to detect
    /// packet loss by comparing the peak of the received audio
    /// to the expected peak.
    /// </summary>
    public static float CalculatePeak(byte[] buffer, int offset, int count) {
        int peak = 0;
        for (int i = offset; i + 1 < offset + count; i += 2) {
            int sample = Math.Abs((int)BitConverter.ToInt16(buffer, i));
            if (sample > peak) peak = sample;
        }
        return peak / 32768f;
    }
}