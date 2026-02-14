using Domain.Entities.Debtors;
using Domain.Entities.Warnings;
using Domain.Enums;
using FluentAssertions;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using WorkerService.Configurations;
using WorkerService.Services;

namespace DomainUnitTest.DebtorsUnitTest
{
    public class DebtorUnitTest
    {
        [Fact]
        public async Task Debtors_Should_Recieve_Level_Above_Their_Last_Level()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = await CreateContextWithData(dbName);

            var config = new WarnDebtorsWorkerConfig
            {
                MinDebtToSendWarning = 100
            };

            var now = DateTime.Now;
            context.Warnings.AddRange(new List<Warning>()
            {
                new Warning(WarningLevel.Level1, "Level 1", "Level 1 description", now),
                new Warning(WarningLevel.Level2, "Level 2", "Level 2 description", now.AddMinutes(2)),
                new Warning(WarningLevel.Level3, "Level 3", "Level 3 description", now.AddMinutes(2)),
            });

            var john = new Debtor("John Doe", "123456", 500);
            john.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                john
            });
            await context.SaveChangesAsync();

            var service = new WarnDebtorsService(context, config);

            // Act
            await service.WarnDebtors();

            var dan = new Debtor("Dan Doe", "123450", 100);
            dan.ValueRowVersionForTest();
            var joe = new Debtor("Joe Doe", "123451", 600);
            joe.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                dan,
                joe
            });

            var warningLevel1 = context.Warnings.First(a=>a.Level == WarningLevel.Level1);
            warningLevel1.Update(DateTime.Now.AddMinutes(-2));

            var warningLevel2 = context.Warnings.First(a=>a.Level == WarningLevel.Level2);
            warningLevel2.Update(DateTime.Now);
           
            await context.SaveChangesAsync();

            await service.WarnDebtors();

            var mon = new Debtor("Mon Doe", "123452", 510);
            mon.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                mon
            });

            warningLevel2 = context.Warnings.First(a => a.Level == WarningLevel.Level2);
            warningLevel2.Update(DateTime.Now.AddMinutes(-2));
            var warningLevel3 = context.Warnings.First(a => a.Level == WarningLevel.Level3);
            warningLevel3.Update(DateTime.Now);
            
            await context.SaveChangesAsync();

            await service.WarnDebtors();

            // Assert
            var lastDebtors = await context.LastDebtors.AsNoTracking().ToListAsync();
            var debtors = await context.Debtors.AsNoTracking().Where(a => a.Debt > config.MinDebtToSendWarning).ToListAsync();

            Assert.Equal(lastDebtors.Count(), debtors.Count());
            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level1).Count(), debtors.Where(a => a.LastLevel == WarningLevel.Level1).Count());
            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level2).Count(), debtors.Where(a => a.LastLevel == WarningLevel.Level2).Count());
            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level3).Count(), debtors.Where(a => a.LastLevel == WarningLevel.Level3).Count());

            dan = context.Debtors.Where(a => a.FullName == "Dan Doe" && a.MobileNumber == "123450").First();
            john = context.Debtors.Where(a => a.FullName == "John Doe" && a.MobileNumber == "123456").First();
            joe = context.Debtors.Where(a => a.FullName == "Joe Doe" && a.MobileNumber == "123451").First();
            mon = context.Debtors.Where(a => a.FullName == "Mon Doe" && a.MobileNumber == "123452").First();

            dan.LastLevel.Should().BeNull();
            john.LastLevel.Should().Be(WarningLevel.Level3);
            joe.LastLevel.Should().Be(WarningLevel.Level2);
            mon.LastLevel.Should().Be(WarningLevel.Level1);

            john.LastLevel.Should().Be(WarningLevel.Level3);
            joe.LastLevel.Should().Be(WarningLevel.Level2);
            mon.LastLevel.Should().Be(WarningLevel.Level1);
        }

        [Fact]
        public async Task For_Debtors_havent_Recieved_Level1_Should_Send_Level1()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = await CreateContextWithData(dbName);

            var config = new WarnDebtorsWorkerConfig
            {
                MinDebtToSendWarning = 100
            };

            var now = DateTime.Now;

            context.Warnings.AddRange(new List<Warning>()
            {
                new Warning(WarningLevel.Level1, "Level 1", "Level 1 description", now),
            });

            var john = new Debtor("John Doe", "123456", 500);
            john.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                john
            });
            await context.SaveChangesAsync();

            var service = new WarnDebtorsService(context, config);

            // Act
            await service.WarnDebtors();

            // Assert
            var lastDebtors = await context.LastDebtors.AsNoTracking().ToListAsync();
            var debtors = await context.Debtors.AsNoTracking().Where(a => a.Debt > config.MinDebtToSendWarning).ToListAsync();

            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level1).Count(), debtors.Where(a => a.LastLevel == WarningLevel.Level1).Count());
            Assert.Equal(lastDebtors.Count(), debtors.Count());

            context.Debtors.Where(a => a.FullName == "John Doe" && a.MobileNumber == "123456").First().LastLevel.Should().Be(WarningLevel.Level1);
        }

        [Fact]
        public async Task For_Debtors_Recieved_Level1_Should_Send_Level2()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = await CreateContextWithData(dbName);

            var config = new WarnDebtorsWorkerConfig
            {
                MinDebtToSendWarning = 100
            };

            var now = DateTime.Now;
            context.Warnings.AddRange(new List<Warning>()
            {
                new Warning(WarningLevel.Level2, "Level 2", "Level 2 description", now),
            });

            var john = new Debtor("John Doe", "123456", 500);
            john.ValueRowVersionForTest();

            john.WarnDebtor(WarningLevel.Level1, "Level1", "Level1", DateTime.Now, john.Debt);
            context.Debtors.AddRange(new List<Debtor>
            {
                john
            });
            await context.SaveChangesAsync();

            var service = new WarnDebtorsService(context, config);

            // Act
            await service.WarnDebtors();

            // Assert
            var lastDebtors = await context.LastDebtors.AsNoTracking().ToListAsync();
            var debtors = await context.Debtors.AsNoTracking().Where(a => a.Debt > config.MinDebtToSendWarning).ToListAsync();

            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level2).Count(), debtors.Where(a=> a.LastLevel == WarningLevel.Level2).Count());
            Assert.Equal(lastDebtors.Count(), debtors.Count());

            context.Debtors.Where(a=>a.FullName == "John Doe" && a.MobileNumber == "123456").First().LastLevel.Should().Be(WarningLevel.Level2);
        }

        [Fact]
        public async Task For_Debtors_Recieved_Level2_Should_Send_Level3()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = await CreateContextWithData(dbName);

            var config = new WarnDebtorsWorkerConfig
            {
                MinDebtToSendWarning = 100
            };

            var now = DateTime.Now;
            context.Warnings.AddRange(new List<Warning>()
            {
                new Warning(WarningLevel.Level3, "Level 3", "Level 3 description", now),
            });

            var debtor = new Debtor("John Doe", "123456", 500);

            debtor.WarnDebtor(WarningLevel.Level2, "Level2", "Level2", DateTime.Now, debtor.Debt);
            debtor.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                debtor
            });
            await context.SaveChangesAsync();

            var service = new WarnDebtorsService(context, config);

            // Act
            await service.WarnDebtors();

            // Assert
            var lastDebtors = await context.LastDebtors.AsNoTracking().ToListAsync();
            var debtors = await context.Debtors.AsNoTracking().Where(a => a.Debt > config.MinDebtToSendWarning).ToListAsync();

            Assert.Equal(lastDebtors.Where(a => a.Level == WarningLevel.Level3).Count(), debtors.Where(a => a.LastLevel == WarningLevel.Level3).Count());
            Assert.Equal(lastDebtors.Count(), debtors.Count());

            context.Debtors.Where(a => a.FullName == "John Doe" && a.MobileNumber == "123456").First().LastLevel.Should().Be(WarningLevel.Level3);
        }

        [Fact]
        public async Task WarnDebtors_Should_Create_LastDebtors_When_Time_Matches()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var context = await CreateContextWithData(dbName);

            var config = new WarnDebtorsWorkerConfig
            {
                MinDebtToSendWarning = 100
            };

            var now = DateTime.Now;

            context.Warnings.AddRange(new List<Warning>()
            {
                new Warning(WarningLevel.Level1, "Level 1", "Level 1 description", now),
            });

            var john = new Debtor("John Doe", "123456", 500);
            john.ValueRowVersionForTest();
            context.Debtors.AddRange(new List<Debtor>
            {
                john
            });
            await context.SaveChangesAsync();

            var service = new WarnDebtorsService(context, config);

            // Act
            await service.WarnDebtors();

            // Assert
            var lastDebtors = await context.LastDebtors.ToListAsync();
            var debtor = await context.Debtors.AsNoTracking().Where(a => a.Debt > config.MinDebtToSendWarning).FirstAsync();

            Assert.Single(lastDebtors);
            Assert.Equal(WarningLevel.Level1, debtor.LastLevel);
        }

        private static async Task<DataBaseContext> CreateContextWithData(string dbName)
        {
            var options = new DbContextOptionsBuilder<DataBaseContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            var context = new DataBaseContext(options);


            return context;
        }
    }
}
