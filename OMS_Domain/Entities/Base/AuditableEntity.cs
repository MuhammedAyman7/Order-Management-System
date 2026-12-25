using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_Domain.Entities.Base
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime? UpdatedAt { get; set; }
    }
}
