using MicCore;

namespace MicCore.Tests;

public class AudioReceiverTests {
    [Fact]
    public void Start_WithInvalidDeviceName_ThrowsArgumentException() {
        var receiver = new AudioReceiver();

        Assert.Throws<ArgumentException>(() => {
            receiver.Start(5500, "This Device Does Not Exist");
        });
    }
    [Fact]
    public void GetOutputDevices_ReturnsNonEmptyList() {
        var devices = AudioReceiver.GetOutputDevices();
        Assert.NotEmpty(devices);
    }
    [Fact]
    public void CalculatePeak_Silence_ReturnsZero()
    {
        byte[] silence = new byte[1920];
        Assert.Equal(0f, AudioReceiver.CalculatePeak(silence, 0, silence.Length));
    }

    [Fact]
    public void CalculatePeak_HalfScaleSample_ReturnsHalf()
    {
        // 16384 = 0x4000, stored little-endian as bytes 0x00, 0x40
        byte[] buffer = { 0x00, 0x40 };
        Assert.Equal(0.5f, AudioReceiver.CalculatePeak(buffer, 0, 2));
    }

    [Fact]
    public void CalculatePeak_LoudNegativeSample_ReturnsOne()
    {
        // -32768 = 0x8000, stored as bytes 0x00, 0x80
        byte[] buffer = { 0x00, 0x80 };
        Assert.Equal(1f, AudioReceiver.CalculatePeak(buffer, 0, 2));
    }

    [Fact]
    public void CalculatePeak_SkipsHeaderBytes()
    {
        // 4 loud "header" bytes, then one silent sample
        byte[] packet = { 0xFF, 0xFF, 0xFF, 0x7F, 0x00, 0x00 };
        Assert.Equal(0f, AudioReceiver.CalculatePeak(packet, 4, 2));
    }
}