global using Altairis.Fakturoid.Client.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Altairis.Fakturoid.Client.Proxies;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// Class representing connection to Fakturoid API, holds authentication information etc.
/// </summary>
public class FakturoidContext {
    private const string DEFAULT_USER_AGENT = "Graspea.Fakturoid.Client (+https://github.com/graspea/invoicing-fakturoid-api)";
    private const string API_BASE_URL_FORMAT = "https://app.fakturoid.cz/api/v3/accounts/{0}/";

    /// <summary>
    /// URL for obtaining access token using OAuth 2
    /// </summary>
    public const string ACCESS_TOKEN_URL = "https://app.fakturoid.cz/api/v3/oauth/token";

    /// <summary>
    /// URL of the OAuth 2 authorization endpoint (Authorization Code Flow)
    /// </summary>
    public const string AUTHORIZATION_URL = "https://app.fakturoid.cz/api/v3/oauth";

    /// <summary>
    /// URL for revoking a refresh token
    /// </summary>
    public const string REVOKE_TOKEN_URL = "https://app.fakturoid.cz/api/v3/oauth/revoke";
    private const float ACCESS_TOKEN_REFRESH_MARGIN = 0.66f; // Refresh access token in 2/3 of its lifetime

    private bool useClientCredentials = true; // Use client credentials flow by default
    private const string GRANT_CLIENT_CREDENTIALS = "client_credentials";
    private const string GRANT_REFRESH_TOKEN = "refresh_token";
    private const string GRANT_AUTHORIZATION_CODE = "authorization_code";
    private string refreshTokenValue; // For Authorization Code Flow

    private string accessTokenType;
    private string accessTokenValue;
    private DateTime accessTokenRefresh;
    private bool IsAccessTokenValid => this.accessTokenType != null && this.accessTokenValue != null && this.accessTokenRefresh > DateTime.Now;

    private HttpClient httpClient; // Reuse a static HttpClient instance to avoid socket exhaustion issues.


    // Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidContext" /> class.
    /// </summary>
    /// <param name="accountName">Account name (accountName).</param>
    /// <param name="clientId">The client ID for OAuth 2 Client Credentials Flow.</param>
    /// <param name="clientSecret">The client secret for OAuth 2 Client Credentials Flow.</param>
    /// <param name="userAgent">The User-Agent HTTP header value. Fakturoid requires it to identify your application and a technical contact, <c>"YourAppName (admin@contact.com)"</c>; requests without it are rejected. The default is a neutral library identifier without a contact, so pass your own.</param>
    /// <param name="httpClient">Optional HTTP client to use for requests. 
    /// If not provided, a new instance will be created and shared between request for the lifetime of this context. 
    /// The client must be used by this context only: the constructor sets its BaseAddress and default User-Agent and Accept headers,
    /// so do not share one instance between contexts or reuse a client that has already sent a request; create one per context.
    /// For proper HttpClient lifetime management (.NET Core 2.1.+) use IHttpClientFactory
    /// and pass created instance <see href="https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-9.0"/>
    /// </param>
    /// <param name="refreshToken">Optional refresh token for OAuth 2 Authorization Code Flow. If provided, the client will use this token to authenticate (authorization code flow).</param>
    /// <exception cref="ArgumentNullException">accountName
    /// or
    /// authenticationToken
    /// or
    /// userAgent</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.;accountName
    /// or
    /// Value cannot be empty or whitespace only string.;authenticationToken
    /// or
    /// Value cannot be empty or whitespace only string.;userAgent</exception>
    public FakturoidContext(string accountName, string clientId, string clientSecret, string userAgent = DEFAULT_USER_AGENT, HttpClient httpClient = null, string refreshToken = null) {
        if (accountName == null) throw new ArgumentNullException(nameof(accountName));
        if (string.IsNullOrWhiteSpace(accountName)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(accountName));
        if (clientId == null) throw new ArgumentNullException(nameof(clientId));
        if (string.IsNullOrWhiteSpace(clientId)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(clientId));
        if (clientSecret == null) throw new ArgumentNullException(nameof(clientSecret));
        if (string.IsNullOrWhiteSpace(clientSecret)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(clientSecret));
        if (userAgent == null) throw new ArgumentNullException(nameof(userAgent));
        if (string.IsNullOrWhiteSpace(userAgent)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(userAgent));

        // Configuration properties
        this.AccountName = accountName;
        this.ClientId = clientId;
        this.ClientSecret = clientSecret;
        this.UserAgent = userAgent;

        // Proxies
        this.BankAccounts = new(this);
        this.Events = new(this);
        this.Expenses = new(this);
        this.ExpensePayments = new(this);
        this.Generators = new(this);
        this.InboxFiles = new(this);
        this.InventoryItems = new(this);
        this.InventoryMoves = new(this);
        this.Invoices = new(this);
        this.InvoiceMessage = new(this);
        this.InvoicePayments = new(this);
        this.NumberFormats = new(this);
        this.RecurringGenerators = new(this);
        this.Subjects = new(this);
        this.Todos = new(this);
        this.Users = new(this);
        this.Webhooks = new(this);

        // Configure flow
        if (refreshToken is not null && refreshToken.Length > 0) {
            this.useClientCredentials = false; // use Authorization Code Flow
            this.refreshTokenValue = refreshToken;
        }

        // Configure HTTP client
        this.httpClient ??= httpClient ?? new HttpClient();
        ConfigureHttpClient(this.httpClient);
    }

    #region Properties
    /// <summary>
    /// Gets the Fakturoid account name.
    /// </summary>
    /// <value>
    /// The name of the Fakturoid account.
    /// </value>
    public string AccountName { get; private set; }

    /// <summary>
    /// Gets the Fakturoid account email address.
    /// </summary>
    /// <value>
    /// The email address associated with Fakturoid account being used.
    /// </value>
    public string ClientId { get; private set; }

    /// <summary>
    /// Gets the Fakturoid authentication token.
    /// </summary>
    /// <value>
    /// The Fakturoid authentication token.
    /// </value>
    public string ClientSecret { get; private set; }

    /// <summary>
    /// Gets the User-Agent header used for HTTP requests.
    /// </summary>
    /// <value>
    /// The User-Agent header value.
    /// </value>
    public string UserAgent { get; private set; }

    /// <summary>
    /// Gets the rate-limit state from the most recent API response that carried the rate-limit headers; null until then.
    /// Last writer wins when requests run concurrently.
    /// </summary>
    public FakturoidRateLimit RateLimit { get; private set; }

    // Proxies

    /// <summary>
    /// Gets the bank accounts.
    /// </summary>
    public FakturoidBankAccountsProxy BankAccounts { get; }

    /// <summary>
    /// Gets the events.
    /// </summary>
    public FakturoidEventsProxy Events { get; }

    /// <summary>
    /// Gets the expenses.
    /// </summary>
    public FakturoidExpensesProxy Expenses { get; }

    /// <summary>
    /// Gets the expense payments.
    /// </summary>
    public FakturoidExpensePaymentsProxy ExpensePayments { get; }

    /// <summary>
    /// Gets the generators.
    /// </summary>
    public FakturoidGeneratorsProxy Generators { get; }

    /// <summary>
    /// Gets the inbox files.
    /// </summary>
    public FakturoidInboxFilesProxy InboxFiles { get; }

    /// <summary>
    /// Gets the inventory items.
    /// </summary>
    public FakturoidInventoryItemsProxy InventoryItems { get; }

    /// <summary>
    /// Gets the inventory moves.
    /// </summary>
    public FakturoidInventoryMovesProxy InventoryMoves { get; }

    /// <summary>
    /// Gets the invoices.
    /// </summary>
    public FakturoidInvoicesProxy Invoices { get; }

    /// <summary>
    /// Gets the invoice message.
    /// </summary>
    public FakturoidInvoiceMessageProxy InvoiceMessage { get; }
    
    /// <summary>
    /// Gets the invoice payments.
    /// </summary>
    public FakturoidInvoicePaymentsProxy InvoicePayments { get; }

    /// <summary>
    /// Gets the number formats.
    /// </summary>
    public FakturoidNumberFormatsProxy NumberFormats { get; }

    /// <summary>
    /// Gets the recurring generators.
    /// </summary>
    public FakturoidRecurringGeneratorsProxy RecurringGenerators { get; }

    /// <summary>
    /// Gets the subjects.
    /// </summary>
    public FakturoidSubjectsProxy Subjects { get; }

    /// <summary>
    /// Gets the todos.
    /// </summary>
    public FakturoidTodosProxy Todos { get; }

    /// <summary>
    /// Gets the users.
    /// </summary>
    public FakturoidUsersProxy Users { get; }

    /// <summary>
    /// Gets the webhooks.
    /// </summary>
    public FakturoidWebhooksProxy Webhooks { get; }
    #endregion

    // Public methods

    /// <summary>
    /// Builds the URL to which the user is sent to authorize the application (OAuth 2 Authorization Code Flow).
    /// </summary>
    /// <param name="clientId">The client ID.</param>
    /// <param name="redirectUri">The redirect URI registered for the application.</param>
    /// <param name="state">Optional opaque value returned unchanged to the redirect URI.</param>
    /// <returns>The authorization URL.</returns>
    /// <exception cref="ArgumentNullException">clientId or redirectUri</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.</exception>
    public static string GetAuthorizationUrl(string clientId, string redirectUri, string state = null) {
        if (clientId == null) throw new ArgumentNullException(nameof(clientId));
        if (string.IsNullOrWhiteSpace(clientId)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(clientId));
        if (redirectUri == null) throw new ArgumentNullException(nameof(redirectUri));
        if (string.IsNullOrWhiteSpace(redirectUri)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(redirectUri));

        var url = AUTHORIZATION_URL
            + "?client_id=" + Uri.EscapeDataString(clientId)
            + "&redirect_uri=" + Uri.EscapeDataString(redirectUri)
            + "&response_type=code";
        if (state != null) url += "&state=" + Uri.EscapeDataString(state);
        return url;
    }

    /// <summary>
    /// Exchanges the authorization code for tokens (OAuth 2 Authorization Code Flow).
    /// </summary>
    /// <param name="clientId">The client ID.</param>
    /// <param name="clientSecret">The client secret.</param>
    /// <param name="code">The authorization code received on the redirect URI.</param>
    /// <param name="redirectUri">The redirect URI used when requesting the code.</param>
    /// <param name="userAgent">The User-Agent HTTP header value. Fakturoid requires it to identify your application and a technical contact, <c>"YourAppName (admin@contact.com)"</c>; requests without it are rejected. The default is a neutral library identifier without a contact, so pass your own.</param>
    /// <param name="httpClient">Optional HTTP client. If not provided, a temporary one is created and disposed.</param>
    /// <returns>The tokens. Pass <see cref="FakturoidAccessToken.RefreshToken"/> to the constructor as the refresh token.</returns>
    /// <exception cref="ArgumentNullException">Any required argument is null.</exception>
    /// <exception cref="ArgumentException">Value cannot be empty or whitespace only string.</exception>
    /// <exception cref="FakturoidException">The server rejected the request.</exception>
    public static async Task<FakturoidAccessToken> ExchangeAuthorizationCodeAsync(string clientId, string clientSecret, string code, string redirectUri, string userAgent = DEFAULT_USER_AGENT, HttpClient httpClient = null) {
        ValidateRequired(clientId, nameof(clientId));
        ValidateRequired(clientSecret, nameof(clientSecret));
        ValidateRequired(code, nameof(code));
        ValidateRequired(redirectUri, nameof(redirectUri));
        ValidateRequired(userAgent, nameof(userAgent));

        var body = new { grant_type = GRANT_AUTHORIZATION_CODE, code, redirect_uri = redirectUri };
        var client = httpClient ?? new HttpClient();
        try {
            using var request = CreateTokenRequest(ACCESS_TOKEN_URL, clientId, clientSecret, userAgent, body);
            var response = await client.SendAsync(request);
            await response.EnsureFakturoidSuccessAsync();
            var token = await response.Content.FakturoidReadAsAsync<FakturoidAccessToken>();
            response.Dispose();
            return token;
        } finally {
            if (httpClient == null) client.Dispose();
        }
    }

    /// <summary>
    /// Gets the account information.
    /// </summary>
    /// <returns>Instance of <see cref="FakturoidAccount"/> class containing the account information.</returns>
    /// <exception cref="FakturoidException">The server rejected the request.</exception>
    public async Task<FakturoidAccount> GetAccountInfoAsync() {
        var r = await this.SendAsync(new HttpRequestMessage(HttpMethod.Get, "account.json"));
        await r.EnsureFakturoidSuccessAsync();
        return await r.Content.FakturoidReadAsAsync<FakturoidAccount>();
    }

    /// <summary>
    /// Get the access token for the Fakturoid API. If not valid, it will obtaint a new one.
    /// </summary>
    /// <returns>Tuple of access token and its validity</returns>
    public async ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)> GetAccessTokenAsync() {
        if (!this.IsAccessTokenValid) await this.RefreshAccessTokenAsync();
        return (this.accessTokenValue, this.accessTokenRefresh, this.accessTokenType);
    }

    /// <summary>
    /// Revokes the refresh token of this context (Authorization Code Flow).
    /// </summary>
    /// <exception cref="InvalidOperationException">The context has no refresh token.</exception>
    /// <exception cref="FakturoidException">The server rejected the request.</exception>
    public async Task RevokeRefreshTokenAsync() {
        if (string.IsNullOrEmpty(this.refreshTokenValue)) throw new InvalidOperationException("The context has no refresh token.");

        using var request = CreateTokenRequest(REVOKE_TOKEN_URL, this.ClientId, this.ClientSecret, this.UserAgent, new { token = this.refreshTokenValue });
        var response = await this.httpClient.SendAsync(request);
        await response.EnsureFakturoidSuccessAsync();
        response.Dispose();

        // The server deleted the access token together with the refresh token.
        this.accessTokenType = null;
        this.accessTokenValue = null;
        this.accessTokenRefresh = default;
    }

    // Non-public methods

    /// <summary>
    /// Sends the request to the API with up-to-date authentication.
    /// Checks validity of the access token and refreshes it if necessary. The caller checks the response status.
    /// </summary>
    /// <param name="request">The request, with a URI relative to the account base address (or absolute).</param>
    /// <returns>The response.</returns>
    internal async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request) {
        // Get authentication token if needed
        if (!this.IsAccessTokenValid) await this.RefreshAccessTokenAsync();

        // Set authentication header per request, never on the shared client
        request.Headers.Authorization = new AuthenticationHeaderValue(this.accessTokenType, this.accessTokenValue);

        var response = await this.httpClient.SendAsync(request);
        this.RateLimit = FakturoidRateLimit.FromHeaders(response.Headers) ?? this.RateLimit;
        return response;
    }

    /// <summary>
    /// Retrieves and sets the access token for the Fakturoid API.
    /// </summary>
    /// <exception cref="FakturoidException">Thrown when the request to get the access token fails.</exception>
    private async ValueTask RefreshAccessTokenAsync() {
        // Prepare request body
        object body = this.useClientCredentials ? new { grant_type = GRANT_CLIENT_CREDENTIALS } : new { grant_type = GRANT_REFRESH_TOKEN, refresh_token = this.refreshTokenValue };

        // Send request with its own Basic header; this bypasses SendAsync on purpose
        using var request = CreateTokenRequest(ACCESS_TOKEN_URL, this.ClientId, this.ClientSecret, null, body);
        var response = await this.httpClient.SendAsync(request);
        await response.EnsureFakturoidSuccessAsync();

        // Parse response
        var token = await response.Content.FakturoidReadAsAsync<FakturoidAccessToken>();
        response.Dispose();
        this.accessTokenType = token.TokenType;
        this.accessTokenValue = token.AccessToken;
        this.accessTokenRefresh = DateTime.Now.AddSeconds(token.ExpiresIn * ACCESS_TOKEN_REFRESH_MARGIN);
    }

    private static HttpRequestMessage CreateTokenRequest(string url, string clientId, string clientSecret, string userAgent, object body) {
        var request = new HttpRequestMessage(HttpMethod.Post, url) {
            Content = new StringContent(JsonSerializer.Serialize(body, FakturoidJson.Options), Encoding.UTF8, "application/json")
        };
        var authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Join(":", clientId, clientSecret)));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        if (userAgent != null) request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
        return request;
    }

    private static void ValidateRequired(string value, string name) {
        if (value == null) throw new ArgumentNullException(name);
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Value cannot be empty or whitespace only string.", name);
    }

    /// <summary>
    /// Configures the HTTP client for use with the Fakturoid API.
    /// </summary>
    /// <param name="client">HttpClient to be configured</param>
    private void ConfigureHttpClient(HttpClient client) {
        // Setup HTTP client
        var baseAddress = new Uri(string.Format(API_BASE_URL_FORMAT, this.AccountName));
        client.BaseAddress = baseAddress; // should be singleton! this is not correct way to do it, since on each call it will create new instance of HttpClient

        // Set default headers
        client.DefaultRequestHeaders.Add("User-Agent", this.UserAgent);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
}
