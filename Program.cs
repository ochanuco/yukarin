using ModelContextProtocol.Server;
using System.ComponentModel;


public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Logging.AddConsole(consoleLogOptions =>
        {
            consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
        });

        builder.Services
            .AddMcpServer()
            .WithHttpTransport()
            .WithToolsFromAssembly();
        var app = builder.Build();
        app.MapMcp();
        await app.RunAsync("http://0.0.0.0:5000");
    }
}

[McpServerToolType]
public static class YukariTtsTool
{
    // このツールは、Yukari TTS を使用して音声合成を行います。
    // ツールの実装は、Program.cs に記述されています。
    // COM プロガイド名は例示です。実際の ProgID をご確認ください。
    [McpServerTool, Description("Yukari TTS を使用して音声合成を行います。")]
    public static void Echo(string message)
    {
        // このメソッドは、MCP サーバーから呼び出されるツールのエントリポイントです。
        // Yukari TTS の音声合成を行うためのロジックをここに記述します。
        var progId = "AI.Talk.Editor.Api.TtsControl";
        var comType = Type.GetTypeFromProgID(progId)
                    ?? throw new InvalidOperationException($"COM コンポーネント {progId} が見つかりません。");
        dynamic tts = Activator.CreateInstance(comType)
                    ?? throw new InvalidOperationException($"COM コンポーネント {progId} のインスタンスを作成できません。");

        tts.Initialize(tts.GetAvailableHostNames()[0]);
        if (tts.Status == 0) // 0 は正常な状態を示すと仮定
            tts.StartHost();
        tts.Connect();

        Console.WriteLine($"現在の音声: {tts.CurrentVoicePresetName}");

        tts.Text = message;
        tts.TextSelectionStart = 0;
        tts.TextSelectionLength = message.Length;
        tts.Play();
        Console.WriteLine($"TTSテキスト再生: {message}");
    }
}
