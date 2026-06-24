using JobClick.Application.Common.Models;

namespace JobClick.Api.Infrastructure;

public static class FormFileExtensions
{
    public static UploadedFile ToUploadedFile(this IFormFile file)
    {
        return new UploadedFile(
            Content: file.OpenReadStream(),
            FileName: file.FileName,
            Length: file.Length,
            ContentType: file.ContentType);
    }
}
