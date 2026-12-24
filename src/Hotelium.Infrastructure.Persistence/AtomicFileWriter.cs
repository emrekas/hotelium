using System;
using System.IO;

namespace Hotelium.Infrastructure.Persistence
{
    internal static class AtomicFileWriter
    {
        public static void WriteAllBytesAtomic(string targetPath, byte[] bytes, bool rotateBackup)
        {
            if (string.IsNullOrWhiteSpace(targetPath))
            {
                throw new ArgumentException("Target path must not be empty.", nameof(targetPath));
            }

            if (bytes == null || bytes.Length == 0)
            {
                throw new ArgumentException("Refusing to atomically write empty content.", nameof(bytes));
            }

            string? directory = Path.GetDirectoryName(targetPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = targetPath + ".tmp";
            try
            {
                using (var stream = new FileStream(
                    tempPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    FileOptions.WriteThrough))
                {
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(flushToDisk: true);
                }

                long writtenLength = new FileInfo(tempPath).Length;
                if (writtenLength != bytes.Length)
                {
                    throw new IOException(
                        $"Temporary file length mismatch for '{tempPath}': expected {bytes.Length}, got {writtenLength}.");
                }

                if (File.Exists(targetPath))
                {
                    string? backupPath = rotateBackup ? targetPath + ".bak" : null;
                    File.Replace(tempPath, targetPath, backupPath, ignoreMetadataErrors: true);
                }
                else
                {
                    File.Move(tempPath, targetPath);
                }
            }
            catch
            {
                TryDeleteFile(tempPath);
                throw;
            }
        }

        public static void CleanupOrphanTempFiles(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
            {
                return;
            }

            try
            {
                string[] tempFiles = Directory.GetFiles(directory, "*.tmp", SearchOption.TopDirectoryOnly);
                for (int i = 0; i < tempFiles.Length; i++)
                {
                    TryDeleteFile(tempFiles[i]);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        public static void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
