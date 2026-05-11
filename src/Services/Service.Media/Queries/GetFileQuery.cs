using Amazon.S3.Model;
using MediatR;
using Services.Media.Utils;

namespace Service.Media.Queries
{
    public class GetFileQuery: IRequest<GetObjectResponse>
    {
        public string Path { get; set; }
    }

    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, GetObjectResponse>
    {
        private IS3Service _s3Service;

        public GetFileQueryHandler(IS3Service s3Service)
        {
            _s3Service = s3Service;
        }

        public async Task<GetObjectResponse> Handle(GetFileQuery request, CancellationToken cancellationToken)
        {
            var rs = await _s3Service.GetFile(request.Path);
            
            return rs;
        }
    }
}
