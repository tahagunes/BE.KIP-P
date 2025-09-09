using System;
using System.Collections.Generic;
using be.kip.Core.Entities;

namespace be.kip.Application.DTOs.Tag
{
    public class HierarchicalTagDto : BaseEntity
    {
        public required string Name { get; set; }
        public Guid? ParentId { get; set; }
        public List<HierarchicalTagDto> Children { get; set; } = new List<HierarchicalTagDto>();
    }
}
