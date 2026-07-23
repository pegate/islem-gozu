using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IslemGozu.Infrastructure.Data;

public class TransactionSeeder : ITransactionSeeder
{
    private readonly AppDbContext _context;

    public TransactionSeeder(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SeedAsync()
    {
        // Tabloda zaten veri varsa tekrar doldurma
        if (await _context.Transactions.AnyAsync())
        {
            return 0;
        }

        var transactions = new List<Transaction>();
        var baseDate = new DateTime(2026, 7, 10, 10, 0, 0);

        // KART 1 - TEMIZ: Istanbul'da normal harcamalar
        var card1 = "4111111111111111";
        transactions.Add(NewTx(card1, 150.00m, "TRY", "TR", "Migros", baseDate));
        transactions.Add(NewTx(card1, 320.50m, "TRY", "TR", "Teknosa", baseDate.AddHours(5)));
        transactions.Add(NewTx(card1, 89.90m, "TRY", "TR", "Starbucks", baseDate.AddDays(1)));
        transactions.Add(NewTx(card1, 245.00m, "TRY", "TR", "Decathlon", baseDate.AddDays(2)));

        // KART 2 - ULKE ATLAMA: 3 dakikada TR -> DE
        var card2 = "4222222222222222";
        transactions.Add(NewTx(card2, 180.00m, "TRY", "TR", "Sok Market", baseDate.AddDays(-1)));
        transactions.Add(NewTx(card2, 250.00m, "TRY", "TR", "Beymen", baseDate.AddHours(4)));
        transactions.Add(NewTx(card2, 800.00m, "EUR", "DE", "Berlin Electronics", baseDate.AddHours(4).AddMinutes(3)));

        // KART 3 - PES PESE DENEME: 5 dakikada 6 islem
        var card3 = "4333333333333333";
        var burst = baseDate.AddHours(8);
        transactions.Add(NewTx(card3, 50.00m, "TRY", "TR", "Online Shop A", burst));
        transactions.Add(NewTx(card3, 75.00m, "TRY", "TR", "Online Shop B", burst.AddMinutes(1)));
        transactions.Add(NewTx(card3, 120.00m, "TRY", "TR", "Online Shop C", burst.AddMinutes(2)));
        transactions.Add(NewTx(card3, 95.00m, "TRY", "TR", "Online Shop D", burst.AddMinutes(3)));
        transactions.Add(NewTx(card3, 200.00m, "TRY", "TR", "Online Shop E", burst.AddMinutes(4)));
        transactions.Add(NewTx(card3, 310.00m, "TRY", "TR", "Online Shop F", burst.AddMinutes(5)));

        // KART 4 - ANORMAL TUTAR: ortalama ~200 iken 18000
        var card4 = "4444444444444444";
        transactions.Add(NewTx(card4, 120.00m, "TRY", "TR", "BIM", baseDate.AddDays(-5)));
        transactions.Add(NewTx(card4, 250.00m, "TRY", "TR", "Watsons", baseDate.AddDays(-4)));
        transactions.Add(NewTx(card4, 180.00m, "TRY", "TR", "Gratis", baseDate.AddDays(-3)));
        transactions.Add(NewTx(card4, 300.00m, "TRY", "TR", "LC Waikiki", baseDate.AddDays(-2)));
        transactions.Add(NewTx(card4, 210.00m, "TRY", "TR", "Carrefour", baseDate.AddDays(-1)));
        transactions.Add(NewTx(card4, 18000.00m, "TRY", "TR", "Luxury Jewelry", baseDate.AddHours(2)));

        // KART 5 - GRI ALAN: normalden yuksek ama ucuk degil, gece 03:00
        var card5 = "4555555555555555";
        transactions.Add(NewTx(card5, 180.00m, "TRY", "TR", "Kahve Dunyasi", baseDate.AddDays(-3)));
        transactions.Add(NewTx(card5, 220.00m, "TRY", "TR", "D&R", baseDate.AddDays(-2)));
        transactions.Add(NewTx(card5, 195.00m, "TRY", "TR", "Migros", baseDate.AddDays(-1)));
        transactions.Add(NewTx(card5, 900.00m, "TRY", "TR", "Online Game Store",
            new DateTime(2026, 7, 11, 3, 15, 0)));

        // KART 6 - MESRU SEYAHAT: TR -> DE ama 8 saat arayla (rahat yetisir)
        var card6 = "4666666666666666";
        transactions.Add(NewTx(card6, 240.00m, "TRY", "TR", "Istanbul Duty Free",
            new DateTime(2026, 7, 10, 8, 0, 0)));
        transactions.Add(NewTx(card6, 310.00m, "EUR", "DE", "Berlin Hotel",
            new DateTime(2026, 7, 10, 16, 0, 0)));

        _context.Transactions.AddRange(transactions);
        await _context.SaveChangesAsync();

        return transactions.Count;
    }

    private static Transaction NewTx(
        string cardNumber, decimal amount, string currency,
        string country, string merchant, DateTime date)
    {
        return new Transaction
        {
            CardNumber = cardNumber,
            Amount = amount,
            Currency = currency,
            Country = country,
            MerchantName = merchant,
            TransactionDate = date
        };
    }
}