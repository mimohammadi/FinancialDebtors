using Domain.Entities.Debtors;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.LastDebtors
{
    public class LastDebtor : BaseEntity, IAggregateRoot
    {
        protected LastDebtor()
        {

        }

        public LastDebtor(long debtorId,string fullName, string mobileNumber, decimal debt, WarningLevel level)
        {
            DebtorId = debtorId;
            FullName = fullName;
            MobileNumber = mobileNumber;
            Debt = debt;
            Level = level;
        }

        public long DebtorId { get; private set; }
        public Debtor Debtor { get; private set; }
        public string FullName { get; private set; }
        public string MobileNumber { get; private set; }
        public decimal Debt { get; private set; }
        public WarningLevel Level { get; private set; }

    }
}
