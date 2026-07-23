using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Services;

public class FraudAnalysisService : IFraudAnalysisService
{
    private readonly ITransactionRepository _repository;
    private readonly IRuleEngine _ruleEngine;
    private readonly IFraudAiAnalyzer _aiAnalyzer;

    private const int LookbackDays = 30;

    public FraudAnalysisService(
        ITransactionRepository repository,
        IRuleEngine ruleEngine,
        IFraudAiAnalyzer aiAnalyzer)
    {
        _repository = repository;
        _ruleEngine = ruleEngine;
        _aiAnalyzer = aiAnalyzer;
    }

    public async Task<List<SuspiciousTransactionDto>> AnalyzeAllAsync()
    {
        var fromDate = DateTime.Now.AddDays(-LookbackDays);
        var recentTransactions = await _repository.GetSinceAsync(fromDate);
        var suspiciousList = new List<SuspiciousTransactionDto>();

        foreach (var cardGroup in recentTransactions.GroupBy(t => t.CardNumber))
        {
            foreach (var transaction in cardGroup)
            {
                var triggered = _ruleEngine.Evaluate(transaction, cardGroup).ToList();

                var combinedScore = FraudDecisionPolicy.CombineScores(triggered);
                var decision = FraudDecisionPolicy.Decide(combinedScore);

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
                if (decision == FraudDecision.Review)
                {
                    dto.AiVerdict = await _aiAnalyzer.AnalyzeAsync(dto);
                }

                suspiciousList.Add(dto);
            }
        }

        return suspiciousList;
    }
}