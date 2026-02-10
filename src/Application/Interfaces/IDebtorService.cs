using Application.Dtos.Debtors;
using Domain.Entities.Debtors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IDebtorService
    {
        Task UpsertDebtors(List<UpsertDebtorDto> debtors);
        Task InsertWarnForDebtor(CreateWarnedDebtorDto dto);
        Task<List<DebtorDto>> DebtorsList(GetDebtorsDto dto);
        Task<List<DebtorDto>> GetAllDebtorsWithWarningList();
    }
}
