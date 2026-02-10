using Domain.Entities.Debtors.WarnedDebtors;
using Domain.Entities.Warnings;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Debtors
{
    public interface IDebtorRepository
    {
        Task UpsertDebtors(List<Debtor> debtors);
        Task<List<Debtor>> DebtorsList(int skip, int take,
            Expression<Func<Debtor, IReadOnlyCollection<WarnedDebtor>>> including = null,
            Expression<Func<Debtor, bool>> prediction = null);
        Task<Debtor> GetById(long id);
        Task<List<Debtor>> GetAllDebtorsWithWarningList();
        Task Update(Debtor debtor);
    }
}
