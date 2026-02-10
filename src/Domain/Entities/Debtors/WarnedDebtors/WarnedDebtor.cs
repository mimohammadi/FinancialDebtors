using Domain.Enums;

namespace Domain.Entities.Debtors.WarnedDebtors
{
    public class WarnedDebtor: BaseEntity
    {
        protected WarnedDebtor()
        {
            
        }
        public WarnedDebtor(WarningLevel level, string title, string description, DateTime recievedDateTime, decimal debt)
        {
            Level = level;
            Title = title;
            Description = description;
            RecievedDateTime = recievedDateTime;
            Debt = debt;
        }

        public long DebtorId { get; private set; }
        public virtual Debtor Debtor { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public WarningLevel Level { get; private set; }
        public DateTime RecievedDateTime { get; private set; }
        public decimal Debt {  get; private set; }
    }
}
