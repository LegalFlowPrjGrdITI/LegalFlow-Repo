//using Qdrant.Client;
//using Qdrant.Client.Grpc;

//namespace QdrantSetup;

//public static class DocumentIngestion
//{
//    /// <summary>
//    /// تقسيم نص طويل لأجزاء (chunks) بحجم معين مع overlap
//    /// عشان مانقطعش الجملة/الفكرة نص نص بين chunk وتاني
//    /// </summary>
//    public static List<string> ChunkText(string text, int chunkSizeChars = 1500, int overlapChars = 200)
//    {
//        var chunks = new List<string>();
//        if (string.IsNullOrWhiteSpace(text)) return chunks;

//        int start = 0;
//        while (start < text.Length)
//        {
//            int length = Math.Min(chunkSizeChars, text.Length - start);
//            chunks.Add(text.Substring(start, length));

//            if (start + length >= text.Length) break;
//            start += chunkSizeChars - overlapChars; // overlap عشان السياق ميضيعش عند حدود الـ chunk
//        }

//        return chunks;
//    }

//    /// <summary>
//    /// دالة placeholder لتوليد الـ embedding - غيّرها بالـ provider الفعلي اللي هتستخدمه
//    /// (OpenAI, Cohere, أو موديل multilingual-e5 محلي)
//    /// </summary>
//    public static async Task<float[]> GetEmbeddingAsync(string text)
//    {
//        // مثال لو هتستخدم OpenAI:
//        // var response = await openAiClient.GetEmbeddingsAsync("text-embedding-3-small", text);
//        // return response.Data[0].Embedding.ToArray();

//        throw new NotImplementedException("وصّل الدالة دي بالـ embedding provider اللي عندك");
//    }

//    /// <summary>
//    /// المسار الكامل: ياخد ملف نص كامل، يقسمه، يولد embedding لكل جزء،
//    /// ويرفعهم كلهم لنفس الـ collection المشتركة مع الـ metadata الصح
//    /// </summary>
//    public static async Task IngestDocumentAsync(
//        QdrantClient client,
//        string collectionName,      // "private_laws" أو "lawyer_knowledge"
//        string docId,
//        string fullText,
//        string lawyerId,
//        string? caseId = null,
//        string? clientId = null,
//        string visibility = "internal_only",
//        string docType = "contract")
//    {
//        var chunks = ChunkText(fullText);
//        var points = new List<PointStruct>();

//        for (int i = 0; i < chunks.Count; i++)
//        {
//            float[] vector = await GetEmbeddingAsync(chunks[i]);

//            var point = new PointStruct
//            {
//                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
//                Vectors = vector
//            };

//            // الـ payload بتاع كل chunk - هنا بيحصل الفصل بين المحامين
//            point.Payload.Add("doc_id", docId);
//            point.Payload.Add("lawyer_id", lawyerId);
//            point.Payload.Add("visibility", visibility);
//            point.Payload.Add("doc_type", docType);
//            point.Payload.Add("chunk_index", i);
//            point.Payload.Add("chunk_text", chunks[i]); // نص الـ chunk نفسه، مفيد وقت العرض للمستخدم
//            point.Payload.Add("uploaded_at", DateTime.UtcNow.ToString("o"));

//            if (caseId is not null) point.Payload.Add("case_id", caseId);
//            if (clientId is not null) point.Payload.Add("client_id", clientId);

//            points.Add(point);
//        }

//        // رفع كل الـ points دفعة واحدة (batch) بدل ما تعمل call لكل chunk لوحده
//        await client.UpsertAsync(collectionName, points);

//        Console.WriteLine($"تم رفع {points.Count} chunk لملف '{docId}' في '{collectionName}'.");
//    }
//}