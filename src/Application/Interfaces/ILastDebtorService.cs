using Application.Dtos.LastDebtors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ILastDebtorService
    {
        Task AddLastDebtor(LastDebtorCreateDto warning);
        Task DeleteLastDebtors();
        Task<List<LastDebtorDto>> LastDebtorsList();
        Task<LastDebtorDto> GetById(long id);
    }
}
