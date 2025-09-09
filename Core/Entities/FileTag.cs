using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Core.Entities
{
    public class FileTag : BaseEntity
    {
        public Guid FileId { get; set; }
        public DecisionFile File { get; set; } = null!;
        public Guid TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}