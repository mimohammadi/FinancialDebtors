using Application.Dtos.Debtors;
using Application.Interfaces;
using Application.Mappers;
using Domain.Entities.Debtors;
using Domain.Entities.Warnings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository _debtorRepository;

        public DebtorService(IDebtorRepository debtorRepository)
        {
            _debtorRepository = debtorRepository;
        }

        public async Task<List<DebtorDto>> DebtorsList(GetDebtorsDto dto)
        {
            Expression<Func<Debtor, bool>> level = null;
            if (dto.Level != null)
            {
                level = p => p.WarnedDebtors.Any(a=>a.Level == dto.Level);
            }

            var debtors = await _debtorRepository.DebtorsList(dto.Skip, dto.Take, 
                i => i.WarnedDebtors,
                level
               );

            return debtors.MapTo();
        }

        public async Task<List<DebtorDto>> GetAllDebtorsWithWarningList()
        {
            var debtors = await _debtorRepository.GetAllDebtorsWithWarningList();
            return debtors.MapTo();
        }

        public async Task InsertWarnForDebtor(CreateWarnedDebtorDto dto)
        {
            var debtor = await _debtorRepository.GetById(dto.DebtorId);
            if (debtor == null) throw new Exception("Debtor not found!");

            debtor.WarnDebtor(dto.Level, dto.Title, dto.Description, dto.RecievedDateTime, dto.Debt);
            await _debtorRepository.Update(debtor);
        }

        public async Task UpsertDebtors(List<UpsertDebtorDto> debtors)
        {
            await _debtorRepository.UpsertDebtors(debtors.MapTo());
        }
    }
}
