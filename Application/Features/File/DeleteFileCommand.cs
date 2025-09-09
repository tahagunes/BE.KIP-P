using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using be.kip.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace be.kip.Application.Features.File
{
    public class DeleteFileCommand : IRequest<IActionResult>
    {
        public Guid Id { get; set; }
    }
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, IActionResult>
    {
        private readonly IFileManager _fileManager;

        public DeleteFileCommandHandler(IFileManager fileManager)
        {
            _fileManager = fileManager;
        }

        public async Task<IActionResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            return await _fileManager.DeleteFileAsync(request);
        }
    }
}