using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

public static class DirectoryInfoExtensions
{
    public static DirectoryInfo ToDirectoryInfo(this Environment.SpecialFolder specifalFolder) => new DirectoryInfo(Environment.GetFolderPath(specifalFolder));

    public static DirectoryInfo ToDirectoryInfo(this Environment.SpecialFolder specialFolder, Environment.SpecialFolderOption specialFolderOption) => new DirectoryInfo(Environment.GetFolderPath(specialFolder, specialFolderOption));


    /// <summary>
    /// Uses Process.Start("explorer.exe", "<see cref="FileSystemInfo.FullName"/>");
    /// </summary>
    [SupportedOSPlatform("windows")]
    public static void OpenInExplorer(this DirectoryInfo directoryInfo)
    {
        if (OperatingSystem.IsWindows())
            Process.Start("explorer.exe", $"\"{directoryInfo.FullName}\"");
    }


    

    /// <summary>
    /// Ensures the directory exists and sets the date/time
    /// </summary>
    /// <param name="dateTime">The date/time to use. If not specified, the current system time is used</param>
    /// <param name="recursive">Whether to set the date/time on all sub directories and files</param>
    public static void Touch(this DirectoryInfo directoryInfo, DateTime? dateTime = null, bool recursive = false)
    {
        directoryInfo.Refresh();
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
            if (recursive == false && dateTime is null)
                return;
        }

        dateTime ??= DateTime.Now;
        if (recursive)
            foreach (var fsi in directoryInfo.EnumerateFileSystemInfos("*", SearchOption.AllDirectories))
            {
                fsi.CreationTime = dateTime.Value;
                fsi.LastWriteTime = dateTime.Value;
                fsi.LastAccessTime = dateTime.Value;
            }

        directoryInfo.CreationTime = dateTime.Value;
        directoryInfo.LastWriteTime = dateTime.Value;
        directoryInfo.LastAccessTime = dateTime.Value;
    }

    /// <summary>
    /// Tries to ensure the directory exists and sets the date/time
    /// </summary>
    /// <returns>Wheather or not the operation was successful</returns>
    /// <param name="dateTime">The date/time to use. If not specified, the current system time is used</param>
    /// <param name="recursive">Whether to set the date/time on all sub directories and files</param>
    public static bool TryTouch(this DirectoryInfo directofyInfo, DateTime? dateTime = null, bool recursive = false)
    {
        try
        {
            directofyInfo.Touch(dateTime, recursive);
            return true;
        }
        catch { }
        return false;
    }

    /// <summary>
    /// Returns a new <see cref="DirectoryInfo"/> without creating the directories
    /// </summary>
    public static DirectoryInfo ChildDirectory(this DirectoryInfo directoryInfo, params string[] parts)
    {
        var partsLst = parts.ToList();
        partsLst.Insert(0, directoryInfo.FullName);
        return new DirectoryInfo(Path.Combine([.. partsLst]));
    }

    /// <summary>
    /// Returns a new <see cref="FileInfo"/> without creating the file
    /// </summary>
    public static FileInfo ChildFile(this DirectoryInfo directoryInfo, params string[] parts)
    {
        var partsLst = parts.ToList();
        partsLst.Insert(0, directoryInfo.FullName);
        return new FileInfo(Path.Combine([.. partsLst]));
    }


    /// <summary>
    /// Tries to delete this instance of a <see cref="DirectoryInfoEx"/>, specifying whether to delete subdirectories and files.
    /// </summary>
    /// <param name="recursive">true to delete this directory, its sub directories, and all files; otherwise, false</param>
    /// <returns>Whether the operation succeeded</returns>
    public static bool TryDelete(this DirectoryInfo directofyInfo, bool recursive = false)
    {
        try
        {
            directofyInfo.Delete(recursive);
            return true;
        }
        catch { }

        return false;
    }

    /// <summary>
    /// Deletes all empty folders in the sub-tree this directory
    /// </summary>
    public static void DeleteEmptyDirectories(this DirectoryInfo directoryInfo, bool keepRoot = false)
    {
        //Core only deletes dir when depth = 0, so pass 1 when keepRoot = true
        DeleteEmptyDirectoriesCore(directoryInfo, (ulong)(keepRoot ? 1 : 0));
    }

    private static void DeleteEmptyDirectoriesCore(DirectoryInfo parentDir, ulong depth)
    {
        parentDir.Refresh();
        if (!parentDir.Exists)
            return;

        foreach (var childDir in parentDir.GetDirectories())
        {
            DeleteEmptyDirectoriesCore(childDir, depth + 1);
            childDir.TryDelete(false);
        }

        if (depth == 0)
            parentDir.TryDelete(false);
    }


    /// <summary>
    /// Returns a <see cref="FileInfo"/> that does not exist yet within this directory
    /// </summary>
    /// <param name="ext">Optional filename extension. Defaults to .tmp</param>
    /// <returns><see cref="FileInfo"/></returns>
    public static FileInfo GetUniqueFileName(this DirectoryInfo directoryInfo, string ext = ".tmp")
    {
        if (string.IsNullOrWhiteSpace(ext))
            ext = ".tmp";

        if (!ext.StartsWith('.'))
            ext = '.' + ext;

        while (true)
        {
            var ret = directoryInfo.ChildFile(Guid.NewGuid().ToString("N").ToLower() + ext);
            if (!ret.Exists)
                return ret;
        }
    }

    /// <summary>
    /// Returns a <see cref="DirectoryInfo"/> that does not exist yet within this directory
    /// </summary>
    /// <returns><see cref="DirectoryInfo"/></returns>
    public static DirectoryInfo GetUniqueDirectoryName(this DirectoryInfo directoryInfo)
    {
        while (true)
        {
            var ret = directoryInfo.ChildDirectory(Guid.NewGuid().ToString("N").ToLower());
            if (!ret.Exists)
                return ret;
        }
    }


    /// <summary>
    /// Sometimes the built in <see cref="DirectoryInfo.EnumerateFiles(string, SearchOption)"/> can fail, for example on an Rclone mount when <see cref="SearchOption.AllDirectories"/> is specified. 
    /// This tries to fix that.
    /// </summary>
    public static IEnumerable<FileInfo> AlternativeEnumerateFiles(this DirectoryInfo directoryInfo, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        directoryInfo.Refresh();
        if (!directoryInfo.Exists)
            yield break;

        var q = new Queue<DirectoryInfo>();
        q.Enqueue(directoryInfo);

        while (q.TryDequeue(out var curDir))
        {
            //To catch and skip scanning errors,
            //Hold a list of things to yield return outside of the try/catch block
            //Not true enumerating, but it works
            List<FileInfo> files = [];
            try
            {
                curDir.Refresh();

                if (searchOption == SearchOption.AllDirectories)
                    foreach (var subDir in curDir.GetDirectories())
                        q.Enqueue(subDir);

                files.AddRange(curDir.GetFiles(searchPattern));
            }
            catch { }

            foreach (var file in files)
                yield return file;
        }
    }


    /// <summary>
    /// Sometimes the built in <see cref="DirectoryInfo.EnumerateDirectories(string, SearchOption)"/> can fail, for example on an Rclone mount when <see cref="SearchOption.AllDirectories"/> is specified. This tries to fix that
    /// </summary>
    public static IEnumerable<DirectoryInfo> AlternativeEnumerateDirectories(this DirectoryInfo directoryInfo, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        directoryInfo.Refresh();
        if (!directoryInfo.Exists)
            yield break;

        var q = new Queue<DirectoryInfo>();
        q.Enqueue(directoryInfo);

        while (q.TryDequeue(out var curDir))
        {
            //To catch and skip scanning errors,
            //Hold a list of things to yield return outside of the try/catch block
            //Not true enumerating, but it works
            List<DirectoryInfo> dirs = [];
            try
            {
                curDir.Refresh();

                if (searchOption == SearchOption.AllDirectories)
                    foreach (var subDir in curDir.GetDirectories())
                        q.Enqueue(subDir);

                dirs.AddRange(curDir.GetDirectories(searchPattern));
            }
            catch { }

            foreach (var subDir in dirs)
                yield return subDir;
        }
    }

    /// <summary>
    /// Sometimes the built in <see cref="DirectoryInfo.EnumerateFileSystemInfos(string, SearchOption)"/> can fail, for example on an Rclone mount when <see cref="SearchOption.AllDirectories"/> is specified. This tries to fix that
    /// </summary>
    public static IEnumerable<FileSystemInfo> AlternativeEnumerateFileSystemInfos(this DirectoryInfo directoryInfo, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        directoryInfo.Refresh();
        if (!directoryInfo.Exists)
            yield break;

        var q = new Queue<DirectoryInfo>();
        q.Enqueue(directoryInfo);

        while (q.TryDequeue(out var curDir))
        {
            //To catch and skip scanning errors,
            //Hold a list of things to yield return outside of the try/catch block
            //Not true enumerating, but it works
            List<FileSystemInfo> fsos = [];
            try
            {
                curDir.Refresh();

                if (searchOption == SearchOption.AllDirectories)
                    foreach (var subDir in curDir.GetDirectories())
                        q.Enqueue(subDir);

                fsos.AddRange(curDir.GetFileSystemInfos(searchPattern));
            }
            catch { }

            foreach (var fso in fsos)
                yield return fso;
        }
    }

    /// <summary>
    /// Moves a <see cref="DirectoryInfo"/> instance and its contents to a new path
    /// </summary>
    public static void MoveTo(this DirectoryInfo directoryInfo, DirectoryInfo destDir)
    {
        destDir.Parent?.Create();
        directoryInfo.MoveTo(destDir.FullName);
    }

    /// <summary>
    /// Copies this directory and all it's contents asynchronously to a new location, then deletes the old file. Useful for copying across drives where a move is not atomic
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="progress">Optional progress to monitor</param>
    /// <param name="overwrite">Whether to overwrite files in the destination</param>
    /// <param name="cancellationToken">Token that can cancel the operation</param>
    /// <returns><see cref="Task"/></returns>
    public static Task MoveToAsync(this DirectoryInfo directoryInfo, string destDir, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default) =>
        CopyToCoreAsync(directoryInfo, new DirectoryInfo(destDir), progress, overwrite, true, cancellationToken);


    /// <summary>
    /// Copies this directory and all it's contents asynchronously to a new location, then deletes the old file. Useful for copying across drives where a move is not atomic
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="progress">Optional progress to monitor</param>
    /// <param name="overwrite">Whether to overwrite existing files in the destination</param>
    /// <param name="cancellationToken">Token that can cancel the operation</param>
    /// <returns><see cref="Task"/></returns>
    public static Task MoveToAsync(this DirectoryInfo directoryInfo, DirectoryInfo destDir, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default) =>
        CopyToCoreAsync(directoryInfo, destDir, progress, overwrite, true, cancellationToken);

    /// <summary>
    /// Copies all files in this directory to a new location
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="overwriteFiles">Whether to overwrite files in the destination</param>
    public static void CopyTo(this DirectoryInfo directoryInfo, DirectoryInfo destDir, bool overwriteFiles)
    {
        foreach (var file in directoryInfo.EnumerateFiles("*", SearchOption.AllDirectories))
        {
            var relPath = file.GetRelativePath(directoryInfo);
            var destFile = destDir.ChildFile(relPath);
            file.Directory?.Create();
            file.CopyTo(destFile, overwriteFiles);
        }
    }

    /// <summary>
    /// Copies all files in this directory to a new location
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="overwriteFiles">Whether to overwrite files in the destination</param>
    public static void CopyTo(this DirectoryInfo directoryInfo, string destDir, bool overwriteFiles) => directoryInfo.CopyTo(new DirectoryInfo(destDir), overwriteFiles);


    /// <summary>
    /// Copies this directory and all it's contents asynchronously to a new location
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="progress">Optional progress to monitor</param>
    /// <param name="overwrite">Whether to overwrite existing files in the destination</param>
    /// <param name="cancellationToken">Token that can cancel the operation</param>
    /// <returns><see cref="Task"/></returns>
    public static Task CopyToAsync(this DirectoryInfo directoryInfo, string destDir, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default) =>
        CopyToCoreAsync(directoryInfo, new DirectoryInfo(destDir), progress, overwrite, false, cancellationToken);


    /// <summary>
    /// Copies this directory and all it's contents asynchronously to a new location
    /// </summary>
    /// <param name="destDir">Destination directory</param>
    /// <param name="progress">Optional progress to monitor</param>
    /// <param name="overwrite">Whether to overwrite existing files in the destination</param>
    /// <param name="cancellationToken">Token that can cancel the operation</param>
    /// <returns><see cref="Task"/></returns>
    public static Task CopyToAsync(this DirectoryInfo directoryInfo, DirectoryInfo destDir, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default) =>
        CopyToCoreAsync(directoryInfo, destDir, progress, overwrite, false, cancellationToken);



    private static async Task CopyToCoreAsync(DirectoryInfo directoryInfo, DirectoryInfo destDir, IProgress<AsyncCopyProgress>? progress, bool overwrite, bool moveMode, CancellationToken cancellationToken)
    {
        var lst = new List<KeyValuePair<FileInfo, FileInfo>>();
        long totalBytes = 0;
        long totalBytesCopied = 0;

        await Task.Run(() =>
        {
            foreach (var file in directoryInfo.EnumerateFiles("*", SearchOption.AllDirectories))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var relPath = file.GetRelativePath(directoryInfo);
                var destFile = destDir.ChildFile(relPath);
                if (!overwrite && destFile.Exists)
                    throw new IOException($"File already exists: {destFile.FullName}");
                lst.Add(new KeyValuePair<FileInfo, FileInfo>(file, destFile));
                totalBytes += file.Length;
            }
        }, cancellationToken).ConfigureAwait(false);

        NonUIProgress<AsyncCopyProgress>? subProgress = null;
        if (progress != null)
        {
            var started = DateTime.Now;
            subProgress = new NonUIProgress<AsyncCopyProgress>(p => progress.Report(new AsyncCopyProgress(totalBytesCopied + p.BytesCopied, totalBytes, started)));
        }

        foreach (var file in lst)
        {
            await file.Key.CopyToAsync(file.Value, subProgress, overwrite, cancellationToken).ConfigureAwait(false);
            totalBytesCopied += file.Key.Length;
            if (moveMode)
                file.Key.TryDelete();
        }

        if (moveMode)
            directoryInfo.DeleteEmptyDirectories(false);
    }
}
