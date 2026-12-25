namespace DeLaSur.Application.Abstractions.Storage;

public interface IFileStorage
{
    Task UploadAsync(string key, byte[] data, string contentType, CancellationToken cancellationToken = default);
    Task<byte[]> DownloadAsync(string key, CancellationToken cancellationToken = default);
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}
