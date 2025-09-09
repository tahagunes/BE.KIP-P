using Microsoft.AspNetCore.Mvc;
using TagEntity = be.kip.Core.Entities.Tag;
using System.Collections.Generic;

namespace be.kip.Application.DTOs.DecisionFile
{
    public class GetDecisionFileWithTagsDto
    {
        public required FileContentResult FileContentResult { get; set; }
        public required List<List<TagEntity>> Tags { get; set; }
    }
}