using Domain.Entities.Warnings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerService.Interfaces
{
    public interface IWarnDebrorsService
    {
        Task WarnDebtors();
    }
}
