using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.LastDebtors
{
    public class LastDebtorDto
    {
        public long Id { get; set; }
        public long DebtorId { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public decimal Debt { get; set; }
        public WarningLevel Level { get; set; }
    }
}
