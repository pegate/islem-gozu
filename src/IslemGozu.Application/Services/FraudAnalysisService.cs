using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Services;

public class FraudAnalysisService : IFraudAnalysisService
{
    private readonly ITransactionRepository _repository;
    private readonly IAiVerdictRepository _verdictRepository;
    private readonly IRuleEngine _ruleEngine;
    private readonly IFraudAiAnalyzer _aiAnalyzer;

    private const int LookbackDays = 30;

    public FraudAnalysisService(
        ITransactionRepository repository,
        IAiVerdictRepository verdictRepository,
        IRuleEngine ruleEngine,
        IFraudAiAnalyzer aiAnalyzer)
    {
        _repository = repository;
        _verdictRepository = verdictRepository;
        _ruleEngine = ruleEngine;
        _aiAnalyzer = aiAnalyzer;
    }

    public async Task<List<SuspiciousTransactionDto>> AnalyzeAllAsync(bool skipAi = false)
    {
        var fromDate = DateTime.Now.AddDays(-LookbackDays);
        var recentTransactions = await _repository.GetSinceAsync(fromDate); // ***
        var suspiciousList = new List<SuspiciousTransactionDto>();

        foreach (var cardGroup in recentTransactions.GroupBy(t => t.CardNumber))
        {
            foreach (var transaction in cardGroup)
            {
                var triggered = _ruleEngine.Evaluate(transaction, cardGroup).ToList(); // ***
                var combinedScore = FraudDecisionPolicy.CombineScores(triggered); 
                var decision = FraudDecisionPolicy.Decide(combinedScore); // ***

                // Karar "Approve" ise (risk düşük) listeye ekleme, sadece riskli olanları raporla
                if (decision == FraudDecision.Approve)
                {
                    continue;
                }

                var dto = new SuspiciousTransactionDto
                {
                    TransactionId = transaction.Id,
                    CardNumber = transaction.CardNumber,
                    Amount = transaction.Amount,
                    Country = transaction.Country,
                    MerchantName = transaction.MerchantName,
                    TransactionDate = transaction.TransactionDate,
                    RiskScore = combinedScore,
                    Decision = decision,
                    TriggeredRules = triggered
                };

                // Sadece Review (gri alan) olanları AI'a sor. Reject zaten kesin.
                if (decision == FraudDecision.Review && !skipAi)
                {
                    dto.AiVerdict = await GetOrCreateVerdictAsync(dto); //***
                }

                suspiciousList.Add(dto);
            }
        }

        return suspiciousList;
    }

    // Tek bir islemi kaydeder ve aninda degerlendirir (gercek zamanli kontrol)
    public async Task<SuspiciousTransactionDto> AnalyzeTransactionAsync(Transaction transaction)
    {
        // Once kaydet ki islem kendi gecmisinin parcasi olsun
        await _repository.AddAsync(transaction);

        var cardHistory = await _repository.GetByCardAsync(transaction.CardNumber);

        var triggered = _ruleEngine.Evaluate(transaction, cardHistory).ToList();
        var combinedScore = FraudDecisionPolicy.CombineScores(triggered);
        var decision = FraudDecisionPolicy.Decide(combinedScore);

        var dto = new SuspiciousTransactionDto
        {
            TransactionId = transaction.Id,
            CardNumber = transaction.CardNumber,
            Amount = transaction.Amount,
            Country = transaction.Country,
            MerchantName = transaction.MerchantName,
            TransactionDate = transaction.TransactionDate,
            RiskScore = combinedScore,
            Decision = decision,
            TriggeredRules = triggered
        };

        if (decision == FraudDecision.Review)
        {
            dto.AiVerdict = await GetOrCreateVerdictAsync(dto);
        }

        return dto;
    }

    // Kayitli AI gorusu varsa onu kullanir, yoksa AI'a sorup kaydeder.
    // Amac: ayni islem icin tekrar tekrar AI cagirmamak (maliyet + kota).
    private async Task<FraudAiVerdict> GetOrCreateVerdictAsync(SuspiciousTransactionDto dto)
    {
        var stored = await _verdictRepository.GetByTransactionIdAsync(dto.TransactionId);

        if (stored is not null)
        {
            // Kayıt varsa onu kullan — AI'a HİÇ gitme
            Enum.TryParse<FraudAiRecommendation>(stored.Recommendation, out var rec);
            return new FraudAiVerdict(stored.RiskScore, rec, stored.Reasoning);
        }
        // Kayıt yoksa AI'a sor
        var verdict = await _aiAnalyzer.AnalyzeAsync(dto);

        // Basarisiz cagriyi kaydetmeyelim ki gecici bir hatayi kalici hale getirmeyelim
        if (verdict.Succeeded)
        {
            await _verdictRepository.SaveAsync(new TransactionAiVerdict
            {
                TransactionId = dto.TransactionId,
                RiskScore = verdict.RiskScore,
                Recommendation = verdict.Recommendation.ToString(),
                Reasoning = verdict.Reasoning,
                EvaluatedAt = DateTime.Now
            });
        }

        return verdict;
    }
}