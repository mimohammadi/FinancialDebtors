using Domain.Entities.LastDebtors;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Quartz;
using WorkerService.Configurations;
using WorkerService.Interfaces;

namespace WorkerService
{
    public class WarnDebtorsWorker : IJob
    {
        private readonly IWarnDebrorsService _warnDebrorsService;

        public WarnDebtorsWorker(IWarnDebrorsService warnDebrorsService)
        {
            _warnDebrorsService = warnDebrorsService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _warnDebrorsService.WarnDebtors();
        }
    }
}
