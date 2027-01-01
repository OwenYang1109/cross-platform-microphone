using MicCore;

var sender = new AudioSender();
string mic = AudioSender.GetInputDevices().First(d => !d.Contains("CABLE"));
Console.WriteLine($"Using mic: {mic}");
string targetIp = args.length > 0 ? args[0] : "127.0.0.1";
sender.Start(targetIp, 5500, mic);

Console.WriteLine("Sending mic audio. Press Enter to stop");
Console.ReadLine();

sender.Stop();