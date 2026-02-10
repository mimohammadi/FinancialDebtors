using Domain.Entities.Warnings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.LastDebtors
{
    public interface ILastDebtorRepository
    {
        Task AddLastDebtor(LastDebtor warning);
        Task UpdateLastDebtor(LastDebtor warning);
        Task<List<LastDebtor>> LastDebtorsList();
        Task<LastDebtor> GetById(long id);
    }
}
