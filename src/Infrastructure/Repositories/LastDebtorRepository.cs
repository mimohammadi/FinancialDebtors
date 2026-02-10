using Domain.Entities.Debtors;
using Domain.Entities.LastDebtors;
using Domain.Entities.Warnings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class LastDebtorRepository: ILastDebtorRepository
    {
        private readonly DataBaseContext _dataBaseContext;

        public LastDebtorRepository(DataBaseContext dataBaseContext)
        {
            _dataBaseContext = dataBaseContext;
        }

        public async Task AddLastDebtor(LastDebtor warning)
        {
            _dataBaseContext.Set<LastDebtor>().Add(warning);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task<LastDebtor> GetById(long id)
        {
            return await _dataBaseContext.Set<LastDebtor>().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<LastDebtor>> LastDebtorsList()
        {
            return await _dataBaseContext.Set<LastDebtor>().AsNoTracking().ToListAsync();
        }

        public async Task UpdateLastDebtor(LastDebtor warning)
        {
            if (warning == null) throw new ArgumentNullException(nameof(warning));
            _dataBaseContext.Update(warning);
            await _dataBaseContext.SaveChangesAsync();
        }
    }
}
