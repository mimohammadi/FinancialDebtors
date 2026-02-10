using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Warnings
{
    public interface IWarningRepository
    {
        Task AddWarning (Warning warning);
        Task UpdateWarning (Warning warning);
        Task<List<Warning>> WarningsList (int skip, int take, Expression<Func<Warning, bool>> prediction = null);
        Task<Warning> GetById(long id);
    }
}
