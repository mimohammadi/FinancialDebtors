using Domain.Entities.Debtors.WarnedDebtors;
using Domain.Entities.LastDebtors;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Debtors
{
    public class Debtor: BaseEntity, IAggregateRoot
    {
        protected Debtor()
        {
             
        }

        public Debtor(string fullName, string mobileNumber, decimal debt)
        {
            FullName = fullName;
            MobileNumber = mobileNumber;
            Debt = debt;
            LastLevel = null;
        }

        public string FullName { get; private set; }
        public string MobileNumber { get; private set; }
        public decimal Debt { get; private set;}
        public WarningLevel? LastLevel { get; private set; }
        public LastDebtor DebtorId { get; private set;}
        [Timestamp]
        public byte[] RowVersion { get; set; }


        private readonly List<WarnedDebtor> _warnedDebtors = new List<WarnedDebtor>(); 
        public IReadOnlyCollection<WarnedDebtor> WarnedDebtors => _warnedDebtors.AsReadOnly(); 

        public Debtor Update(decimal debt)
        {

            Debt = debt;
            if (debt <= 0)
                Delete();
            UpdatedOn = DateTime.Now;
            RowVersion = RowVersion;
            return this;
        }

        public void WarnDebtor(WarningLevel level, string title, string description, DateTime recievedDateTime, decimal debt)
        {
            LastLevel = level;
            UpdatedOn = DateTime.Now;
            RowVersion = RowVersion;
            _warnedDebtors.Add(new WarnedDebtor(level, title, description, recievedDateTime, debt));
        }

        public void Delete()
        {
            IsDeleted = true;
            DeletedOn = DateTime.Now;
            RowVersion = RowVersion;
        }

        public void ValueRowVersionForTest()
        {
            RowVersion = BitConverter.GetBytes(DateTime.UtcNow.Ticks);
        }
    }
}
