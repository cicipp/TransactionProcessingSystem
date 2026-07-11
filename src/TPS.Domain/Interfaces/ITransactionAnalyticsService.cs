using System.Collections.Generic;
using TPS.Domain.Entities;
using TPS.Domain.Enums;

namespace TPS.Domain.Interfaces
{
    public interface ITransactionAnalyticsService
    {
        Dictionary<string, decimal> GetTotalAmountPerUser(IEnumerable<Transaction> transactions);
        Dictionary<TransactionType, decimal> GetTotalAmountPerType(IEnumerable<Transaction> transactions);
        IEnumerable<Transaction> GetHighVolumeTransactions(IEnumerable<Transaction> transactions, decimal threshold);
    }
}