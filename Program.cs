var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5000");
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var app = builder.Build();

// COM プロガイド名は例示です。実際の ProgID をご確認ください。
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


// POST エンドポイント
app.MapPost("/yukari/tts", async ctx =>
{
    var form = await ctx.Request.ReadFormAsync();
    var text = string.IsNullOrEmpty(form["text"]) ? "エラー。テキストがありません。" : form["text"].ToString();

    Console.WriteLine($"TTSテキスト再生: {text}");

    tts.Text = text;
    tts.TextSelectionStart = 0;
    tts.TextSelectionLength = text.Length;
    tts.Play();

    ctx.Response.ContentType = "text/plain";
    await ctx.Response.WriteAsync("音声を再生しました。");
});

app.Run();
