using Application.Dtos.Debtors;
using Domain.Entities.Debtors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappers
{
    public static class DebtorMapper
    {
        public static Debtor MapTo(this UpsertDebtorDto dto)
        {
            return new Debtor(dto.FullName, dto.MobileNumber, dto.Debt);
        }

        public static List<Debtor> MapTo(this List<UpsertDebtorDto> dto)
        {
            return dto.Select(a => a.MapTo()).ToList();
        }

        public static DebtorDto MapTo(this Debtor debtor)
        {
            return new DebtorDto
            {
                Id = debtor.Id,
                FullName = debtor.FullName,
                MobileNumber = debtor.MobileNumber,
                Debt = debtor.Debt,
                Level = debtor.LastLevel,
                RecievedDateTime = debtor.WarnedDebtors.LastOrDefault(a => a.DebtorId == debtor.Id)?.RecievedDateTime.ToUniversalTime()
            };
        }

        public static List<DebtorDto> MapTo(this List<Debtor> debtors)
        {
            if (debtors == null) return default;
            return debtors.Select(a => a.MapTo()).ToList();
        }
    }
}
