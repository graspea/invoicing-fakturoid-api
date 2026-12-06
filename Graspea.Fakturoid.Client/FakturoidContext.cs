global using Graspea.Fakturoid.Client.Models;
using System.Net.Http;
using Graspea.Fakturoid.Client.Proxies;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// Class representing connection to Fakturoid API, holds authentication information etc.
/// Immutable and safe for concurrent use; requests carry their own headers, so the HTTP client it uses is never changed.
/// </summary>
public class FakturoidContext : IDisposable {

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

    private const string GRANT_AUTHORIZATION_CODE = "authorization_code";

    private HttpClient ownedClient; // The client this context made around a supplied handler; the only thing it disposes

    // Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidContext" /> class on the default transport: one HTTP client and handler per process,
    /// shared by all contexts and static calls without a transport of their own, never disposed by a context.
    /// It retires its connections after <see cref="FakturoidContextOptions.ConnectionLifetime"/>, does not keep cookies and does not follow redirects.
    /// </summary>
    /// <param name="options">The settings; the context keeps a copy.</param>
    /// <exception cref="ArgumentNullException">options</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid, or the default transport of the process was created with another
    /// <see cref="FakturoidContextOptions.ConnectionLifetime"/> or <see cref="FakturoidContextOptions.MaxConnectionsPerServer"/>.</exception>
    public FakturoidContext(FakturoidContextOptions options) : this() {
        this.Pipeline = CreatePipeline(options, null, OptionsUse.Context);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidContext" /> class that sends through the given client, for example a typed client of IHttpClientFactory.
    /// The client is never changed or disposed and may be shared: every request carries its own headers and an absolute URI.
    /// A client from IHttpClientFactory keeps its handler, so keep such a context no longer than the factory's handler lifetime, or use the constructor with a factory.
    /// </summary>
    /// <param name="httpClient">The HTTP client.</param>
    /// <param name="options">The settings; the context keeps a copy.</param>
    /// <exception cref="ArgumentNullException">httpClient or options</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public FakturoidContext(HttpClient httpClient, FakturoidContextOptions options) : this() {
        if (httpClient == null) throw new ArgumentNullException(nameof(httpClient));
        this.Pipeline = CreatePipeline(options, httpClient, OptionsUse.Context);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidContext" /> class that sends through the given handler. The handler is never disposed;
    /// <see cref="Dispose"/> disposes only the client the context made around it.
    /// </summary>
    /// <param name="handler">The HTTP message handler.</param>
    /// <param name="options">The settings; the context keeps a copy.</param>
    /// <exception cref="ArgumentNullException">handler or options</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public FakturoidContext(HttpMessageHandler handler, FakturoidContextOptions options) : this() {
        if (handler == null) throw new ArgumentNullException(nameof(handler));
        var checkedOptions = FakturoidContextOptions.Validate(options, OptionsUse.Context);
        this.ownedClient = new HttpClient(handler, disposeHandler: false) { Timeout = Timeout.InfiniteTimeSpan };
        this.Pipeline = new FakturoidPipeline(checkedOptions, FakturoidPipeline.Fixed(this.ownedClient), suppliedClient: false);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidContext" /> class that asks the factory for a client for every operation and never keeps it,
    /// for example <c>() =&gt; factory.CreateClient("fakturoid")</c> of IHttpClientFactory; such a context may live as long as the application.
    /// </summary>
    /// <param name="httpClientFactory">The factory; called once per operation. Its clients are never changed or disposed.</param>
    /// <param name="options">The settings; the context keeps a copy.</param>
    /// <exception cref="ArgumentNullException">httpClientFactory or options</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public FakturoidContext(Func<HttpClient> httpClientFactory, FakturoidContextOptions options) : this() {
        if (httpClientFactory == null) throw new ArgumentNullException(nameof(httpClientFactory));
        var checkedOptions = FakturoidContextOptions.Validate(options, OptionsUse.Context);
        this.Pipeline = new FakturoidPipeline(checkedOptions, (out IDisposable lease) => {
            lease = null;
            return httpClientFactory() ?? throw new InvalidOperationException("The HttpClient factory returned null.");
        }, suppliedClient: true);
    }

    private FakturoidContext() {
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
    }

    #region Properties
    /// <summary>
    /// Gets the Fakturoid account name.
    /// </summary>
    /// <value>
    /// The name of the Fakturoid account.
    /// </value>
    public string AccountName => this.Pipeline.Options.AccountName;

    /// <summary>
    /// Gets the client ID of the OAuth 2 application.
    /// </summary>
    /// <value>
    /// The client ID.
    /// </value>
    public string ClientId => this.Pipeline.Options.ClientId;

    /// <summary>
    /// Gets the User-Agent header used for HTTP requests.
    /// </summary>
    /// <value>
    /// The User-Agent header value.
    /// </value>
    public string UserAgent => this.Pipeline.Options.UserAgent;

    /// <summary>
    /// Gets the rate-limit state from the most recent API response that carried the rate-limit headers; null until then.
    /// Last writer wins when requests run concurrently.
    /// </summary>
    public FakturoidRateLimit RateLimit => this.Pipeline.RateLimit;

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

    /// <summary>
    /// Gets the pipeline that sends the requests of this context.
    /// </summary>
    internal FakturoidPipeline Pipeline { get; }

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
    /// <param name="options">The settings: <see cref="FakturoidContextOptions.ClientId"/>, <see cref="FakturoidContextOptions.ClientSecret"/>, <see cref="FakturoidContextOptions.UserAgent"/> and <see cref="FakturoidContextOptions.BaseAddress"/>; the account name and the refresh token are ignored. With <see cref="FakturoidContextOptions.OAuthFlow"/> set to <see cref="FakturoidOAuthFlow.ClientCredentials"/> the call throws <see cref="ArgumentException"/>.</param>
    /// <param name="code">The authorization code received on the redirect URI.</param>
    /// <param name="redirectUri">The redirect URI used when requesting the code.</param>
    /// <param name="httpClient">Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tokens. Set <see cref="FakturoidAccessToken.RefreshToken"/> as <see cref="FakturoidContextOptions.RefreshToken"/>, and pass it to <see cref="GetCurrentUserAsync"/> to find the accounts.</returns>
    /// <exception cref="ArgumentNullException">options, code or redirectUri is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid, or code or redirectUri is empty.</exception>
    /// <exception cref="FakturoidInvalidGrantException">The token endpoint answered <c>invalid_grant</c>. Fakturoid documents that the code expires after 5 minutes.</exception>
    /// <exception cref="FakturoidException">The server rejected the request, or its answer holds no usable token. In its error answer <see cref="FakturoidException.ResponseBody"/> is null and <see cref="FakturoidException.Errors"/> is empty.</exception>
    /// <exception cref="TimeoutException">The call ran out of <see cref="FakturoidContextOptions.AttemptTimeout"/> or <see cref="FakturoidContextOptions.OperationTimeout"/>.</exception>
    public static async Task<FakturoidAccessToken> ExchangeAuthorizationCodeAsync(FakturoidContextOptions options, string code, string redirectUri, HttpClient httpClient = null, CancellationToken cancellationToken = default) {
        var pipeline = CreatePipeline(options, httpClient, OptionsUse.Exchange);
        ValidateRequired(code, nameof(code));
        ValidateRequired(redirectUri, nameof(redirectUri));

        return await pipeline.ExchangeAuthorizationCodeAsync(new { grant_type = GRANT_AUTHORIZATION_CODE, code, redirect_uri = redirectUri }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the current user and the accounts the user can access, without an account name.
    /// Use it after <see cref="ExchangeAuthorizationCodeAsync"/> to find the account slug. It returns the user that Fakturoid answers for the access token of the options.
    /// Set <see cref="FakturoidContextOptions.OAuthFlow"/> to <see cref="FakturoidOAuthFlow.AuthorizationCode"/> so that options without a refresh token are rejected instead of using the Client Credentials Flow.
    /// </summary>
    /// <param name="options">The settings; the account name is ignored. With <see cref="FakturoidContextOptions.AccessTokenCache"/>, the token obtained here is reused by the contexts with the same credentials.</param>
    /// <param name="httpClient">Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current <see cref="FakturoidUser"/>; <see cref="FakturoidUser.Accounts"/> lists the accounts and <see cref="FakturoidUser.DefaultAccount"/> the default slug.</returns>
    /// <exception cref="ArgumentNullException">options is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    /// <exception cref="FakturoidInvalidGrantException">The token endpoint answered <c>invalid_grant</c>.</exception>
    /// <exception cref="FakturoidException">The token request or the user.json request failed. For a failure of the token request <see cref="FakturoidException.ResponseBody"/> is null and <see cref="FakturoidException.Errors"/> is empty; a failure of user.json carries the server's body and errors, as for other endpoints.</exception>
    /// <exception cref="TimeoutException">The call ran out of <see cref="FakturoidContextOptions.AttemptTimeout"/> or <see cref="FakturoidContextOptions.OperationTimeout"/>.</exception>
    public static async Task<FakturoidUser> GetCurrentUserAsync(FakturoidContextOptions options, HttpClient httpClient = null, CancellationToken cancellationToken = default) {
        var pipeline = CreatePipeline(options, httpClient, OptionsUse.CurrentUser);
        if (pipeline.Options.Observer != null) return await pipeline.SendAsync(HttpMethod.Get, "user.json", null, read => FakturoidJson.Deserialize<FakturoidUser>(read.Body), cancellationToken).ConfigureAwait(false);
        var response = await pipeline.SendAsync(HttpMethod.Get, "user.json", null, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<FakturoidUser>(response.Body);
    }

    /// <summary>
    /// Gets the account information.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidAccount"/> class containing the account information.</returns>
    /// <exception cref="FakturoidException">The server rejected the request.</exception>
    public async Task<FakturoidAccount> GetAccountInfoAsync(CancellationToken cancellationToken = default) {
        if (this.Pipeline.Options.Observer != null) return await this.Pipeline.SendAsync(HttpMethod.Get, "account.json", null, read => FakturoidJson.Deserialize<FakturoidAccount>(read.Body), cancellationToken).ConfigureAwait(false);
        var response = await this.Pipeline.SendAsync(HttpMethod.Get, "account.json", null, cancellationToken).ConfigureAwait(false);
        return FakturoidJson.Deserialize<FakturoidAccount>(response.Body);
    }

    /// <summary>
    /// Gets an access token for the Fakturoid API: the one an API call would use now, from the access-token cache or the built-in store, or a new one when there is none
    /// or it expires within five minutes. The token request is retried like a GET (<see cref="FakturoidContextOptions.MaxRetries"/>).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access token, its expiry as the server reported it (local time) and its type.</returns>
    /// <exception cref="FakturoidInvalidGrantException">The token endpoint answered <c>invalid_grant</c>.</exception>
    /// <exception cref="FakturoidException">The token request failed. In its error answer <see cref="FakturoidException.ResponseBody"/> is null and <see cref="FakturoidException.Errors"/> is empty.</exception>
    /// <exception cref="TimeoutException">The call ran out of <see cref="FakturoidContextOptions.AttemptTimeout"/> or <see cref="FakturoidContextOptions.OperationTimeout"/>.</exception>
    public async ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)> GetAccessTokenAsync(CancellationToken cancellationToken = default) {
        var token = await this.Pipeline.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);
        return (token.AccessToken, token.ExpiresAt.LocalDateTime, token.TokenType);
    }

    /// <summary>
    /// Revokes the refresh token of this context (Authorization Code Flow) and removes its access token from the built-in store and from the access-token cache,
    /// for every context with these credentials, whatever its account name. To revoke without a context, use <see cref="RevokeRefreshTokenAsync(FakturoidContextOptions, HttpClient, CancellationToken)"/>.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the token is revoked.</returns>
    /// <exception cref="InvalidOperationException">The context has no refresh token.</exception>
    /// <exception cref="FakturoidException">The server rejected the request. In its error answer <see cref="FakturoidException.ResponseBody"/> is null and <see cref="FakturoidException.Errors"/> is empty.</exception>
    /// <exception cref="TimeoutException">The call ran out of <see cref="FakturoidContextOptions.AttemptTimeout"/> or <see cref="FakturoidContextOptions.OperationTimeout"/>.</exception>
    public async Task RevokeRefreshTokenAsync(CancellationToken cancellationToken = default) {
        if (string.IsNullOrEmpty(this.Pipeline.Options.RefreshToken)) throw new InvalidOperationException("The context has no refresh token.");
        await this.Pipeline.RevokeRefreshTokenAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Revokes the refresh token in <see cref="FakturoidContextOptions.RefreshToken"/> (Authorization Code Flow) without a context or an account name, and removes the access token
    /// obtained with it from the built-in store and from <see cref="FakturoidContextOptions.AccessTokenCache"/>, as <see cref="RevokeRefreshTokenAsync(CancellationToken)"/> does.
    /// Fakturoid documents: "Revoking deletes both access and refresh tokens (the user will need to allow integration access again if needed)."
    /// </summary>
    /// <param name="options">The settings: <see cref="FakturoidContextOptions.ClientId"/>, <see cref="FakturoidContextOptions.ClientSecret"/> or <see cref="FakturoidContextOptions.ClientSecretProvider"/>,
    /// <see cref="FakturoidContextOptions.RefreshToken"/> (required), <see cref="FakturoidContextOptions.UserAgent"/>, <see cref="FakturoidContextOptions.BaseAddress"/>, the timeouts and
    /// <see cref="FakturoidContextOptions.AccessTokenCache"/> (the one your contexts use, so that its entry is removed). The account name is ignored.</param>
    /// <param name="httpClient">Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the token is revoked.</returns>
    /// <exception cref="ArgumentNullException">options is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid, <see cref="FakturoidContextOptions.RefreshToken"/> is null, empty or white space, or <see cref="FakturoidContextOptions.OAuthFlow"/> is <see cref="FakturoidOAuthFlow.ClientCredentials"/>.</exception>
    /// <exception cref="FakturoidException">The server rejected the request. Fakturoid does not document the errors of this endpoint, so an <c>invalid_grant</c> answer is a <see cref="FakturoidException"/> here, not a <see cref="FakturoidInvalidGrantException"/>. In its error answer <see cref="FakturoidException.ResponseBody"/> is null and <see cref="FakturoidException.Errors"/> is empty.</exception>
    /// <exception cref="TimeoutException">The call ran out of <see cref="FakturoidContextOptions.AttemptTimeout"/> or <see cref="FakturoidContextOptions.OperationTimeout"/>.</exception>
    public static async Task RevokeRefreshTokenAsync(FakturoidContextOptions options, HttpClient httpClient = null, CancellationToken cancellationToken = default) {
        var pipeline = CreatePipeline(options, httpClient, OptionsUse.Revoke);
        await pipeline.RevokeRefreshTokenAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Disposes the HTTP client the context made around a supplied handler, if any. A supplied client, handler or factory and the default transport are never disposed.
    /// Calling it again does nothing.
    /// </summary>
    public void Dispose() {
        Interlocked.Exchange(ref this.ownedClient, null)?.Dispose();
        GC.SuppressFinalize(this);
    }

    // Non-public methods

    /// <summary>
    /// Checks the settings and builds the pipeline on the given client, or on the default transport when it is null.
    /// </summary>
    private static FakturoidPipeline CreatePipeline(FakturoidContextOptions options, HttpClient httpClient, OptionsUse use) {
        var checkedOptions = FakturoidContextOptions.Validate(options, use);
        if (httpClient != null) return new FakturoidPipeline(checkedOptions, FakturoidPipeline.Fixed(httpClient), suppliedClient: true);

        FakturoidDefaultTransport.Use(checkedOptions.ConnectionLifetime, checkedOptions.MaxConnectionsPerServer);
        return new FakturoidPipeline(checkedOptions, FakturoidDefaultTransport.Rent, suppliedClient: false);
    }

    private static void ValidateRequired(string value, string name) {
        if (value == null) throw new ArgumentNullException(name);
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Value cannot be empty or whitespace only string.", name);
    }
}
