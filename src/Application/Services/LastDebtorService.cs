using Application.Dtos.Debtors;
using Application.Dtos.LastDebtors;
using Application.Interfaces;
using Application.Mappers;
using Domain.Entities.LastDebtors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class LastDebtorService : ILastDebtorService
    {
        private readonly ILastDebtorRepository _lastDebtorRepository;

        public LastDebtorService(ILastDebtorRepository lastDebtorRepository)
        {
            _lastDebtorRepository = lastDebtorRepository;
        }

        public async Task AddLastDebtor(LastDebtorCreateDto dto)
        {
            await _lastDebtorRepository.AddLastDebtor(dto.MapTo());
        }

        public async Task<List<LastDebtorDto>> DebtorsList(GetDebtorsDto dto)
        {
            var lastDebtors = await _lastDebtorRepository.LastDebtorsList();
            return lastDebtors.MapTo();
        }

        public async Task DeleteLastDebtors()
        {
            var lastDebtors = await _lastDebtorRepository.LastDebtorsList();
            if (lastDebtors != null)
            {
                for (int i = 0; i < lastDebtors.Count; i++)
                {
                    lastDebtors[i].Delete();
                    await _lastDebtorRepository.UpdateLastDebtor(lastDebtors[i]);
                }
            }
        }

        public async Task<LastDebtorDto> GetById(long id)
        {
            var lastDebtor = await _lastDebtorRepository.GetById(id);
            return lastDebtor.MapTo();
        }

        public async Task<List<LastDebtorDto>> LastDebtorsList()
        {
            var lastDebtors = await _lastDebtorRepository.LastDebtorsList();
            return lastDebtors.MapTo();
        }
    }
}
