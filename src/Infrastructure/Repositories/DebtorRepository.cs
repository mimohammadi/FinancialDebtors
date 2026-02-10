using Domain.Entities.Debtors;
using Domain.Entities.Debtors.WarnedDebtors;
using Domain.Entities.Warnings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.Repositories
{
    public class DebtorRepository : IDebtorRepository
    {
        private readonly DataBaseContext _dataBaseContext;

        public DebtorRepository(DataBaseContext dataBaseContext)
        {
            _dataBaseContext = dataBaseContext;
        }

        public async Task<List<Debtor>> DebtorsList(int skip, int take,
            Expression<Func<Debtor, IReadOnlyCollection<WarnedDebtor>>> including = null,
            Expression<Func<Debtor, bool>> prediction = null)
        {
            var entities = _dataBaseContext.Set<Debtor>().AsNoTracking().AsQueryable();

            if (including != null)
                entities = entities.Include(including).AsQueryable();

            if (prediction != null)
                entities = entities.Where(prediction).AsQueryable();

            return await entities.Skip(skip).Take(take).ToListAsync();
        }

        public async Task<List<Debtor>> GetAllDebtorsWithWarningList()
        {
            return await _dataBaseContext.Set<Debtor>().AsNoTracking().Include(a=>a.WarnedDebtors).ToListAsync();
        }

        public async Task<Debtor> GetById(long id)
        {
            return await _dataBaseContext.Set<Debtor>().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Update(Debtor debtor)
        {
             _dataBaseContext.Update(debtor);
            await _dataBaseContext.SaveChangesAsync();
        }

        public async Task UpsertDebtors(List<Debtor> debtors)
        {
            var incomingKeys = debtors
             .Select(d => d.FullName + "|" + d.MobileNumber)
             .ToList();

            var toDelete = await _dataBaseContext.Set<Debtor>()
                .Where(d => !incomingKeys.Contains(d.FullName + "|" + d.MobileNumber))
                .ToListAsync();

            if (toDelete != null)
            {
                foreach (var debtor in toDelete)
                {
                    debtor.Delete();
                }


            }

            var existing = await _dataBaseContext.Set<Debtor>()
                 .Where(d => incomingKeys.Contains(d.FullName + "|" + d.MobileNumber))
                .ToListAsync();

            if (existing != null)
            {
                foreach (var e in existing)
                {
                    var incoming = debtors.First(d =>
                        d.FullName == e.FullName &&
                        d.MobileNumber == e.MobileNumber);

                    e.Update(incoming.Debt);
                }
            }


            var newDebtors = debtors
                 .Where(d => !existing.Any(e => e.FullName == d.FullName && e.MobileNumber == d.MobileNumber))
               .ToList();

            await _dataBaseContext.Set<Debtor>().AddRangeAsync(newDebtors);

            await _dataBaseContext.SaveChangesAsync();
        }


        //public async Task UpsertDebtors(List<Debtor> debtors)
        //{
        //    await using var tx = await _dataBaseContext.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Create a lookup for incoming debtors
        //        var incomingKeys = debtors
        //            .Select(d => new { d.FullName, d.MobileNumber })
        //            .ToHashSet();

        //        // Soft delete missing debtors using a single SQL statement
        //        await _dataBaseContext.Set<Debtor>()
        //            .Where(d => !incomingKeys.Contains(new { d.FullName, d.MobileNumber }))
        //            .ExecuteUpdateAsync(s => s.SetProperty(d => d.IsDeleted, d => true));

        //        await _dataBaseContext.Set<Debtor>()
        //            .UpsertRange(debtors)
        //            .On(d => new { d.FullName, d.MobileNumber })
        //            .WhenMatched((d, debtor) =>
                    
        //                d.Update(debtor.Debt)
                        
        //            )
        //            .RunAsync();

        //        await tx.CommitAsync();
        //    }
        //    catch
        //    {
        //        await tx.RollbackAsync();
        //        throw;
        //    }
        //}


    }
}
