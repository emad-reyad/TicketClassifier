using Microsoft.Extensions.AI;

// قاعدة المعرفة: مستندات صغيرة + تحويل كل مستند لمتجه أرقام (embedding)
// بيمثل معناه. البحث بيقارن معنى السؤال بمعنى كل مستند،
// مش بيطابق كلمات. عشان كده "نسيت الباسورد" بتلاقي مستند
// "استعادة كلمة المرور" رغم إن الكلمات مختلفة.
public sealed class KnowledgeBase(IEmbeddingGenerator<string, Embedding<float>> embeddings)
{
    public sealed record Document(string Title, string Text);

    private static readonly Document[] Documents =
    [
        new("استعادة كلمة المرور",
            "لاستعادة كلمة المرور اضغط على رابط نسيت كلمة المرور في صفحة تسجيل الدخول، " +
            "وهيوصلك بريد إلكتروني فيه رابط صالح لمدة 30 دقيقة لإنشاء كلمة مرور جديدة."),
        new("سياسة الاسترداد",
            "يمكن استرداد قيمة الاشتراك خلال 14 يوم من تاريخ الشراء إذا لم يتم استخدام الخدمة، " +
            "ويتم رد المبلغ لنفس وسيلة الدفع خلال 5 إلى 10 أيام عمل."),
        new("حدود الخطة المجانية",
            "الخطة المجانية تسمح بـ 100 طلب شهريًا ومستخدم واحد فقط. " +
            "الخطة الاحترافية تسمح بـ 10000 طلب شهريًا و5 مستخدمين."),
        new("ساعات الدعم",
            "فريق الدعم متاح من الأحد إلى الخميس من 9 صباحًا إلى 5 مساءً بتوقيت دبي. " +
            "التذاكر الحرجة يتم الرد عليها خلال ساعة واحدة في أي وقت."),
    ];

    private List<(Document Doc, ReadOnlyMemory<float> Vector)>? _index;

    private async Task EnsureIndexAsync()
    {
        if (_index is not null) return;

        var vectors = await embeddings.GenerateAsync(
            Documents.Select(d => d.Text).ToList());

        _index = Documents
            .Zip(vectors, (doc, v) => (doc, v.Vector))
            .ToList();
    }

    public async Task<List<(Document Doc, double Score)>> SearchAsync(
        string question, int topK = 2)
    {
        await EnsureIndexAsync();

        var queryVector = (await embeddings.GenerateAsync([question]))[0].Vector;

        return _index!
            .Select(x => (x.Doc, Score: CosineSimilarity(queryVector.Span, x.Vector.Span)))
            .OrderByDescending(x => x.Score)
            .Take(topK)
            .ToList();
    }

    // تشابه جيب التمام: رقم من -1 إلى 1، كل ما قرب من 1 كان المعنى أقرب
    private static double CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        double dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
