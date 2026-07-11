using FluentAssertions;
using System.Collections.Generic;
using System.Linq;
using TPS.Domain.Entities;
using TPS.Domain.Enums;
using TPS.Infrastructure.Services;
using Xunit;

namespace TPS.Tests.UnitTests
{
    public class TransactionAnalyticsServiceTests
    {
        private readonly TransactionAnalyticsService _service = new TransactionAnalyticsService();

        [Fact]
        public void GetHighVolumeTransactions_ShouldReturn_FilteredAndDescendingOrdered()
        {
            var list = new List<Transaction>
            {
                new Transaction { Id = 1, Amount = 100, TransactionType = TransactionType.Credit },
                new Transaction { Id = 2, Amount = 500, TransactionType = TransactionType.Debit },
                new Transaction { Id = 3, Amount = 1200, TransactionType = TransactionType.Credit }
            };

            
            var res = _service.GetHighVolumeTransactions(list, 200).ToList();

            //3 things to test. 1: total count
            res.Should().HaveCount(2);
            //2:ID 1
            res[0].Id.Should().Be(3);
            //3:ID 2
            res[1].Id.Should().Be(2);
        }
    }
}