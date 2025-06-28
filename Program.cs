using System;
using System.IO;
using System.Text;
using AI.Talk.Editor.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
var app = builder.Build();

// COM プロガイド名は例示です。実際の ProgID をご確認ください。
var progId = "AI.Talk.Editor.Api.TtsControl";
var comType = Type.GetTypeFromProgID(progId)
              ?? throw new InvalidOperationException($"COM コンポーネント {progId} が見つかりません。");
dynamic tts = Activator.CreateInstance(comType)
              ?? throw new InvalidOperationException($"COM コンポーネント {progId} のインスタンスを作成できません。");

// Initialize / StartHost / Connect を COM メソッドで呼び出し
tts.Initialize(tts.GetAvailableHostNames()[0]);
if (tts.Status == 0) // 0 は正常な状態を示すと仮定
    tts.StartHost();
tts.Connect();

// 現在の音声名をコンソールに出力
Console.WriteLine($"現在の音声: {tts.CurrentVoicePresetName}");


// POST /yukari/tts エンドポイント
app.MapPost("/yukari/tts", async ctx =>
{
    using var reader = new StreamReader(ctx.Request.Body, Encoding.UTF8);
    var text = await reader.ReadToEndAsync();

    Console.WriteLine($"TTSテキスト再生: {text}");


    // テキストを設定し、即座に読み上げ
    tts.Text = text;
    tts.TextSelectionStart = 0;
    tts.TextSelectionLength = text.Length;
    tts.Play(); // COM API の Play メソッドで音声再生

    ctx.Response.ContentType = "text/plain";
    await ctx.Response.WriteAsync("音声を再生しました。");
});

app.Run();
