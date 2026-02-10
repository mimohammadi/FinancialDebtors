using Application.Dtos.LastDebtors;
using Domain.Entities.LastDebtors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class LastDeptorMapper
    {
        public static LastDebtor MapTo(this LastDebtorCreateDto dto)
        {
            return new LastDebtor(dto.DebtorId, dto.FullName, dto.MobileNumber, dto.Debt, dto.Level);
        }

        public static LastDebtorDto MapTo(this LastDebtor lastDebtor)
        {
            return new LastDebtorDto
            {
                DebtorId = lastDebtor.DebtorId,
                FullName = lastDebtor.FullName,
                MobileNumber = lastDebtor.MobileNumber,
                Debt = lastDebtor.Debt,
                Id = lastDebtor.Id,
                Level = lastDebtor.Level
            };
        }

        public static List<LastDebtorDto> MapTo(this List<LastDebtor> lastDebtors)
        {
            if (lastDebtors == null) return default;
            return lastDebtors.Select(a=>a.MapTo()).ToList();
        }
    }
}
