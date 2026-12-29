using Microsoft.Extensions.AI;

// مساعد RAG: يبحث الأول، وبعدين يجاوب من نتائج البحث بس.
// القاعدة الذهبية: لو الإجابة مش في المستندات، يقول مش عارف
// بدل ما يخترع. وبيذكر مصدر كل معلومة.
public sealed class RagAssistant(
    IChatClient chat,
    IEmbeddingGenerator<string, Embedding<float>> embeddings)
{
    private readonly KnowledgeBase _kb = new(embeddings);

    public async Task AskAsync(string question)
    {
        var results = await _kb.SearchAsync(question, topK: 2);

        Console.WriteLine("المستندات اللي اتجابت:");
        foreach (var (doc, score) in results)
            Console.WriteLine($"  [{score:F3}] {doc.Title}");

        var context = string.Join("\n\n",
            results.Select(r => $"[{r.Doc.Title}]\n{r.Doc.Text}"));

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a support assistant. Answer ONLY from the provided " +
                "documents. If the answer is not in the documents, say you " +
                "don't know. Mention the document title you used. " +
                "Answer in the user's language."),
            new(ChatRole.User,
                $"Documents:\n{context}\n\nQuestion: {question}")
        };

        var response = await chat.GetResponseAsync(messages,
            new ChatOptions { Temperature = 0.1f });

        Console.WriteLine(response.Text);
    }
}
