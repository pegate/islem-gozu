using System.Text.Json;
using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using Microsoft.Extensions.AI;

namespace IslemGozu.Infrastructure.Ai;

public sealed class NvidiaFraudAiAnalyzer : IFraudAiAnalyzer
{
    private readonly IChatClient _chatClient;

    private const int TimeoutSeconds = 20;
    private const double NeutralScore = 0.5;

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
            - Elinde olmayan bilgiyi UYDURMA. Sana verilen verilere dayan.
            - Cevabını SADECE aşağıdaki JSON formatında ver, başka hiçbir şey yazma:

            {
              "riskScore": <0.0 ile 1.0 arası ondalık sayı>,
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
            - Kural motoru risk puanı (0.0-1.0): {transaction.RiskScore}
            - Tetiklenen kurallar: {triggeredRules}

            Bu işlemi değerlendir.
            """;

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userPrompt)
        };

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(TimeoutSeconds));

            var response = await _chatClient.GetResponseAsync(
                messages,
                cancellationToken: timeoutCts.Token);

            return ParseVerdict(response.Text);
        }
        catch (OperationCanceledException)
        {
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                "AI zaman asimina ugradi, degerlendirme yapilamadi.");
        }
        catch (Exception ex)
        {
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                $"AI servisine ulasilamadi ({ex.GetType().Name}).");
        }
    }

    private static FraudAiVerdict ParseVerdict(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                "AI bos cevap dondu.");

        // Model bazen JSON'u ```json ... ``` icine sarar, temizleyelim
        var json = raw.Trim();
        var start = json.IndexOf('{');
        var end = json.LastIndexOf('}');
        if (start >= 0 && end > start)
            json = json[start..(end + 1)];

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var score = root.TryGetProperty("riskScore", out var s) ? s.GetDouble() : NeutralScore;
            var recText = root.TryGetProperty("recommendation", out var r) ? r.GetString() : "Uncertain";
            var reasoning = root.TryGetProperty("reasoning", out var re) ? re.GetString() : "";

            // AI 1.0'dan buyuk ya da negatif deger dondurebilir, guvenli araliga cek
            score = Math.Clamp(score, 0.0, 1.0);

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
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                "AI cevabi cozumlenemedi.");
        }
    }
}