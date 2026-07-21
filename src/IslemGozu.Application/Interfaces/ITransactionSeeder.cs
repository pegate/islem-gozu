namespace IslemGozu.Application.Interfaces;

public interface ITransactionSeeder
{
    Task<int> SeedAsync();
}