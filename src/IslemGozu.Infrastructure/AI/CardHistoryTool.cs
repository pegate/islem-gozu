using IslemGozu.Application.Interfaces;
using Microsoft.Extensions.AI;

namespace IslemGozu.Infrastructure.Ai;

// AI'in cagirabilecegi "get_card_history" aracini uretir.
// Arac, degerlendirilen kartin gecmisini veritabanindan cekip AI'a metin olarak verir.
public static class CardHistoryTool
{
    public static AIFunction Create(ITransactionRepository repository, string cardNumber)
    {
        // Kart numarasi closure ile sabitli; AI baska bir kartin verisini isteyemez.
        return AIFunctionFactory.Create(
            async () =>
            {
                var history = await repository.GetByCardAsync(cardNumber);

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
    }
}