using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Core.Entities
{
    public class DecisionFile : BaseEntity
    {
        public required string FileName { get; set; }
        public required string FileType { get; set; }
        public required string DecisionYear { get; set; }
        public required string DecisionType { get; set; }
        public required string DecisionCount { get; set; }
        public required int DecisionNumber { get; set; }
        public required DateTime DecisionDate { get; set; }
        public required string Tenderer { get; set; }
        public required string Content { get; set; }
        public ICollection<FileTag> FileTags { get; set; } = new List<FileTag>();
        public ICollection<FileCourtFile> FileCourtFiles { get; set; } = new List<FileCourtFile>();
    }
}