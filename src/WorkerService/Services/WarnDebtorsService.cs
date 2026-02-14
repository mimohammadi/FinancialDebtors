using Domain.Entities.LastDebtors;
using Domain.Entities.Warnings;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using WorkerService.Configurations;
using WorkerService.Interfaces;

namespace WorkerService.Services
{
    public class WarnDebtorsService : IWarnDebrorsService
    {
        private readonly DataBaseContext _context;
        private readonly WarnDebtorsWorkerConfig _warnDebtorsWorkerConfig;

        public WarnDebtorsService(DataBaseContext context, WarnDebtorsWorkerConfig warnDebtorsWorkerConfig)
        {
            _context = context;
            _warnDebtorsWorkerConfig = warnDebtorsWorkerConfig;
        }

        public async Task WarnDebtors()
        {
            await WarnDebtorsOnTime();
        }

        private async Task WarnDebtorsOnTime()
        {
            var getWarnings = await _context.Warnings.AsNoTracking().ToListAsync();

            var datetime = DateTime.Now;
            foreach (var warning in getWarnings)
            {
                bool sameDateHourMinute =
                    datetime.Year == warning.SendDateTime.Year &&
                    datetime.Month == warning.SendDateTime.Month &&
                    datetime.Day == warning.SendDateTime.Day &&
                    datetime.Hour == warning.SendDateTime.Hour &&
                    datetime.Minute == warning.SendDateTime.Minute;

                if (sameDateHourMinute)
                {
                    int retryCount = 0;

                    while (retryCount < _warnDebtorsWorkerConfig.MaxRetryCount)
                    {
                        try
                        {
                            await WarnDebtorsLogic(getWarnings, datetime);
                            break;
                        }
                        catch (DbUpdateConcurrencyException ex)
                        {
                            retryCount++;

                            if (retryCount >= _warnDebtorsWorkerConfig.MaxRetryCount)
                                throw;

                            foreach (var entry in ex.Entries)
                            {
                                await entry.ReloadAsync();
                            }
                        }
                    }
                }
            }
        }


        private async Task WarnDebtorsLogic(List<Warning> warnings, DateTime datetime)
        {
            var lastDebtors = await _context.LastDebtors.ToListAsync();
            _context.LastDebtors.RemoveRange(lastDebtors);

            var debtors = await _context.Debtors.Where(a => a.Debt > _warnDebtorsWorkerConfig.MinDebtToSendWarning).ToListAsync();
            if (debtors != null)
            {
                foreach (var debtor in debtors)
                {
                    WarningLevel? newLevel = debtor.LastLevel;
                    if (debtor.LastLevel == null || debtor.LastLevel == 0)
                        newLevel = WarningLevel.Level1;
                    else if (debtor.LastLevel == WarningLevel.Level1)
                        newLevel = WarningLevel.Level2;
                    else if (debtor.LastLevel == WarningLevel.Level2)
                        newLevel = WarningLevel.Level3;

                    string title = "";
                    string description = "";
                    var levelInfo = warnings.FirstOrDefault(warning => warning.Level == newLevel);
                    if (levelInfo != null)
                    {
                        title = levelInfo.Title;
                        description = levelInfo.Description;
                    }
                    debtor.WarnDebtor(newLevel.Value, title, description, datetime, debtor.Debt);
                    _context.Debtors.Update(debtor);

                    _context.LastDebtors.Add(new LastDebtor(debtor.Id, debtor.FullName, debtor.MobileNumber, debtor.Debt, newLevel.Value));
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
