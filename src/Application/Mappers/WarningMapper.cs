using Application.Dtos.Warnings;
using Domain.Entities.Warnings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class WarningMapper
    {
        public static Warning MapTo(this CreateWarningDto dto)
        {
            return new Warning(dto.Level, dto.Title, dto.Description, dto.SendDateTime.ToLocalTime());
        }

        public static WarningDto MapTo(this Warning warning)
        {
            return new WarningDto
            {
                Id = warning.Id,
                Level = warning.Level,
                Title = warning.Title,
                Description = warning.Description,
                SendDateTime = warning.SendDateTime.ToUniversalTime()
            };
        }

        public static List<WarningDto> MapTo(this List<Warning> warnings)
        {
            return warnings.Select(a=> a.MapTo()).ToList();
        }
    }
}
