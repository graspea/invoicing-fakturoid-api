namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with inbox files.
/// </summary>
public class FakturoidInboxFilesProxy : FakturoidEntityProxy {

    internal FakturoidInboxFilesProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all inbox files.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInboxFile"/> instances.</returns>
    public Task<IEnumerable<FakturoidInboxFile>> SelectAsync(CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidInboxFile>("inbox_files.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of inbox files.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInboxFile"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInboxFile>> SelectAsync(int page, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInboxFile>("inbox_files.json", page, cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Creates asynchronously the specified new inbox file.
    /// </summary>
    /// <param name="file">The new inbox file. <see cref="FakturoidInboxFile.Attachment"/> is required.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created inbox file.</returns>
    /// <exception cref="ArgumentNullException">file</exception>
    /// <exception cref="ArgumentException">Attachment must be specified.</exception>
    public async Task<int> CreateAsync(FakturoidInboxFile file, CancellationToken cancellationToken = default) {
        if (file == null) throw new ArgumentNullException(nameof(file));
        if (string.IsNullOrWhiteSpace(file.Attachment)) throw new ArgumentException("Attachment must be specified.", nameof(file));

        return await this.CreateEntityAsync("inbox_files.json", file, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends asynchronously the inbox file to OCR.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task SendToOcrAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.PostAsync($"inbox_files/{id}/send_to_ocr.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Downloads asynchronously the inbox file.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file as a byte array, or <c>null</c> if the API answers with no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<byte[]> DownloadAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.DownloadBytesAsync($"inbox_files/{id}/download", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Downloads asynchronously the inbox file into the destination stream, without holding it in memory.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <param name="destination">The stream that receives the file; it is written to, never disposed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the file was written; false, with nothing written, when the API answers with no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentNullException">destination</exception>
    public async Task<bool> DownloadAsync(int id, Stream destination, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.DownloadAsync($"inbox_files/{id}/download", destination, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Deletes asynchronously the inbox file with specified id.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"inbox_files/{id}.json", cancellationToken);

}
