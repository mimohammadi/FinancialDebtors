using FluentAssertions;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkerService.Configurations;

namespace IntegrationTest.DebtorsIntegrationTests
{
    public class DebtorsIntegrationTest
    {
        private readonly DataBaseContext _context;
        private readonly WarnDebtorsWorkerConfig _warnDebtorsWorkerConfig;

        public DebtorsIntegrationTest()
        {
            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

            var connectionString = configuration
           .GetConnectionString("DefaultConnectionString");

            var options = new DbContextOptionsBuilder<DataBaseContext>()
                .UseSqlServer(connectionString)
                .Options;

            _context = new DataBaseContext(options);

            var debtorsConfig = configuration
           .GetSection("WarnDebtorsWorkerConfig").Get<WarnDebtorsWorkerConfig>();

            _warnDebtorsWorkerConfig = debtorsConfig;
        }

        [Fact]
        public async Task WarnedDebtors_Count_Should_Be_EqualTo_Debtors()
        {
            var debts = await _context.Debtors.AsNoTracking().Where(a => a.Debt > _warnDebtorsWorkerConfig.MinDebtToSendWarning).ToListAsync();
            var lastDebtor = await _context.LastDebtors.AsNoTracking().ToListAsync();

            if (lastDebtor != null)
                Assert.Equal(debts.Count, lastDebtor.Count);
        }

        [Fact]
        public async Task WarnedDebtors_Should_Be_AsSameAs_Debtors()
        {
            var debters = await _context.Debtors.AsNoTracking().Where(a => a.Debt > _warnDebtorsWorkerConfig.MinDebtToSendWarning).ToListAsync();
            var lastDebtors = await _context.LastDebtors.AsNoTracking().ToListAsync();

            if (lastDebtors != null)
            {
                for (int i = 0; i < debters.Count(); i++)
                {
                    var lastDebtor = lastDebtors.FirstOrDefault(a => a.FullName == debters[i].FullName && a.MobileNumber == debters[i].MobileNumber && a.Debt == debters[i].Debt);
                    lastDebtor.Should().NotBeNull();
                }
            }
        }
    }
}
