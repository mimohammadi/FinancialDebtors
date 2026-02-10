using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Warnings
{
    public class GetWarningsDto:Pagination
    {
        public WarningLevel? Level { get; set; } = null;
    }
}
