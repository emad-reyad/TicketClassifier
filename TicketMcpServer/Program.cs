using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// MCP Server: بيعرّض أدوات التذاكر بلغة موحّدة (MCP)
// عشان أي Agent أو تطبيق متوافق يقدر يكتشفها ويستدعيها،
// بدل ما كل مشروع ينسخ نفس الكود.
//
// ملحوظة مهمة: التواصل هنا عبر stdio، يعني stdout محجوز
// لرسائل البروتوكول نفسها. عشان كده كل اللوجز بتروح stderr،
// وأي Console.WriteLine عادية هتبوّظ البروتوكول.
var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
