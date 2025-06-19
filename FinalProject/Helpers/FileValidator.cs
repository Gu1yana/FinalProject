namespace FinalProject.Helpers
{
    public static class FileValidator
    {
        public static bool CheckSize(this IFormFile file, int maxSize)
            => file.Length <= maxSize * 1024 * 1024;

        public static bool CheckType(this IFormFile file, string type = "image")
            => file.ContentType.Contains(type);

    }
}