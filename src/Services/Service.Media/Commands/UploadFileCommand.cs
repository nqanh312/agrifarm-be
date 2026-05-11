using MediatR;
using Services.Media.Utils;
using SharedDomain.Exceptions;

namespace Service.Media.Commands
{
    public class UploadFileCommand : IRequest<string>
    {
        public IFormFile File { get; set; }
        public string? Prefix { get; set; } = "draft";
    }

    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, string>
    {
        private IS3Service _s3Service;
        public UploadFileCommandHandler(IS3Service s3Service)
        {
            _s3Service = s3Service;
        }

        public async Task<string> Handle(UploadFileCommand request, CancellationToken cancellationToken)
        {
            var rs = await _s3Service.UploadFile(request.File, request.Prefix);
            if (!rs.IsSuccess) throw new BadRequestException();

            return rs.Path;
        }
    }
}
