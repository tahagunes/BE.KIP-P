using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Core.Entities
{
    public class CourtFile : BaseEntity
    {
        public required string FileName { get; set; }
        public required string FileType { get; set; }
        public required string DecisionNo { get; set; }
        public required string CourtDate { get; set; }
        public required string Content { get; set; }
    }
}