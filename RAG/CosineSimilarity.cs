namespace TicketClassifier.RAG;

public static class VectorMath
{
    // A zero vector has no direction, so it cannot be ranked by cosine.
    public static double CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        if (a.Length == 0 || a.Length != b.Length)
            throw new ArgumentException("Vectors must have the same nonzero length.");

        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            double x = a[i], y = b[i];
            dot += x * y;
            normA += x * x;
            normB += y * y;
        }
        if (!double.IsFinite(dot) || !double.IsFinite(normA) || !double.IsFinite(normB)
            || normA == 0 || normB == 0)
            throw new ArgumentException("Vectors must contain finite values and have nonzero length.");
        return Math.Clamp(dot / (Math.Sqrt(normA) * Math.Sqrt(normB)), -1, 1);
    }
}
