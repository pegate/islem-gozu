using System.Text.Json;
using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using Microsoft.Extensions.AI;

namespace IslemGozu.Infrastructure.Ai;

public sealed class NvidiaFraudAiAnalyzer : IFraudAiAnalyzer
{
    private readonly IChatClient _chatClient;

    public NvidiaFraudAiAnalyzer(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<FraudAiVerdict> AnalyzeAsync(
        SuspiciousTransactionDto transaction,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt =
            """
            Sen bir banka fraud (dolandırıcılık) analistisin.
            Sana kural motorunun "Review" (incelenmeli) olarak işaretlediği bir işlem verilecek.
            Görevin bu işlemi değerlendirip yapılandırılmış bir karar dönmek.

            ÖNEMLİ KURALLAR:
            - Şüphelenmekte cömert ol, aklamakta cimri ol. Emin değilsen "Uncertain" de.
            - Bir işlemi asla kesin "temiz" ilan etmek için baskı hissetme; şüphen varsa bunu belirt.
            - Elinde olmayan bilgiyi UYDURMA. Sadana verilen verilere dayan.
            - Cevabını SADECE aşağıdaki JSON formatında ver, başka hiçbir şey yazma:

            {
              "riskScore": <0-100 arası tam sayı>,
              "recommendation": "<Approve | Reject | Uncertain>",
              "reasoning": "<kısa Türkçe gerekçe>"
            }
            """;

        var triggeredRules = transaction.TriggeredRules.Count > 0
            ? string.Join(" | ", transaction.TriggeredRules.Select(r => r.Reason))
            : "yok";

        var userPrompt =
            $"""
            İşlem bilgileri:
            - Tutar: {transaction.Amount}
            - Ülke: {transaction.Country}
            - Merchant: {transaction.MerchantName}
            - Tarih: {transaction.TransactionDate:u}
            - Kural motoru risk puanı: {transaction.RiskScore}
            - Tetiklenen kurallar: {triggeredRules}

            Bu işlemi değerlendir.
            """;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userPrompt)
        };

        var response = await _chatClient.GetResponseAsync(
            messages,
            cancellationToken: cancellationToken);

        return ParseVerdict(response.Text);
    }

    private static FraudAiVerdict ParseVerdict(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new FraudAiVerdict(50, FraudAiRecommendation.Uncertain, "AI boş cevap döndü.");

        // Model bazen JSON'u ```json ... ``` içine sarar, temizleyelim
        var json = raw.Trim();
        var start = json.IndexOf('{');
        var end = json.LastIndexOf('}');
        if (start >= 0 && end > start)
            json = json[start..(end + 1)];

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var score = root.TryGetProperty("riskScore", out var s) ? s.GetInt32() : 50;
            var recText = root.TryGetProperty("recommendation", out var r) ? r.GetString() : "Uncertain";
            var reasoning = root.TryGetProperty("reasoning", out var re) ? re.GetString() : "";

            var recommendation = recText switch
            {
                "Approve" => FraudAiRecommendation.Approve,
                "Reject" => FraudAiRecommendation.Reject,
                _ => FraudAiRecommendation.Uncertain
            };

            return new FraudAiVerdict(score, recommendation, reasoning ?? "");
        }
        catch
        {
            return new FraudAiVerdict(50, FraudAiRecommendation.Uncertain,
                "AI cevabı çözümlenemedi: " + raw);
        }
    }
}