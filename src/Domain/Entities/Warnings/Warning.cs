using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Warnings
{
    public class Warning : BaseEntity, IAggregateRoot
    {
        protected Warning()
        {

        }

        public Warning(WarningLevel level, string title, string description, DateTime sendDateTime)
        {
            Level = level;
            Title = title;
            Description = description;
            SendDateTime = sendDateTime;
        }
        public WarningLevel Level { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime SendDateTime { get; private set; }


        public void Update(WarningLevel level, string title, string description, DateTime sendDateTime)
        {
            Level = level;
            Title = title;
            Description = description;
            SendDateTime = sendDateTime;
            UpdatedOn = DateTime.Now;
        }

        public void Update(DateTime sendDateTime)
        {
            SendDateTime = sendDateTime;
            UpdatedOn = DateTime.Now;
        }
    }
}
