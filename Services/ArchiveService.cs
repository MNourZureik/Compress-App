using Compresion_RAR.Algorithms;
using Compresion_RAR.Services;
using Compresion_RAR.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Compresion_RAR.Helpers
{
    class ArchiveService
    {
        private const string Magic = "MHAR";

        // Compress Multi Files Choosen To Archive.mhar
        public static async Task<double> CreateMultiArchiveAsync(
            string[] inputPaths,
            string archivePath,
            ProgressWindow pw,
            Algorithm SelectedAlgorithm,
            IProgress<int> progress = null,
            CancellationToken ct = default)
        {
            List<(string name, string tempFile, long length)> entries = new List<(string name, string tempFile, long length)>();
            for (int i = 0; i < inputPaths.Length; i++)
            {
                ct.ThrowIfCancellationRequested();
                string input = inputPaths[i];
                string temp = Path.GetTempFileName();

                await FileService.CompressFileAsync(input, temp,pw, SelectedAlgorithm, progress, ct);
                long len = new FileInfo(temp).Length;
                entries.Add((Path.GetFileName(input), temp, len));

                progress?.Report((i + 1) * 100 / (inputPaths.Length * 2));
            }

            using (FileStream outFs = new FileStream(archivePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true))
            {
                byte[] magicBytes = System.Text.Encoding.ASCII.GetBytes(Magic);
                await outFs.WriteAsync(magicBytes, 0, 4, ct);
                await outFs.WriteAsync(BitConverter.GetBytes(entries.Count), 0, 4, ct);

                long indexStart = outFs.Position;
                foreach ((string name, string tempFile, long length) in entries)
                {
                    await outFs.WriteAsync(new byte[4], 0, 4, ct);
                    await outFs.WriteAsync(new byte[name.Length], 0, name.Length, ct);
                    await outFs.WriteAsync(new byte[8], 0, 8, ct);
                    await outFs.WriteAsync(new byte[8], 0, 8, ct);
                }

                List<(long offset, long length)> indexEntries = new List<(long offset, long length)>();
                foreach ((string name, string tempFile, long length) e in entries)
                {
                    ct.ThrowIfCancellationRequested();
                    long offset = outFs.Position;
                    using (FileStream tempFs = new FileStream(e.tempFile, FileMode.Open, FileAccess.Read))
                    {
                        await tempFs.CopyToAsync(outFs, 81920, ct);
                        long length = outFs.Position - offset;
                        indexEntries.Add((offset, length));
                        progress?.Report(50 + (int)(offset * 50 / entries.Sum(x => x.length)));
                    }

                }

                _ = outFs.Seek(indexStart, SeekOrigin.Begin);
                for (int i = 0; i < entries.Count; i++)
                {
                    (string name, _, _) = entries[i];
                    (long offset, long length) = indexEntries[i];

                    byte[] nameBytes = System.Text.Encoding.UTF8.GetBytes(name);
                    await outFs.WriteAsync(BitConverter.GetBytes(nameBytes.Length), 0, 4, ct);
                    await outFs.WriteAsync(nameBytes, 0, nameBytes.Length, ct);
                    await outFs.WriteAsync(BitConverter.GetBytes(offset), 0, 8, ct);
                    await outFs.WriteAsync(BitConverter.GetBytes(length), 0, 8, ct);
                }

            }
            foreach ((string name, string tempFile, long length) in entries)
            {
                File.Delete(tempFile);
            }

            long totalOriginal = 0;
            foreach (string input in inputPaths)
            {
                totalOriginal += new FileInfo(input).Length;
            }

            long archiveSize = new FileInfo(archivePath).Length;
            if (totalOriginal == 0)
            {
                return 0;
            }

            double ratio = (1.0 - (double)archiveSize / totalOriginal) * 100;
            return ratio;
        }

        // Extract Single File from the Archive:
        public static async Task ExtractSingleFileAsync(
            string archivePath,
            string targetFileName,
            string outputPath,
            ProgressWindow pw,
            Algorithm SelectedAlgorithm,
            CancellationToken ct = default)
        {
            using (FileStream inFs = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true))
            {
                byte[] magicBuf = new byte[4];
                _ = await inFs.ReadAsync(magicBuf, 0, 4, ct);
                if (System.Text.Encoding.ASCII.GetString(magicBuf) != Magic)
                {
                    _ = MessageBox.Show("Archive isn`t Valid !", "Error ! ", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                byte[] countBuf = new byte[4];
                _ = await inFs.ReadAsync(countBuf, 0, 4, ct);
                int count = BitConverter.ToInt32(countBuf, 0);

                (string name, long offset, long length)? found = null;
                for (int i = 0; i < count; i++)
                {
                    byte[] nameLenBuf = new byte[4];
                    _ = await inFs.ReadAsync(nameLenBuf, 0, 4, ct);
                    int nl = BitConverter.ToInt32(nameLenBuf, 0);

                    byte[] nameBuf = new byte[nl];
                    _ = await inFs.ReadAsync(nameBuf, 0, nl, ct);
                    string name = System.Text.Encoding.UTF8.GetString(nameBuf);

                    byte[] offBuf = new byte[8], lenBuf = new byte[8];
                    _ = await inFs.ReadAsync(offBuf, 0, 8, ct);
                    _ = await inFs.ReadAsync(lenBuf, 0, 8, ct);
                    long off = BitConverter.ToInt64(offBuf, 0);
                    long ln = BitConverter.ToInt64(lenBuf, 0);

                    if (string.Equals(name, targetFileName, StringComparison.OrdinalIgnoreCase))
                    {
                        found = (name, off, ln);
                    }
                }

                if (found == null)
                {
                    _ = MessageBox.Show("File Not Found in the Archive !", "Error ! ", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                (string fn, long offset, long length) = found.Value;
                _ = inFs.Seek(offset, SeekOrigin.Begin);
                string temp = Path.GetTempFileName();
                try
                {
                    using (FileStream tempFs = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true))
                    {
                        byte[] buffer = new byte[81920];
                        long remaining = length;
                        while (remaining > 0)
                        {
                            int read = await inFs.ReadAsync(buffer, 0, (int)Math.Min(buffer.Length, remaining), ct);
                            await tempFs.WriteAsync(buffer, 0, read, ct);
                            remaining -= read;
                        }
                    }

                    await FileService.DecompressFileAsync(temp, outputPath,pw, SelectedAlgorithm, progress: null, ct);
                }

                finally
                {
                    File.Delete(temp);
                }
            }


        }

        // get all files names and view it to user to extract the choosen one :
        public static async Task<List<string>> GetArchiveIndexAsync(string archivePath, CancellationToken ct = default)
        {
            using (FileStream inFs = new FileStream(
                archivePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true))
            {
                byte[] buf = new byte[8];
                _ = await inFs.ReadAsync(buf, 0, 8, ct);

                int count = BitConverter.ToInt32(buf, 4);
                List<string> list = new List<string>(count);

                for (int i = 0; i < count; i++)
                {
                    _ = await inFs.ReadAsync(buf, 0, 4, ct);
                    int nl = BitConverter.ToInt32(buf, 0);

                    byte[] nameBuf = new byte[nl];
                    _ = await inFs.ReadAsync(nameBuf, 0, nl, ct);
                    list.Add(System.Text.Encoding.UTF8.GetString(nameBuf));

                    _ = await inFs.ReadAsync(buf, 0, 8, ct);
                    _ = await inFs.ReadAsync(buf, 0, 8, ct);
                }

                return list;
            }
        }
        
        // Get the compression ration for all files together :
        public static double GetArchiveCompressionRatio(string archivePath, string[] originalPaths)
        {
            long totalOriginal = 0;
            foreach (string p in originalPaths)
            {
                totalOriginal += new FileInfo(p).Length;
            }

            long archiveSize = new FileInfo(archivePath).Length;

            if (totalOriginal == 0)
            {
                return 0;
            }

            double ratio = (1.0 - (double)archiveSize / totalOriginal) * 100;
            return ratio;
        }

    }
}
