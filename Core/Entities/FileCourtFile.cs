namespace be.kip.Core.Entities
{
    public class FileCourtFile : BaseEntity
    {
        public Guid FileId { get; set; }
        public DecisionFile File { get; set; } = null!;
        public Guid CourtId { get; set; }
        public CourtFile Court { get; set; } = null!;
    }
}