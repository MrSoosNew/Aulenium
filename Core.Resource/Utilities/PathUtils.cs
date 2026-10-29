namespace Core.Resource.Utilities
{
    public static class PathUtils
    {
        public static string Combine(params string[] parts)
        {
            return string.Join("/", parts
                .Where(p => !string.IsNullOrEmpty(p))
                .Select(p => p.Trim('/', '\\')));
        }

        public static string Normalize(string path)
        {
            return path.Replace('\\', '/');
        }

        public static string GetRelativePath(string basePath, string fullPath)
        {
            var normalizedBase = Normalize(basePath).TrimEnd('/');
            var normalizedFull = Normalize(fullPath);

            if (!normalizedFull.StartsWith(normalizedBase))
                return fullPath;

            return normalizedFull[(normalizedBase.Length + 1)..];
        }

        public static string GetFileName(string path)
        {
            if (string.IsNullOrEmpty(path))
                return "";

            var normalized = Normalize(path).TrimEnd('/');
            var lastIndex = normalized.LastIndexOf('/');

            return lastIndex >= 0 ? normalized[(lastIndex + 1)..] : normalized;
        }

        public static string GetFileNameWithoutExtension(string path)
        {
            var fileName = GetFileName(path);
            if (string.IsNullOrEmpty(fileName))
                return "";

            var dotIndex = fileName.LastIndexOf('.');
            return dotIndex > 0 ? fileName[..dotIndex] : fileName;
        }

        public static string GetExtension(string path)
        {
            var fileName = GetFileName(path);
            if (string.IsNullOrEmpty(fileName))
                return "";

            var dotIndex = fileName.LastIndexOf('.');
            return dotIndex >= 0 ? fileName[dotIndex..] : "";
        }

        public static string AddExtension(string path, string extension)
        {
            return Path.ChangeExtension(path, extension);
        }
    }
}