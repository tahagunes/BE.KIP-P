using System.IO;
using System.Threading.Tasks;
using be.kip.Application.Service;

namespace be.kip.Application.Service.Interfaces
{
    public interface IPdfReaderService
    {
        Task<PdfDecisionInfo> ExtractDecisionInfoAsync(Stream pdfStream);
    }
}
