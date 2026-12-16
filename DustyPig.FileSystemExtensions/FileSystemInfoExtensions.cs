namespace System.IO;

public static class FileSystemInfoExtensions
{
    public static string GetRelativePath(this FileSystemInfo fileSystemInfo, DirectoryInfo relativeTo) => Path.GetRelativePath(relativeTo.FullName, fileSystemInfo.FullName);

    public static string GetRelativePath(this FileSystemInfo fileSystemInfo, string relativeTo) => Path.GetRelativePath(relativeTo, fileSystemInfo.FullName);

    public static bool IsPathFullyQualified(this FileSystemInfo fileSystemInfo) => Path.IsPathFullyQualified(fileSystemInfo.FullName);

    public static bool IsPathRooted(this FileSystemInfo fileSystemInfo) => Path.IsPathRooted(fileSystemInfo.FullName);
}
