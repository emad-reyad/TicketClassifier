using TicketClassifier.RAG;

namespace TicketClassifier.Evaluation;

public static class SimilarityDemo
{
    public static void Run()
    {
        // Toy vectors: the two coordinates are chosen manually for this lesson.
        float[] question = [1, 0.2f];
        var documents = new (string Title, float[] Vector)[]
        {
            ("استعادة كلمة المرور", [1, 0]),
            ("سياسة الاسترداد", [0, 1]),
            ("ساعات الدعم", [0.4f, 0.6f])
        };
        Console.WriteLine("ترتيب المستندات حسب تشابه جيب التمام (متجهات تعليمية):");
        foreach (var item in documents
            .Select(d => (d.Title, Score: VectorMath.CosineSimilarity(question, d.Vector)))
            .OrderByDescending(d => d.Score))
            Console.WriteLine($"{item.Score:F3}  {item.Title}");

        Check(VectorMath.CosineSimilarity([1, 0], [2, 0]), 1);
        Check(VectorMath.CosineSimilarity([1, 0], [0, 1]), 0);
        Check(VectorMath.CosineSimilarity([1, 0], [-1, 0]), -1);
        ExpectInvalid([0, 0], [1, 0]);
        ExpectInvalid([1], [1, 0]);
        ExpectInvalid([float.NaN], [1]);
        Console.WriteLine("PASS: 6 vector checks");
    }
    private static void Check(double actual, double expected)
    {
        if (Math.Abs(actual - expected) > 1e-9 || !double.IsFinite(actual))
            throw new Exception($"Expected {expected}, got {actual}");
    }
    private static void ExpectInvalid(float[] a, float[] b)
    {
        try { VectorMath.CosineSimilarity(a, b); }
        catch (ArgumentException) { return; }
        throw new Exception("Expected invalid vector to be rejected.");
    }
}
