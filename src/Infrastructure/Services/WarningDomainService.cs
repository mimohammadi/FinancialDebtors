using Domain.Entities.Warnings;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class WarningDomainService : IWarningDomainService
    {
        private readonly DataBaseContext _db;

        public WarningDomainService(DataBaseContext db)
        {
            _db = db;
        }
        public async Task<bool> IsNotLevelUniqueAsync(WarningLevel level, long? ignoreId = null)
        {
            var query = _db.Warnings.AsNoTracking().Where(w => w.Level == level).AsQueryable();

            if (ignoreId.HasValue)
                query = query.Where(w => w.Id != ignoreId.Value).AsQueryable();

            return await query.AnyAsync();
        }
    }
}
