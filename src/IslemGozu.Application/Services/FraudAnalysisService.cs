using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;

namespace IslemGozu.Application.Services;

public class FraudAnalysisService : IFraudAnalysisService
{
    private readonly ITransactionRepository _repository;
    private readonly IRuleEngine _ruleEngine;

    public FraudAnalysisService(ITransactionRepository repository, IRuleEngine ruleEngine)
    {
        _repository = repository;
        _ruleEngine = ruleEngine;
    }

    public async Task<List<SuspiciousTransactionDto>> AnalyzeAllAsync()
    {
        var allTransactions = await _repository.GetAllAsync();
        var suspiciousList = new List<SuspiciousTransactionDto>();

        foreach (var cardGroup in allTransactions.GroupBy(t => t.CardNumber))
        {
            foreach (var transaction in cardGroup)
            {
                var triggered = _ruleEngine.Evaluate(transaction, cardGroup).ToList();

                if (triggered.Count > 0)
                {
                    suspiciousList.Add(new SuspiciousTransactionDto
                    {
                        TransactionId = transaction.Id,
                        CardNumber = transaction.CardNumber,
                        Amount = transaction.Amount,
                        Country = transaction.Country,
                        MerchantName = transaction.MerchantName,
                        TransactionDate = transaction.TransactionDate,
                        TriggeredRules = triggered
                    });
                }
            }
        }

        return suspiciousList;
    }
}