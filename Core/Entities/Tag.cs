using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace be.kip.Core.Entities
{
    public class Tag : BaseEntity
    {
        public required string Name { get; set; }
        public Guid? ParentId { get; set; }
        public Tag? Parent { get; set; }
        public ICollection<Tag> Children { get; set; } = new List<Tag>();
        // public ICollection<FileTag> FileTags { get; set; } = new List<FileTag>();
    }
}