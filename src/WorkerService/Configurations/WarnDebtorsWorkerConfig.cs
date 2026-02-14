using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerService.Configurations
{
    public class WarnDebtorsWorkerConfig
    {
        public string JobKey { get; set; }
        public string TriggerKey { get; set; }
        public string CronSchedule { get; set; }
        public int MinDebtToSendWarning { get; set; }
        public int MaxRetryCount { get; set; }
        public int MaxRetryDelay { get; set; }
    }
}
