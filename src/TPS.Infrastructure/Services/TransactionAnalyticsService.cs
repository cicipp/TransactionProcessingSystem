using System.Collections.Generic;
using System.Linq;
using TPS.Domain.Entities;
using TPS.Domain.Enums;
using TPS.Domain.Interfaces;

namespace TPS.Infrastructure.Services
{
    //Use group and dictionaries for in-memory results rather then 
    //fetching data accordingly.
    //Option 2 would be passing aggregate data to requests which is prepared in DB.
    //Option 3 Use streaming if data volume is high. (Not on .NET though)
    public class TransactionAnalyticsService : ITransactionAnalyticsService
    {
        public Dictionary<string, decimal> GetTotalAmountPerUser(IEnumerable<Transaction> transactions)
        {
             return transactions
                .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }

        public Dictionary<TransactionType, decimal> GetTotalAmountPerType(IEnumerable<Transaction> transactions)
        {
             return transactions
                .GroupBy(t => t.TransactionType)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        }

        public IEnumerable<Transaction> GetHighVolumeTransactions(IEnumerable<Transaction> transactions, decimal threshold)
        {
             return transactions
                .Where(t => t.Amount > threshold)
                .OrderByDescending(t => t.Amount);
        }
    }
}