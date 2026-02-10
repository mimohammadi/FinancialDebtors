using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Debtors
{
    public class CreateWarnedDebtorDto
    {
        public long DebtorId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public WarningLevel Level { get; set; }
        public DateTime RecievedDateTime { get; set; }
        public decimal Debt { get; set; }
    }
}
