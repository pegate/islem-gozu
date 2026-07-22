using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Services;

public class FraudAnalysisService : IFraudAnalysisService
{
    private readonly ITransactionRepository _repository;
    private readonly IRuleEngine _ruleEngine;

    private const int LookbackDays = 30;

    public FraudAnalysisService(ITransactionRepository repository, IRuleEngine ruleEngine)
    {
        _repository = repository;
        _ruleEngine = ruleEngine;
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

                suspiciousList.Add(new SuspiciousTransactionDto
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
                });
            }
        }

        return suspiciousList;
    }
}