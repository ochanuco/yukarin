using System;
using System.IO;
using System.Text;
using AI.Talk.Editor.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. TTS エンジンをアプリ起動時に一度だけ初期化
var tts = new TtsControl();  // ⚠️ クラス名要確認
var hosts = tts.GetAvailableHostNames();  // ⚠️ メソッド名要確認
tts.Initialize(hosts[0]);
if (tts.Status == HostStatus.NotRunning)  // ⚠️ enum名要確認
{
    tts.StartHost();
}
tts.Connect();

// 2. POST /yukari/tts エンドポイントをマッピング
app.MapPost("/yukari/tts", async (HttpContext ctx) =>
{
    // リクエストボディからテキストを読み込む
    using var reader = new StreamReader(ctx.Request.Body, Encoding.UTF8);
    var text = await reader.ReadToEndAsync();

    // 一時ファイルへ WAV を出力
    var tempFile = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.wav");
    tts.Text = text;  // ⚠️ プロパティ名要確認
    tts.SaveAudioToFile(tempFile);  // ⚠️ メソッド名要確認

    // WAV バイナリ読み込み＆クリーンアップ
    var wavBytes = await File.ReadAllBytesAsync(tempFile);
    File.Delete(tempFile);

    // レスポンスを返却
    ctx.Response.ContentType = "audio/wav";
    await ctx.Response.Body.WriteAsync(wavBytes);
});

// 3. アプリ実行
app.Run();
