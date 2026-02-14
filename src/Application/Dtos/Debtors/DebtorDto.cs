using Domain.Entities.Debtors.WarnedDebtors;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Debtors
{
    public class DebtorDto
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string MobileNumber { get; set; }
        public decimal Debt { get; set; }
        public WarningLevel? Level { get; set; }
        public DateTime? RecievedDateTime { get; set; }
    }
}
