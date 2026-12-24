using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

public static class FileInfoExtensions
{
    private static readonly Encoding DEFAULT_ENCODING = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    private static readonly JsonSerializerOptions DEFAULT_SERIALIZER_OPTIONS = new() { WriteIndented = true };

    /// <summary>
    /// Appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    public static void AppendAllBytes(this FileInfo fileInfo, byte[] bytes)
    {
        fileInfo.Directory?.Create();
        File.AppendAllBytes(fileInfo.FullName, bytes);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Asynchronously appends the specified byte array to the end of the file at the given path.
    /// If the file doesn't exist, this method creates a new file. If the operation is canceled, the task will return in a canceled state.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static async Task AppendAllBytesAsync(this FileInfo fileInfo, byte[] bytes, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.AppendAllBytesAsync(fileInfo.FullName, bytes, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }


    /// <summary>
    /// Appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    public static void AppendAllBytes(this FileInfo fileInfo, ReadOnlySpan<byte> bytes)
    {
        fileInfo.Directory?.Create();
        File.AppendAllBytes(fileInfo.FullName, bytes);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Asynchronously appends the specified byte array to the end of the file.
    /// If the file doesn't exist, this method creates a new file. If the operation is canceled, the task will return in a canceled state.
    /// </summary>
    /// <param name="bytes">The bytes to append to the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static async Task AppendAllBytesAsync(this FileInfo fileInfo, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.AppendAllBytesAsync(fileInfo.FullName, bytes, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Appends lines to a file by using a specified encoding, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    /// <param name="contents">The lines to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Defaults to UTF8</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    public static void AppendAllLines(this FileInfo fileInfo, IEnumerable<string> contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.AppendAllLines(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Asynchronously appends lines to a file, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    /// <param name="contents">The lines to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Defaults to UTF8</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None" />.</param>
    /// <returns><see cref="Task"/></returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="File.AppendAllLines(System.String,System.Collections.Generic.IEnumerable{System.String})" />.</remarks>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static async Task AppendAllLinesAsync(this FileInfo fileInfo, IEnumerable<string> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.AppendAllLinesAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Appends the specified string to the file using the specified encoding, creating the file if it does not already exist.
    /// </summary>
    /// <param name="contents">The string to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Default is UTF8</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    public static void AppendAllText(this FileInfo fileInfo, string? contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.AppendAllText(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Asynchronously opens this file or creates the file if it does not already exist, appends the specified string to the file using the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="contents">The string to append to the file.</param>
    /// <param name="encoding">The character encoding to use. Default is UTF8</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static async Task AppendAllTextAsync(this FileInfo fileInfo, string? contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.AppendAllTextAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Appends the specified string to the file, creating the file if it does not already exist.
    /// </summary>
    /// <param name="contents">The characters to write to the file.</param>
    /// <param name="encoding">The encoding to apply to the string.</param>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="encoding"/> is <see langword="null"/>.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <remarks>
    /// Given a string and a file path, this method opens the specified file, appends the string to the end of the file using the specified encoding,
    /// and then closes the file. The file handle is guaranteed to be closed by this method, even if exceptions are raised. The method creates the file
    /// if it doesn't exist, but it doesn't create new directories. Therefore, the value of the path parameter must contain existing directories.
    /// </remarks>
    public static void AppendAllText(this FileInfo fileInfo, ReadOnlySpan<char> contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.AppendAllText(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified string to the file using the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="contents">The characters to append to the file.</param>
    /// <param name="encoding">The character encoding to use.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="CancellationToken.None"/>.</param>
    /// <returns>A task that represents the asynchronous append operation.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is null.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is empty.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is read-only.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a file that is hidden.</exception>
    /// <exception cref="UnauthorizedAccessException"><see cref="FileSystemInfo.FullName"/> specified a directory.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static async Task AppendAllTextAsync(this FileInfo fileInfo, ReadOnlyMemory<char> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.AppendAllTextAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    /// <summary>
    /// Creates, or truncates and overwrites this file, specifying a buffer size
    /// </summary>
    /// <param name="bufferSize">The number of bytes buffered for reads and writes to the file</param>
    /// <returns>A <see cref="FileStream"/> with the specified buffer size that provides read/write access to the file</returns>
    /// <exception cref="UnauthorizedAccessException" />
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="PathTooLongException" />
    /// <exception cref="DirectoryNotFoundException"/>
    /// <exception cref="IOException" />
    /// <exception cref="NotSupportedException" />
    public static FileStream Create(this FileInfo fileInfo, int bufferSize)
    {
        fileInfo.Directory?.Create();
        return File.Create(fileInfo.FullName, bufferSize);
    }

    /// <summary>
    /// Creates or overwrites this file, specifying the buffer size and options that describe how to create or overwrite the file.
    /// </summary>
    /// <param name="bufferSize"></param>
    /// <param name="options"></param>
    /// <returns>A <see cref="FileStream"/> with the specified buffer size</returns>
    /// <exception cref="UnauthorizedAccessException" />
    /// <exception cref="ArgumentException" />
    /// <exception cref="ArgumentNullException" />
    /// <exception cref="PathTooLongException" />
    /// <exception cref="DirectoryNotFoundException"/>
    /// <exception cref="IOException" />
    /// <exception cref="NotSupportedException" />
    public static FileStream Create(this FileInfo fileInfo, int bufferSize, FileOptions options)
    {
        fileInfo.Directory?.Create();
        return File.Create(fileInfo.FullName, bufferSize, options);
    }

    /// <summary>
    /// Tries to permanently delete a file
    /// </summary>
    /// <returns>Returns whether the operation was successful</returns>
    public static bool TryDelete(this FileInfo fileInfo)
    {
        try
        {
            fileInfo.Delete();
            return true;
        }
        catch { }
        return false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> class with the creation mode, read/write and sharing permission, the access other SafeFileHandles can have to the same file, additional file options and the allocation size
    /// </summary>
    /// <param name="mode">One of the enumeration values that determines how to open or create the file. The default value is <see cref="FileMode.Open" /></param>
    /// <param name="access">A bitwise combination of the enumeration values that determines how the file can be accessed. The default value is <see cref="FileAccess.Read" /></param>
    /// <param name="share">A bitwise combination of the enumeration values that determines how the file will be shared by processes. The default value is <see cref="FileShare.Read" /></param>
    /// <param name="options">An object that describes optional <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> parameters to use.</param>
    /// <param name="preallocationSize">The initial allocation size in bytes for the file. A positive value is effective only when a regular file is being created, overwritten, or replaced.
    /// Negative values are not allowed. In other cases (including the default 0 value), it's ignored.</param>
    /// <returns>A <see cref="Microsoft.Win32.SafeHandles.SafeFileHandle" /> instance.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><see cref="FileSystemInfo.FullName"/> is an empty string (""), contains only white space, or contains one or more invalid characters.
    /// -or- <see cref="FileSystemInfo.FullName"/> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in an NTFS environment.
    /// </exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> refers to a non-file device, such as <c>CON:</c>, <c>COM1:</c>, <c>LPT1:</c>, etc. in a non-NTFS environment.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="preallocationSize" /> is negative. 
    /// -or- <paramref name="mode" />, <paramref name="access" />, or <paramref name="share" /> contain an invalid value.</exception>
    /// <exception cref="FileNotFoundException">The file cannot be found, such as when <paramref name="mode" /> is <see cref="FileMode.Truncate" /> or <see cref="FileMode.Open" />, and the file specified by <see cref="FileSystemInfo.FullName"/> does not exist. The file must already exist in these modes.</exception>
    /// <exception cref="IOException">An I/O error, such as specifying <see cref="FileMode.CreateNew" /> when the file specified by <see cref="FileSystemInfo.FullName"/> already exists, occurr
    ///  -or- The disk was full (when <paramref name="preallocationSize" /> was provided and <see cref="FileSystemInfo.FullName"/> was pointing to a regular file).
    ///  -or- The file was too large (when <paramref name="preallocationSize" /> was provided and <see cref="FileSystemInfo.FullName"/> was pointing to a regular file).</exception>
    ///  <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    ///  <exception cref="DirectoryNotFoundException">The specified path is invalid, such as being on an unmapped drive.</exception>
    ///  <exception cref="UnauthorizedAccessException">The <paramref name="access" /> requested is not permitted by the operating system for the specified <see cref="FileSystemInfo.FullName"/>, such as when <paramref name="access" />  is <see cref="FileAccess.Write" /> or <see cref="FileAccess.ReadWrite" /> and the file or directory is set for read-only access.
    /// -or- <see cref="FileOptions.Encrypted" /> is specified for <paramref name="options" />, but file encryption is not supported on the current platform.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length.</exception>
    public static Microsoft.Win32.SafeHandles.SafeFileHandle OpenHandle(this FileInfo fileInfo, FileMode mode = FileMode.Open, FileAccess access = FileAccess.Read, FileShare share = FileShare.Read, FileOptions options = FileOptions.None, long preallocationSize = 0)
    {

        if (mode == FileMode.Append || mode == FileMode.Create || mode == FileMode.CreateNew || mode == FileMode.OpenOrCreate)
            fileInfo.Directory?.Create();
        return File.OpenHandle(fileInfo.FullName, mode, access, share, options, preallocationSize);
    }

    /// <summary>
    /// Opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    /// <returns>A byte array containing the contents of the file.</returns>
    /// <exception cref="ArgumentNullException"> <see cref="FileSystemInfo.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.
    /// 
    /// -or-
    /// 
    /// <see cref="FileSystemInfo.FullName"/> specified a directory.
    /// 
    /// -or-
    /// 
    /// The caller does not have the required permission.</exception>
    /// <exception cref="FileNotFoundException">The file specified in <see cref="FileSystemInfo.FullName"/> was not found.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    public static byte[] ReadAllBytes(this FileInfo fileInfo) => File.ReadAllBytes(fileInfo.FullName);

    /// <summary>
    /// Asynchronously opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous read operation, which wraps the byte array containing the contents of the file.</returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="M:System.IO.File.ReadAllBytes(System.String)" />.</remarks>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static Task<byte[]> ReadAllBytesAsync(this FileInfo fileInfo, CancellationToken cancellationToken = default) => File.ReadAllBytesAsync(fileInfo.FullName, cancellationToken);

    /// <summary>
    /// Opens a file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="encoding">The encoding applied to the contents of the file.</param>
    /// <returns>A string array containing all lines of the file.</returns>
    /// <exception cref="ArgumentNullException"><see cref="FileSystemInfo.FullName"/> is <see langword="null" />.</exception>
    /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. </exception>
    /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
    /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
    /// <exception cref="UnauthorizedAccessException">This operation is not supported on the current platform.
    /// 
    /// -or-
    /// 
    /// <see cref="FileSystemInfo.FullName"/> specified a directory.
    /// 
    /// -or-
    /// 
    /// The caller does not have the required permission.</exception>
    /// <exception cref="FileNotFoundException">The file specified in <see cref="FileSystemInfo.FullName"/> was not found.</exception>
    /// <exception cref="NotSupportedException"><see cref="FileSystemInfo.FullName"/> is in an invalid format.</exception>
    /// <exception cref="System.Security.SecurityException">The caller does not have the required permission.</exception>
    public static string[] ReadAllLines(this FileInfo fileInfo, Encoding? encoding = null) => File.ReadAllLines(fileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    /// <summary>
    /// Asynchronously opens a text file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    /// <param name="encoding">The encoding applied to the contents of the file.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests. The default value is <see cref="P:System.Threading.CancellationToken.None" />.</param>
    /// <returns>A task that represents the asynchronous read operation, which wraps the byte array containing the contents of the file.</returns>
    /// <remarks>This method stores in the task it returns all non-usage exceptions that the method's synchronous counterpart can throw. If an exception is stored into the returned task, that exception will be thrown when the task is awaited. Usage exceptions, such as <see cref="T:System.ArgumentException" />, are still thrown synchronously. For the stored exceptions, see the exceptions thrown by <see cref="M:System.IO.File.ReadAllBytes(System.String)" />.</remarks>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled. This exception is stored into the returned task.</exception>
    public static Task<string[]> ReadAllLinesAsync(this FileInfo fileInfo, Encoding? encoding = null, CancellationToken cancellationToken = default) => File.ReadAllLinesAsync(fileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public static string ReadAllText(this FileInfo fileInfo, Encoding? encoding = null) => File.ReadAllText(fileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    public static Task<string> ReadAllTextAsync(this FileInfo fileInfo, Encoding? encoding = null, CancellationToken cancellationToken = default) => File.ReadAllTextAsync(fileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public static IEnumerable<string> ReadLines(this FileInfo fileInfo, Encoding? encoding = null) => File.ReadLines(fileInfo.FullName, encoding ?? DEFAULT_ENCODING);

    public static IAsyncEnumerable<string> ReadLinesAsync(this FileInfo fileInfo, Encoding? encoding = null, CancellationToken cancellationToken = default) =>
        File.ReadLinesAsync(fileInfo.FullName, encoding ?? DEFAULT_ENCODING, cancellationToken);

    public static void WriteAllBytes(this FileInfo fileInfo, byte[] bytes)
    {
        fileInfo.Directory?.Create();
        File.WriteAllBytes(fileInfo.FullName, bytes);
        fileInfo.Refresh();
    }

    public static async Task WriteAllBytesAsync(this FileInfo fileInfo, byte[] bytes, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.WriteAllBytesAsync(fileInfo.FullName, bytes, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    public static void WriteAllBytes(this FileInfo fileInfo, ReadOnlySpan<byte> bytes)
    {
        fileInfo.Directory?.Create();
        File.WriteAllBytes(fileInfo.FullName, bytes);
        fileInfo.Refresh();
    }

    public static async Task WriteAllBytes(this FileInfo fileInfo, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.WriteAllBytesAsync(fileInfo.FullName, bytes, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    public static void WriteAllLines(this FileInfo fileInfo, IEnumerable<string> contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.WriteAllLines(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    public static async Task WriteAllLinesAsync(this FileInfo fileInfo, IEnumerable<string> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.WriteAllLinesAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    public static void WriteAllText(this FileInfo fileInfo, string? contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.WriteAllText(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    public static void WriteAllText(this FileInfo fileInfo, ReadOnlySpan<char> contents, Encoding? encoding = null)
    {
        fileInfo.Directory?.Create();
        File.WriteAllText(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING);
        fileInfo.Refresh();
    }

    public static async Task WriteAllTextAsync(this FileInfo fileInfo, ReadOnlyMemory<char> contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.WriteAllTextAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }

    public static async Task WriteAllTextAsync(this FileInfo fileInfo, string? contents, Encoding? encoding = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await File.WriteAllTextAsync(fileInfo.FullName, contents, encoding ?? DEFAULT_ENCODING, cancellationToken).ConfigureAwait(false);
        fileInfo.Refresh();
    }




    public static T? ReadJson<T>(this FileInfo fileInfo, JsonSerializerOptions? options = null)
    {
        using var stream = fileInfo.OpenRead();
        return JsonSerializer.Deserialize<T>(stream, options ?? DEFAULT_SERIALIZER_OPTIONS);
    }

    public static async ValueTask<T?> ReadJsonAsync<T>(this FileInfo fileInfo, JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        await using var stream = fileInfo.OpenRead();
        return await JsonSerializer.DeserializeAsync<T>(stream, options ?? DEFAULT_SERIALIZER_OPTIONS, cancellationToken).ConfigureAwait(false);
    }

    public static void WriteJson(this FileInfo fileInfo, object value, JsonSerializerOptions? options = null)
    {
        fileInfo.Directory?.Create();
        using (var stream = File.Create(fileInfo.FullName))
        {
            JsonSerializer.Serialize(stream, value, options ?? DEFAULT_SERIALIZER_OPTIONS);
        }
        fileInfo.Refresh();
    }


    public static async Task WriteJsonAsync(this FileInfo fileInfo, object value, JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        fileInfo.Directory?.Create();
        await using (var stream = File.Create(fileInfo.FullName))
        {
            await JsonSerializer.SerializeAsync(stream, value, options ?? DEFAULT_SERIALIZER_OPTIONS, cancellationToken).ConfigureAwait(false);
        }
        fileInfo.Refresh();
    }


    public static void Truncate(this FileInfo fileInfo)
    {
        fileInfo.Directory?.Create();
        new FileStream(fileInfo.FullName, FileMode.Create).Dispose();
        fileInfo.Refresh();
    }


    public static void Touch(this FileInfo fileInfo, DateTime? dt = null)
    {
        fileInfo.Directory?.Create();
        fileInfo.Refresh();
        if (!fileInfo.Exists)
        {
            new FileStream(fileInfo.FullName, FileMode.Create).Dispose();
            if (dt is null)
                return;
        }

        dt ??= DateTime.Now;
        fileInfo.CreationTime = dt.Value;
        fileInfo.LastWriteTime = dt.Value;
        fileInfo.LastAccessTime = dt.Value;
        fileInfo.Refresh();
    }


    public static bool TryTouch(this FileInfo fileInfo, DateTime? dateTime = null)
    {
        try
        {
            fileInfo.Touch(dateTime);
            return true;
        }
        catch { }
        return false;
    }


    /// <summary>
    /// Returns a new <see cref="FileInfo"/> with the new <paramref name="newExtension"/>. This does NOT modify files on disk
    /// </summary>
    public static FileInfo ChangeExtension(this FileInfo fileInfo, string newExtension) => new(Path.ChangeExtension(fileInfo.FullName, newExtension));

    /// <summary>
    /// Returns a new <see cref="FileInfo"/> with the new <paramref name="newName"/>. This does NOT modify files on disk
    /// </summary>
    public static FileInfo ChangeFilename(this FileInfo fileInfo, string newName)
    {
        if (fileInfo.Directory is null)
            return new FileInfo(newName);
        return new(Path.Combine(fileInfo.Directory!.FullName, newName));
    }

    public static string GetFilenameWithoutExtension(this FileInfo fileInfo) => Path.GetFileNameWithoutExtension(fileInfo.Name);

    public static bool IsFileLocked(this FileInfo fileInfo)
    {
        fileInfo.Refresh();
        if (!fileInfo.Exists)
            return false;

        try
        {
            fileInfo.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None).Dispose();
            return false;
        }
        catch
        {
            return true;
        }
    }


    public static void CopyTo(this FileInfo fileInfo, FileInfo dest, bool overwrite)
    {
        if (fileInfo.FullName == dest.FullName)
            return;

        dest.Directory?.Create();
        fileInfo.CopyTo(dest.FullName, overwrite);
        dest.Refresh();
    }

    public static void MoveTo(this FileInfo fileInfo, FileInfo dest, bool overwrite)
    {
        if (fileInfo.FullName == dest.FullName)
            return;

        dest.Directory?.Create();
        fileInfo.MoveTo(dest.FullName, overwrite);
        dest.Refresh();
    }




    public static byte[] ComputeHash(this FileInfo fileInfo, HashAlgorithm hashAlgorithm)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan
        };
        using var fs = new FileStream(fileInfo.FullName, options);

        return hashAlgorithm.ComputeHash(fs);
    }

    public static string ComputeHashString(this FileInfo fileInfo, HashAlgorithm hashAlgorithm)
    {
        var hash = fileInfo.ComputeHash(hashAlgorithm);
        return Convert.ToHexStringLower(hash);
    }

    public static async Task<byte[]> ComputeHashAsync(this FileInfo fileInfo, HashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var options = new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.SequentialScan | FileOptions.Asynchronous
        };

        var fs = new FileStream(fileInfo.FullName, options);
        await using (fs.ConfigureAwait(false))
        {
            return await hashAlgorithm.ComputeHashAsync(fs, cancellationToken).ConfigureAwait(false);
        }
    }

    public static async Task<string> ComputeHashStringAsync(this FileInfo fileInfo, HashAlgorithm hashAlgorithm, CancellationToken cancellationToken = default)
    {
        var hash = await fileInfo.ComputeHashAsync(hashAlgorithm, cancellationToken).ConfigureAwait(false);
        return Convert.ToHexStringLower(hash);
    }


    public static byte[] ComputeMD5Hash(this FileInfo fileInfo)
    {
        using var alg = MD5.Create();
        return fileInfo.ComputeHash(alg);
    }

    public static string ComputeMD5HashString(this FileInfo fileInfo)
    {
        using var alg = MD5.Create();
        return fileInfo.ComputeHashString(alg);
    }

    public static async Task<byte[]> ComputeMD5Async(this FileInfo fileInfo, CancellationToken cancellationToken = default)
    {
        using var alg = MD5.Create();
        return await fileInfo.ComputeHashAsync(alg, cancellationToken).ConfigureAwait(false);
    }

    public static async Task<string> ComputeMD5StringAsync(this FileInfo fileInfo, CancellationToken cancellationToken = default)
    {
        using var alg = MD5.Create();
        return await fileInfo.ComputeHashStringAsync(alg, cancellationToken).ConfigureAwait(false);
    }


    public static byte[] ComputeSHA256Hash(this FileInfo fileInfo)
    {
        using var alg = SHA256.Create();
        return fileInfo.ComputeHash(alg);
    }

    public static string ComputeSHA256HashString(this FileInfo fileInfo)
    {
        using var alg = SHA256.Create();
        return fileInfo.ComputeHashString(alg);
    }
    
    
    public static async Task<byte[]> ComputeSHA256HashAsync(this FileInfo fileInfo, CancellationToken cancellationToken = default)
    {
        using var alg = SHA256.Create();
        return await fileInfo.ComputeHashAsync(alg, cancellationToken).ConfigureAwait(false);
    }

    public static async Task<string> ComputeSHA256HashStringAsync(this FileInfo fileInfo, CancellationToken cancellationToken = default)
    {
        using var alg = SHA256.Create();
        return await fileInfo.ComputeHashStringAsync(alg, cancellationToken).ConfigureAwait(false);
    }

    public static async Task CopyToAsync(this FileInfo fileInfo, FileInfo destFile, IProgress<AsyncCopyProgress>? progress = null, bool overwrite = false, CancellationToken cancellationToken = default)
    {
        if (fileInfo.FullName == destFile.FullName)
            return;

        bool deleteOnFail = false;
        try
        {
            DateTime started = DateTime.Now;

            //Ensure dest dir
            destFile.Directory?.Create();

            //open the source
            await using var srcStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);

            //create the destination file stream
            var options = new FileStreamOptions
            {
                Mode = overwrite ? FileMode.Create : FileMode.CreateNew,
                Access = FileAccess.Write,
                Options = FileOptions.Asynchronous | FileOptions.SequentialScan,
                BufferSize = 4096,
                PreallocationSize = fileInfo.Length,
                Share = FileShare.None
            };
            await using var dstStream = new FileStream(destFile.FullName, options);
            deleteOnFail = true;

            //copy

            var buffer = new byte[4096];
            long totalRead = 0;
            long totalLength = fileInfo.Length;
            while (true)
            {
                int read = await srcStream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
                if (read < 1)
                    break;

                await dstStream.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                totalRead += read;
                progress?.Report(new AsyncCopyProgress(totalRead, totalLength, started));
            }
        }
        catch
        {
            //delete if failed
            if (deleteOnFail)
                destFile.TryDelete();
            throw;
        }
        finally
        {
            destFile.Refresh();
        }
    }
}
