using System.IO;
using System.Security.Cryptography;

namespace HashDrop.Services;

public static class HashComputer
{
    public static async Task<Dictionary<string, string>> ComputeAsync(
        string filePath,
        IReadOnlyList<(string Name, Func<HashAlgorithm> Factory)> algorithms,
        CancellationToken cancellationToken = default)
    {
        var hashers = algorithms.Select(a => (a.Name, Algorithm: a.Factory())).ToList();
        try
        {
            const int bufferSize = 1024 * 1024;
            var buffer = new byte[bufferSize];

            await using var stream = new FileStream(
                filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, useAsync: true);

            int read;
            while ((read = await stream.ReadAsync(buffer.AsMemory(0, bufferSize), cancellationToken)) > 0)
            {
                foreach (var (_, algorithm) in hashers)
                {
                    algorithm.TransformBlock(buffer, 0, read, null, 0);
                }
            }

            foreach (var (_, algorithm) in hashers)
            {
                algorithm.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            }

            var result = new Dictionary<string, string>();
            foreach (var (name, algorithm) in hashers)
            {
                result[name] = Convert.ToHexString(algorithm.Hash!).ToLowerInvariant();
            }
            return result;
        }
        finally
        {
            foreach (var (_, algorithm) in hashers)
            {
                algorithm.Dispose();
            }
        }
    }
}
