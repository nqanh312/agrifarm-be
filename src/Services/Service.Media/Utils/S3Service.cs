using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Services.Media.DTOs;

namespace Services.Media.Utils
{
    public class S3Service : IS3Service
    {
        private readonly IAmazonS3 _s3Client;
        private const string _path = "s3.ap-south-1.amazonaws.com";
        private const string _defaultBucket = "af-public-65";
        


        public S3Service(IAmazonS3 s3Client, IConfiguration configuration)
        {
            
            _s3Client = s3Client;
            //var credent = new BasicAWSCredentials(ID,Key);
            

        }

        public async Task<FileUploadedDto> UploadFile(IFormFile file, string? prefix)
        {
            var extension = Path.GetExtension(file.FileName);
            var shorted = DateTime.Now.Ticks.ToString();
            var name = $"{Guid.NewGuid().ToString()[..13]}_{shorted}{extension}";
            var key = string.IsNullOrEmpty(prefix) ? file.FileName : $"{prefix?.TrimEnd('/')}/{name}";
            try
            {
                var request = new PutObjectRequest()
                {
                    BucketName = _defaultBucket,
                    Key = key,
                    InputStream = file.OpenReadStream()
                };
                request.Metadata.Add("Content-Type", file.ContentType);
                var rs = await _s3Client.PutObjectAsync(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                return new()
                {
                    IsSuccess = false,
                };
            }


            return new()
            {
                IsSuccess = true,
                Path = key,
            };
        }

        public async Task<GetObjectResponse?> GetFile(string path)
        {
            GetObjectResponse s3Object = null;
            try
            {
                s3Object = await _s3Client.GetObjectAsync(_defaultBucket, path);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);

            }
            return s3Object;
        }

    }
}
