using MediatR;
using Services.Media.Utils;
using SharedDomain.Exceptions;

namespace Service.Media.Commands
{
    public class UploadFilesBatchCommand : IRequest<List<string>>
    {
        public IFormFile[] Files { get; set; }
        public string? Prefix { get; set; } = "draft";
    }

    public class UploadFilesBatchCommandHandler : IRequestHandler<UploadFilesBatchCommand, List<string>>
    {
        private IS3Service _s3Service;
        private IMediator _mediator;
        public UploadFilesBatchCommandHandler(IS3Service s3Service, IMediator mediator)
        {
            _s3Service = s3Service;
            _mediator = mediator;
        }

        public async Task<List<string>> Handle(UploadFilesBatchCommand request, CancellationToken cancellationToken)
        {
            List<string> paths = new();

            foreach(var file in request.Files)
            {
                var str = await _mediator.Send(new UploadFileCommand
                {
                    File = file,
                    Prefix = request.Prefix,
                });
                paths.Add(str);
            }

            await Task.CompletedTask;

            return paths;
        }
    }
}
