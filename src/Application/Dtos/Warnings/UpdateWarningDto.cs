using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Warnings
{
    public class UpdateWarningDto
    {
        public long Id { get; set; }
        public WarningLevel Level { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime SendDateTime { get; set; }
    }
}
