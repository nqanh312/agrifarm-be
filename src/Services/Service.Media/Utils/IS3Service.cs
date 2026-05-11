using Amazon.S3.Model;
using Services.Media.DTOs;

namespace Services.Media.Utils
{
    public interface IS3Service
    {
        Task<GetObjectResponse?> GetFile(string path);
        Task<FileUploadedDto> UploadFile(IFormFile file, string? prefix);
    }
}