using Application.Dtos.Warnings;
using Application.Interfaces;
using Application.Mappers;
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
    public class WarningService : IWarningService
    {
        private readonly IWarningRepository _warningRepository;
        private readonly IWarningDomainService _warningDomainService;

        public WarningService(IWarningRepository warningRepository, IWarningDomainService warningDomainService)
        {
            _warningRepository = warningRepository;
            _warningDomainService = warningDomainService;
        }

        public async Task AddWarning(CreateWarningDto warning)
        {
            var level = await _warningDomainService.IsNotLevelUniqueAsync(warning.Level);
            if (level)
                throw new InvalidOperationException("Warning level must be unique.");

            await _warningRepository.AddWarning(warning.MapTo());
        }

        public async Task DeleteWarning(long Id)
        {
            var warning = await _warningRepository.GetById(Id);
            if (warning != null)
            {
                warning.Delete();
                await _warningRepository.UpdateWarning(warning);
            }
            throw new Exception("Warning not found!");
        }

        public async Task<WarningDto> GetById(long id)
        {
            var warning = await _warningRepository.GetById(id);
            if(warning != null)
            {
                return warning.MapTo();
            }

            throw new Exception("Warning not found!");
        }

        public async Task UpdateWarning(UpdateWarningDto warning)
        {
            var wrning = await _warningRepository.GetById(warning.Id);

            if (wrning == null) throw new Exception("Warning not found!");


            if (await _warningDomainService.IsNotLevelUniqueAsync(warning.Level, wrning.Id))
                throw new InvalidOperationException("Warning level must be unique.");
            wrning.Update(warning.Level, warning.Title, warning.Description, warning.SendDateTime.ToLocalTime());
            await _warningRepository.UpdateWarning(wrning);
        }

        public async Task<List<WarningDto>> WarningsList(GetWarningsDto dto)
        {
            Expression<Func<Warning, bool>> level = null;
            if (dto.Level != null)
            {
               level = p => p.Level == dto.Level;                
            }
            var warnings = await _warningRepository.WarningsList(dto.Skip, dto.Take, level);
            return warnings.MapTo();
        }
    }
}
