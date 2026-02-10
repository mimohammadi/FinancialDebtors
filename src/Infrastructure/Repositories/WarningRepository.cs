using Domain.Entities.Warnings;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class WarningRepository : IWarningRepository
    {
        private readonly DataBaseContext _dataBaseContext;

        public WarningRepository(DataBaseContext dataBaseContext)
        {
            _dataBaseContext = dataBaseContext;
        }

        public async Task AddWarning(Warning warning)
        {
            _dataBaseContext.Set<Warning>().Add(warning);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task<Warning> GetById(long id)
        {
            return await _dataBaseContext.Set<Warning>().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateWarning(Warning warning)
        {
            if (warning == null) throw new ArgumentNullException(nameof(warning));
            _dataBaseContext.Update(warning);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task<List<Warning>> WarningsList(int skip, int take, Expression<Func<Warning, bool>> prediction = null)
        {
            var entities = _dataBaseContext.Set<Warning>().AsNoTracking().AsQueryable();

            if (prediction != null)
                entities = entities.Where(prediction).AsQueryable();

            return await entities.Skip(skip).Take(take).ToListAsync();
        }
    }
}
