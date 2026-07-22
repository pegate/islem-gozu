namespace IslemGozu.Domain.Entities;

public enum FraudDecision
{
    Approve,   // düşük risk - otomatik onay
    Review,    // gri alan - incelenmeli (AI buraya gelecek)
    Reject     // yüksek risk - otomatik red
}