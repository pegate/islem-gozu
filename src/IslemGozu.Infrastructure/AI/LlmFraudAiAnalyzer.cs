using System.Text.Json;
using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using Microsoft.Extensions.AI;

namespace IslemGozu.Infrastructure.Ai;

public sealed class LlmFraudAiAnalyzer : IFraudAiAnalyzer
{
    private readonly IChatClient _chatClient;
    private readonly ITransactionRepository _repository;

    private const int TimeoutSeconds = 60;
    private const double NeutralScore = 0.5;

    public LlmFraudAiAnalyzer(
        IChatClient chatClient,
        ITransactionRepository repository)
    {
        _chatClient = chatClient;
        _repository = repository;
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

            ELİNDEKİ ARAÇ:
            - get_card_history: Bu kartın son işlemlerini getirir. Kararını verirken kartın
              normal harcama alışkanlığını görmen faydalıysa bu aracı çağır. Zorunlu değil;
              ihtiyaç duyduğuna karar verirsen kullan.

            ÖNEMLİ KURALLAR:
            - Şüphelenmekte cömert ol, aklamakta cimri ol. Emin değilsen "Uncertain" de.
            - Bir işlemi asla kesin "temiz" ilan etmek için baskı hissetme; şüphen varsa bunu belirt.
            - Elinde olmayan bilgiyi UYDURMA. Sana verilen verilere ve araçtan aldığın veriye dayan.
            - Geçmişe baktıysan, gerekçende bundan bahset.
            - Gerekçen verdiğin skorla tutarlı olsun. Yüksek skor verdiysen gerekçende işlemi
              güvenilir ilan etme.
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

        // AI'in cagirabilecegi arac. Kart numarasi disaridan gelmiyor; bu islemin
        // kartina kilitli (closure). Boylece AI baska bir kartin verisini isteyemez.
        var cardNumber = transaction.CardNumber;

        var getCardHistory = AIFunctionFactory.Create(
            async () =>
            {
                var history = await _repository.GetByCardAsync(cardNumber);

                if (history.Count == 0)
                {
                    return "Bu kart icin gecmis islem bulunamadi.";
                }

                var lines = history.Select(t =>
                    $"{t.TransactionDate:yyyy-MM-dd HH:mm} | {t.Amount:F2} {t.Currency} | {t.Country} | {t.MerchantName}");

                return string.Join("\n", lines);
            },
            name: "get_card_history",
            description: "Degerlendirilen kartin son islemlerini getirir: tarih, tutar, para birimi, ulke ve uye is yeri. Kartin normal harcama aliskanligini anlamak icin kullan.");

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, userPrompt)
        };

        var options = new ChatOptions
        {
            Tools = [getCardHistory],
            Temperature = 0.1f
        };

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(TimeoutSeconds));

            var response = await _chatClient.GetResponseAsync(
                messages,
                options,
                cancellationToken: timeoutCts.Token);

            return ParseVerdict(response.Text);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(">>> AI TIMEOUT");
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                "AI zaman asimina ugradi, degerlendirme yapilamadi.", false);
        }
        catch (Exception ex)
        {
            Console.WriteLine($">>> AI HATA: {ex.GetType().Name} — {ex.Message}");
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                $"AI servisine ulasilamadi ({ex.GetType().Name}).", false);
        }
    }

    private static FraudAiVerdict ParseVerdict(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new FraudAiVerdict(NeutralScore, FraudAiRecommendation.Uncertain,
                "AI bos cevap dondu.");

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