using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FinalProject.ViewModels.CloudinaryViewModels;
using System.Net;

namespace FinalProject.Services
{
    public class CloudinaryService
    {
        private readonly IConfiguration _configuration;
        private readonly CloudinaryOptionsVM _optionsDto;
        private readonly Cloudinary _cloudinary = null!;
        public CloudinaryService(IConfiguration configuration)
        {
            _configuration = configuration;
            _optionsDto = _configuration.GetSection("CloudinarySettings").Get<CloudinaryOptionsVM>() ?? new();

            var myAccount= new Account { ApiKey = _optionsDto.ApiKey, ApiSecret = _optionsDto.ApiSecret, Cloud = _optionsDto.CloudName };

            _cloudinary = new Cloudinary(myAccount);
            _cloudinary.Api.Secure = true;
        }
        public async Task<string> FileCreateAsync(IFormFile file)
        {
            string fileName = string.Concat(Guid.NewGuid(), Path.GetExtension(file.FileName));
            string extension = Path.GetExtension(file.FileName).ToLower();

            if (file.Length > 0)
            {
                using var stream = file.OpenReadStream();

                UploadResult uploadResult;

                if (extension == ".jpg" || extension == ".jpeg" || extension==".webp" || extension == ".png" || extension == ".gif")
                {
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(fileName, stream),
                        Folder = "FinalProject"
                    };
                    uploadResult = await _cloudinary.UploadAsync(uploadParams);
                }
                else if (extension == ".mp4" || extension == ".mov" || extension == ".avi")
                {
                    var uploadParams = new VideoUploadParams
                    {
                        File = new FileDescription(fileName, stream),
                        Folder = "FinalProject"
                    };
                    uploadResult = await _cloudinary.UploadAsync(uploadParams);
                }
                else
                {
                    throw new Exception("Unsupported file format.");
                }

                return uploadResult.SecureUrl?.ToString() ?? throw new Exception("Upload failed or no URL returned.");
            }

            throw new Exception("File is empty.");
        }

        public async Task<bool> FileDeleteAsync(string filePath)
        {
            try
            {
                string publicIdWithExtension = filePath.Substring(filePath.LastIndexOf("FinalProject"));
                string publicId = publicIdWithExtension.Substring(0, publicIdWithExtension.LastIndexOf('.'));

                var deleteParams = new DelResParams()
                {
                    PublicIds = new List<string> { publicId },
                    Type = "upload",
                    ResourceType = ResourceType.Auto
                };
                var result = await _cloudinary.DeleteResourcesAsync(deleteParams);

                return result.StatusCode == HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}