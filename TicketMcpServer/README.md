# TicketMcpServer

MCP Server صغير بيعرّض أدوات التذاكر بلغة موحّدة (Model Context Protocol)،
عشان أي Agent أو تطبيق متوافق يقدر يكتشف الأدوات ويستدعيها من غير نسخ كود.

## الأدوات المعروضة

| الأداة | النوع | الوصف |
|---|---|---|
| `GetTicketStatus(ticketId)` | Read-only | ترجع حالة التذكرة: مفتوحة ولا لا |

أداة الكتابة `CloseTicket` **مش** معروضة هنا عن قصد، لأنها بتغيّر بيانات
ولازم تفضل ورا موافقة إنسان (Human Approval) زي ما هو معمول في
`ApprovalAssistant` بالمشروع الرئيسي.

## التشغيل

من Visual Studio: افتح المشروع وشغّله (F5)، أو من التيرمينال:

```powershell
dotnet run --project TicketMcpServer
```

السيرفر بيشتغل عبر stdio وبيستنى عميل MCP يتصل بيه، فمش هيطبع حاجة
على الشاشة — ده طبيعي. اللوجز بتروح stderr لأن stdout محجوز لرسائل البروتوكول.

## التجربة

أسهل طريقة للتجربة هي MCP Inspector:

```powershell
npx @modelcontextprotocol/inspector dotnet run --project TicketMcpServer
```

من واجهة الـInspector: اتصل بالسيرفر، افتح تبويب Tools، هتلاقي
`GetTicketStatus`، جرّبها برقم 5001 (مفتوحة) وبرقم 9999 (مش مفتوحة).

## الخطوة الجاية

توصيل المشروع الرئيسي TicketClassifier بالسيرفر ده كـMCP Client،
والتأكد إن النموذج شايف الأداة وبيستدعيها بنفسه.
