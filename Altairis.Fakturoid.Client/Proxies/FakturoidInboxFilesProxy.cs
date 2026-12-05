namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with inbox files.
/// </summary>
public class FakturoidInboxFilesProxy : FakturoidEntityProxy {

    internal FakturoidInboxFilesProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all inbox files.
    /// </summary>
    /// <returns>List of <see cref="FakturoidInboxFile"/> instances.</returns>
    public Task<IEnumerable<FakturoidInboxFile>> SelectAsync() => this.GetAllPagedEntitiesAsync<FakturoidInboxFile>("inbox_files.json");

    /// <summary>
    /// Gets asynchronously paged list of inbox files.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <returns>List of <see cref="FakturoidInboxFile"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInboxFile>> SelectAsync(int page) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInboxFile>("inbox_files.json", page);

    /// <summary>
    /// Creates asynchronously the specified new inbox file.
    /// </summary>
    /// <param name="file">The new inbox file. <see cref="FakturoidInboxFile.Attachment"/> is required.</param>
    /// <returns>ID of newly created inbox file.</returns>
    /// <exception cref="ArgumentNullException">file</exception>
    /// <exception cref="ArgumentException">Attachment must be specified.</exception>
    public async Task<int> CreateAsync(FakturoidInboxFile file) {
        if (file == null) throw new ArgumentNullException(nameof(file));
        if (string.IsNullOrWhiteSpace(file.Attachment)) throw new ArgumentException("Attachment must be specified.", nameof(file));

        return await this.CreateEntityAsync("inbox_files.json", file);
    }

    /// <summary>
    /// Sends asynchronously the inbox file to OCR.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task SendToOcrAsync(int id) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.PostAsync($"inbox_files/{id}/send_to_ocr.json");

    /// <summary>
    /// Downloads asynchronously the inbox file.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <returns>The file as a byte array, or <c>null</c> if the API answers with no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<byte[]> DownloadAsync(int id) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.DownloadBytesAsync($"inbox_files/{id}/download");

    /// <summary>
    /// Deletes asynchronously the inbox file with specified id.
    /// </summary>
    /// <param name="id">The inbox file id.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"inbox_files/{id}.json");

}
