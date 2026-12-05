namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Attachment of a document, for download or upload.
/// </summary>
public class FakturoidAttachment {
    /// <summary>
    /// Unique identifier in Fakturoid.
    /// </summary>
    [FakturoidReadOnly]
    public int? Id { get; set; }

    /// <summary>
    /// Attachment file name.
    /// Default: attachment.{extension}
    /// </summary>
    public string Filename { get; set; }

    /// <summary>
    /// Serializes the file name only together with DataUrl; a stored attachment read from the API is never sent back as a bare file name.
    /// </summary>
    internal bool ShouldSerializeFilename() => this.DataUrl != null;

    /// <summary>
    /// Attachment file MIME type (download only).
    /// </summary>
    [FakturoidReadOnly]
    public string ContentType { get; set; }

    /// <summary>
    /// API URL for file download (download only).
    /// </summary>
    [FakturoidReadOnly]
    public string DownloadUrl { get; set; }

    /// <summary>
    /// Attachment contents in the form of a Data URI.
    /// Required when uploading.
    /// </summary>
    public string DataUrl { get; set; }
}
