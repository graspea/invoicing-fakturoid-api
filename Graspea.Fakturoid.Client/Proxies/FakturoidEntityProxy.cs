using System.ComponentModel;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml;

namespace Graspea.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with any Fakturoid entity
/// </summary>
public abstract class FakturoidEntityProxy {

    // Initialization

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidEntityProxy"/> class.
    /// </summary>
    /// <param name="context">The related context.</param>
    /// <exception cref="ArgumentNullException">context</exception>
    protected FakturoidEntityProxy(FakturoidContext context) {
        this.Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Gets the related context.
    /// </summary>
    /// <value>
    /// The related context.
    /// </value>
    public FakturoidContext Context { get; private set; }

    // Helper methods for proxy classes

    /// <summary>
    /// Gets asynchronously all paged entities, making sequential repeated requests for pages.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="baseUri">The base URI.</param>
    /// <param name="additionalQueryParams">The additional query params.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All existing entities of given type.</returns>
    /// <remarks>The result may contain duplicate entities, if they are modified between requests for pages. In current version of API, there is no way to solve rhis.</remarks>
    protected async Task<IEnumerable<T>> GetAllPagedEntitiesAsync<T>(string baseUri, object additionalQueryParams = null, CancellationToken cancellationToken = default) {
        var completeList = new List<T>();
        var page = 1;

        while (true) {
            var partialList = (await this.GetPagedEntitiesAsync<T>(baseUri, page, additionalQueryParams, cancellationToken).ConfigureAwait(false)).ToList();
            if (partialList.Count == 0) break; // no more entities
            completeList.AddRange(partialList);
            page++;
        }

        return completeList;
    }

    /// <summary>
    /// Gets asynchronously single page of entities.
    /// </summary>
    /// <typeparam name="T">Entity type.</typeparam>
    /// <param name="baseUri">The base URI.</param>
    /// <param name="page">The page number.</param>
    /// <param name="additionalQueryParams">The additional query params.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Paged list of entities of given type.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    /// <exception cref="ArgumentOutOfRangeException">page;Page must be greater than zero.</exception>
    /// <remarks>The number of entities on single page is determined by API and is different for each type. In current version of API, there is no way to detect or change page size.</remarks>
    protected Task<IEnumerable<T>> GetPagedEntitiesAsync<T>(string baseUri, int page, object additionalQueryParams = null, CancellationToken cancellationToken = default) {
        if (baseUri == null) throw new ArgumentNullException(nameof(baseUri));
        if (string.IsNullOrWhiteSpace(baseUri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(baseUri));
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than zero.");

        // Build URI
        var uri = baseUri + "?page=" + page + GetQueryStringFromParams(additionalQueryParams, "&");

        // Get result
        return this.GetSingleEntityAsync<IEnumerable<T>>(uri, cancellationToken);
    }

    /// <summary>
    /// Gets asynchronously the unpaged entities.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="baseUri">The base URI.</param>
    /// <param name="additionalQueryParams">The additional query params.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of entities of given type.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected Task<IEnumerable<T>> GetUnpagedEntitiesAsync<T>(string baseUri, object additionalQueryParams = null, CancellationToken cancellationToken = default) {
        if (baseUri == null) throw new ArgumentNullException(nameof(baseUri));
        if (string.IsNullOrWhiteSpace(baseUri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(baseUri));

        // Build URI
        var uri = baseUri + GetQueryStringFromParams(additionalQueryParams, "?");

        // Get result
        return this.GetSingleEntityAsync<IEnumerable<T>>(uri, cancellationToken);
    }

    /// <summary>
    /// Gets asynchronously single entity of given type.
    /// </summary>
    /// <typeparam name="T">Entity type.</typeparam>
    /// <param name="uri">The URI, relative to the account or absolute under the base address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Single entity of given type.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string, or the URI is outside the base address.;uri</exception>
    protected async Task<T> GetSingleEntityAsync<T>(string uri, CancellationToken cancellationToken = default) {
        if (uri == null) throw new ArgumentNullException(nameof(uri));
        if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(uri));

        // Get result
        // Parse and return result; with an observer inside the operation
        var pipeline = this.Context.Pipeline;
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(HttpMethod.Get, uri, null, read => FakturoidJson.Deserialize<T>(read.Body), cancellationToken).ConfigureAwait(false);
        var r = await pipeline.SendAsync(HttpMethod.Get, uri, null, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<T>(r.Body);
    }

    /// <summary>
    /// Creates asynchronously new entity.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="uri">The endpoint URI.</param>
    /// <param name="newEntity">The new entity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created entity.</returns>
    /// <exception cref="ArgumentNullException">
    /// uri
    /// or
    /// newEntity
    /// </exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    /// <exception cref="FormatException"></exception>
    protected async Task<int> CreateEntityAsync<T>(string uri, T newEntity, CancellationToken cancellationToken = default) where T : class {
        if (uri == null) throw new ArgumentNullException(nameof(uri));
        if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(uri));
        if (newEntity == null) throw new ArgumentNullException(nameof(newEntity));

        // Create new entity
        // Extract ID from URI or body; with an observer inside the operation
        var pipeline = this.Context.Pipeline;
        var json = FakturoidExtensionMethods.FakturoidJsonContent(newEntity, FakturoidJson.Options);
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(HttpMethod.Post, uri, json, ReadCreatedId, cancellationToken).ConfigureAwait(false);
        return ReadCreatedId(await pipeline.SendAsync(HttpMethod.Post, uri, json, cancellationToken).ConfigureAwait(false));
    }

    private static int ReadCreatedId(FakturoidResponse r) {
        try {
            if(r.Location is not null) {
                var idString = r.Location.ToString();
                if (idString.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) idString = idString.Substring(0, idString.Length - 5); // remove .json extension
                idString = idString.Substring(idString.LastIndexOf('/') + 1); // last path component should now be numeric ID
                return int.Parse(idString);
            }
            
            if(string.IsNullOrWhiteSpace(r.Body)) throw new FormatException("Unable to resolve.");
            
            return JsonNode.Parse(r.Body)?["id"]?.GetValue<int>() ?? throw new ArgumentNullException("Missing ID");
        } catch (Exception ex) {
            // The location and the body are server data (account name, record IDs): the message is fixed and holds none of them
            throw new FormatException("The answer to the create request holds no usable entity id. Expected a Location header that ends with '123456.json', or a body with an id.", ex);
        }
    }

    /// <summary>
    /// Deletes asynchronously single entity.
    /// </summary>
    /// <param name="uri">The URI.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task DeleteSingleEntityAsync(string uri, CancellationToken cancellationToken = default) {
        if (uri == null) throw new ArgumentNullException(nameof(uri));
        if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(uri));

        // Get result
        await this.Context.Pipeline.SendAsync(HttpMethod.Delete, uri, null, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Updates asynchronously the single entity.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="uri">The entity URI.</param>
    /// <param name="entity">The entity object.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Returns the updated entity</returns>
    /// <exception cref="ArgumentNullException">
    /// </exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.</exception>
    /// <exception cref="ArgumentNullException">uri
    /// or
    /// entity</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task<T> UpdateSingleEntityAsync<T>(string uri, T entity, CancellationToken cancellationToken = default) where T : class {
        if (uri == null) throw new ArgumentNullException(nameof(uri));
        if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(uri));
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        // Get result
        // Return updated entity; with an observer read inside the operation
        var pipeline = this.Context.Pipeline;
        var json = FakturoidExtensionMethods.FakturoidJsonContent(entity, FakturoidJson.UpdateOptions);
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(PatchMethod, uri, json, read => FakturoidJson.Deserialize<T>(read.Body), cancellationToken).ConfigureAwait(false);
        var r = await pipeline.SendAsync(PatchMethod, uri, json, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<T>(r.Body);
    }

    /// <summary>
    /// Posts asynchronously to the endpoint, ignoring the response body.
    /// </summary>
    /// <param name="uri">The endpoint URI.</param>
    /// <param name="body">Optional request body, serialized as JSON. Null sends empty content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task PostAsync(string uri, object body = null, CancellationToken cancellationToken = default) {
        EnsureUri(uri);
        await this.Context.Pipeline.SendAsync(HttpMethod.Post, uri, FakturoidExtensionMethods.FakturoidJsonContent(body, FakturoidJson.Options), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Posts asynchronously to the endpoint and returns the parsed response body.
    /// </summary>
    /// <typeparam name="T">Response entity type.</typeparam>
    /// <param name="uri">The endpoint URI.</param>
    /// <param name="body">Optional request body, serialized as JSON. Null sends empty content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed response body.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task<T> PostAsync<T>(string uri, object body = null, CancellationToken cancellationToken = default) {
        EnsureUri(uri);
        var pipeline = this.Context.Pipeline;
        var json = FakturoidExtensionMethods.FakturoidJsonContent(body, FakturoidJson.Options);
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(HttpMethod.Post, uri, json, read => FakturoidJson.Deserialize<T>(read.Body), cancellationToken).ConfigureAwait(false);
        var r = await pipeline.SendAsync(HttpMethod.Post, uri, json, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<T>(r.Body);
    }

    /// <summary>
    /// Sends asynchronously a PATCH request and returns the parsed response body.
    /// </summary>
    /// <typeparam name="T">Response entity type.</typeparam>
    /// <param name="uri">The endpoint URI.</param>
    /// <param name="body">Optional request body, serialized as JSON for update. Null sends empty content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed response body.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task<T> PatchAsync<T>(string uri, object body = null, CancellationToken cancellationToken = default) {
        EnsureUri(uri);
        var pipeline = this.Context.Pipeline;
        var json = FakturoidExtensionMethods.FakturoidJsonContent(body, FakturoidJson.UpdateOptions);
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(PatchMethod, uri, json, read => FakturoidJson.Deserialize<T>(read.Body), cancellationToken).ConfigureAwait(false);
        var r = await pipeline.SendAsync(PatchMethod, uri, json, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<T>(r.Body);
    }

    /// <summary>
    /// Downloads asynchronously binary content into memory. Prefer <see cref="DownloadAsync"/> for large files.
    /// </summary>
    /// <param name="uri">The URI.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content bytes, or null when the server answers 204 No Content.</returns>
    /// <exception cref="ArgumentNullException">uri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task<byte[]> DownloadBytesAsync(string uri, CancellationToken cancellationToken = default) {
        EnsureUri(uri);
        using var content = new MemoryStream();
        return await this.Context.Pipeline.DownloadAsync(uri, content, cancellationToken).ConfigureAwait(false) ? content.ToArray() : null;
    }

    /// <summary>
    /// Downloads asynchronously binary content into the destination stream, without holding it in memory. Once the content has begun to arrive the request is not retried,
    /// and <see cref="FakturoidContextOptions.AttemptTimeout"/> bounds every pause of the server instead of <see cref="FakturoidContextOptions.OperationTimeout"/>.
    /// </summary>
    /// <param name="uri">The URI.</param>
    /// <param name="destination">The stream that receives the content; it is written to, never disposed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the content was written, false when the server answers 204 No Content.</returns>
    /// <exception cref="ArgumentNullException">uri or destination</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;uri</exception>
    protected async Task<bool> DownloadAsync(string uri, Stream destination, CancellationToken cancellationToken = default) {
        EnsureUri(uri);
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        return await this.Context.Pipeline.DownloadAsync(uri, destination, cancellationToken).ConfigureAwait(false);
    }

    // Helper methods for this class

    private static readonly HttpMethod PatchMethod = new HttpMethod("PATCH");

    private static void EnsureUri(string uri) {
        if (uri == null) throw new ArgumentNullException(nameof(uri));
        if (string.IsNullOrWhiteSpace(uri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(uri));
    }

    /// <summary>
    /// Gets the query string from properties of any (usually anonymous) object.
    /// </summary>
    /// <param name="queryParams">The query parameters as properties of any object.</param>
    /// <param name="prefix">The query string prefix.</param>
    /// <returns>Returns constructed query string.</returns>
    /// <exception cref="ArgumentNullException">prefix</exception>
    private static string GetQueryStringFromParams(object queryParams, string prefix) {
        if (prefix == null) throw new ArgumentNullException(nameof(prefix));
        if (queryParams == null) return string.Empty;

        var qsb = new StringBuilder();

        foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties(queryParams)) {
            // Get property value
            var rawValue = descriptor.GetValue(queryParams);
            if (rawValue == null) continue; // null queryParams do not propagate to query

            if (rawValue is System.Collections.IEnumerable items && rawValue is not string) {
                // Array parameter: repeated name[]=value
                foreach (var item in items) {
                    if (item == null) continue;
                    var itemValue = item is DateTimeOffset itemDto ? XmlConvert.ToString(itemDto)
                        : item is DateTime itemTime ? XmlConvert.ToString(itemTime, XmlDateTimeSerializationMode.RoundtripKind)
                        : item is IFormattable itemFormattable ? itemFormattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture)
                        : item.ToString();
                    if (string.IsNullOrWhiteSpace(itemValue)) continue;
                    qsb.AppendFormat("{0}[]={1}&", descriptor.Name, Uri.EscapeDataString(itemValue));
                }
                continue;
            }

            string stringValue = null;
            if (rawValue is DateTimeOffset dto) {
                // Format DateTimeOffset
                stringValue = XmlConvert.ToString(dto);
            } else if (rawValue is DateTimeOffset?) {
                // Format nullable DateTimeOffset
                var dateValue = (DateTimeOffset?)rawValue;
                if (dateValue.HasValue) stringValue = XmlConvert.ToString(dateValue.Value);
            } else if (rawValue is DateTime time) {
                // Format DateTime
                stringValue = XmlConvert.ToString(time, XmlDateTimeSerializationMode.RoundtripKind);
            } else if (rawValue is DateTime?) {
                // Format nullable DateTime
                var dateValue = (DateTime?)rawValue;
                if (dateValue.HasValue) stringValue = XmlConvert.ToString(dateValue.Value, XmlDateTimeSerializationMode.RoundtripKind);
            } else if (rawValue is IFormattable formattableValue) {
                // Format IFormattable rawValue
                stringValue = formattableValue.ToString(null, System.Globalization.CultureInfo.InvariantCulture);
            } else {
                // Format other value - just use ToString()
                stringValue = rawValue.ToString();
            }

            if (string.IsNullOrWhiteSpace(stringValue)) continue; // empty value after string conversion
            qsb.AppendFormat("{0}={1}&", descriptor.Name, Uri.EscapeDataString(stringValue));
        }

        var qs = qsb.ToString().TrimEnd('&');
        return string.IsNullOrWhiteSpace(qs) ? string.Empty : prefix + qs;
    }

}
