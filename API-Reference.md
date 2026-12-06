# Graspea.Fakturoid.Client API documentation

## All types

|   |   |   |
|---|---|---|
| [Credential Class](#credential-class) | [Entry Class](#entry-class) | [FakturoidBlankAsNullInt32Converter Class](#fakturoidblankasnullint32converter-class) |
| [FakturoidContext Class](#fakturoidcontext-class) | [FakturoidContextOptions Class](#fakturoidcontextoptions-class) | [FakturoidCreateOnlyAttribute Class](#fakturoidcreateonlyattribute-class) |
| [FakturoidDateConverter Class](#fakturoiddateconverter-class) | [FakturoidDefaultTransport Class](#fakturoiddefaulttransport-class) | [FakturoidEventSource Class](#fakturoideventsource-class) |
| [FakturoidException Class](#fakturoidexception-class) | [FakturoidExtensionMethods Class](#fakturoidextensionmethods-class) | [FakturoidInvalidGrantException Class](#fakturoidinvalidgrantexception-class) |
| [FakturoidJson Class](#fakturoidjson-class) | [FakturoidOAuthFlow Enum](#fakturoidoauthflow-enum) | [FakturoidObserver Class](#fakturoidobserver-class) |
| [FakturoidObserverGuard Class](#fakturoidobserverguard-class) | [FakturoidOperation Class](#fakturoidoperation-class) | [FakturoidOperationName Class](#fakturoidoperationname-class) |
| [FakturoidOperationScope Class](#fakturoidoperationscope-class) | [FakturoidPipeline Class](#fakturoidpipeline-class) | [FakturoidRateLimit Class](#fakturoidratelimit-class) |
| [FakturoidRateLimitException Class](#fakturoidratelimitexception-class) | [FakturoidReadOnlyAttribute Class](#fakturoidreadonlyattribute-class) | [FakturoidRefreshTokenHandoverException Class](#fakturoidrefreshtokenhandoverexception-class) |
| [FakturoidRefreshTokenRotation Class](#fakturoidrefreshtokenrotation-class) | [FakturoidResponse Struct](#fakturoidresponse-struct) | [FakturoidRetry Class](#fakturoidretry-class) |
| [FakturoidTokenCacheFailure Class](#fakturoidtokencachefailure-class) | [FakturoidTokenRequest Class](#fakturoidtokenrequest-class) | [FakturoidTokenResult Class](#fakturoidtokenresult-class) |
| [FakturoidTokenStore Class](#fakturoidtokenstore-class) | [FakturoidTransport Class](#fakturoidtransport-class) | [IFakturoidAccessTokenCache Interface](#ifakturoidaccesstokencache-interface) |
| [Lease Class](#lease-class) | [OptionsUse Enum](#optionsuse-enum) | [FakturoidAccessToken Class](#fakturoidaccesstoken-class) |
| [FakturoidAccount Class](#fakturoidaccount-class) | [FakturoidAllowedScopes Class](#fakturoidallowedscopes-class) | [FakturoidAttachment Class](#fakturoidattachment-class) |
| [FakturoidBankAccount Class](#fakturoidbankaccount-class) | [FakturoidCachedAccessToken Class](#fakturoidcachedaccesstoken-class) | [FakturoidEetRecord Class](#fakturoideetrecord-class) |
| [FakturoidEetWarning Class](#fakturoideetwarning-class) | [FakturoidEvent Class](#fakturoidevent-class) | [FakturoidEventUser Class](#fakturoideventuser-class) |
| [FakturoidExpense Class](#fakturoidexpense-class) | [FakturoidExpensePayment Class](#fakturoidexpensepayment-class) | [FakturoidGenerator Class](#fakturoidgenerator-class) |
| [FakturoidInboxFile Class](#fakturoidinboxfile-class) | [FakturoidInventory Class](#fakturoidinventory-class) | [FakturoidInventoryItem Class](#fakturoidinventoryitem-class) |
| [FakturoidInventoryMove Class](#fakturoidinventorymove-class) | [FakturoidInventoryMoveDocument Class](#fakturoidinventorymovedocument-class) | [FakturoidInvoice Class](#fakturoidinvoice-class) |
| [FakturoidInvoiceMessage Class](#fakturoidinvoicemessage-class) | [FakturoidInvoicePaidAdvance Class](#fakturoidinvoicepaidadvance-class) | [FakturoidInvoicePayment Class](#fakturoidinvoicepayment-class) |
| [FakturoidLegacyBankDetails Class](#fakturoidlegacybankdetails-class) | [FakturoidLine Class](#fakturoidline-class) | [FakturoidNumberFormat Class](#fakturoidnumberformat-class) |
| [FakturoidRecurringGenerator Class](#fakturoidrecurringgenerator-class) | [FakturoidRelatedObject Class](#fakturoidrelatedobject-class) | [FakturoidRetailPrice Class](#fakturoidretailprice-class) |
| [FakturoidSubject Class](#fakturoidsubject-class) | [FakturoidTodo Class](#fakturoidtodo-class) | [FakturoidUser Class](#fakturoiduser-class) |
| [FakturoidUserAccount Class](#fakturoiduseraccount-class) | [FakturoidUserPermissions Class](#fakturoiduserpermissions-class) | [FakturoidVatRateSummary Class](#fakturoidvatratesummary-class) |
| [FakturoidWebhook Class](#fakturoidwebhook-class) | [FakturoidWebhookDeliveryAttempt Class](#fakturoidwebhookdeliveryattempt-class) | [FakturoidWebhookEvents Class](#fakturoidwebhookevents-class) |
| [FakturoidWebhookFailedDelivery Class](#fakturoidwebhookfaileddelivery-class) | [FakturoidWebhookPayload Class](#fakturoidwebhookpayload-class) | [ExpenseStatusCondition Enum](#expensestatuscondition-enum) |
| [ExpenseTypeCondition Enum](#expensetypecondition-enum) | [FakturoidBankAccountsProxy Class](#fakturoidbankaccountsproxy-class) | [FakturoidEntityProxy Class](#fakturoidentityproxy-class) |
| [FakturoidEventsProxy Class](#fakturoideventsproxy-class) | [FakturoidExpensePaymentsProxy Class](#fakturoidexpensepaymentsproxy-class) | [FakturoidExpensesProxy Class](#fakturoidexpensesproxy-class) |
| [FakturoidGeneratorsProxy Class](#fakturoidgeneratorsproxy-class) | [FakturoidInboxFilesProxy Class](#fakturoidinboxfilesproxy-class) | [FakturoidInventoryItemsProxy Class](#fakturoidinventoryitemsproxy-class) |
| [FakturoidInventoryMovesProxy Class](#fakturoidinventorymovesproxy-class) | [FakturoidInvoiceMessageProxy Class](#fakturoidinvoicemessageproxy-class) | [FakturoidInvoicePaymentsProxy Class](#fakturoidinvoicepaymentsproxy-class) |
| [FakturoidInvoicesProxy Class](#fakturoidinvoicesproxy-class) | [FakturoidNumberFormatsProxy Class](#fakturoidnumberformatsproxy-class) | [FakturoidRecurringGeneratorsProxy Class](#fakturoidrecurringgeneratorsproxy-class) |
| [FakturoidSubjectsProxy Class](#fakturoidsubjectsproxy-class) | [FakturoidTodosProxy Class](#fakturoidtodosproxy-class) | [FakturoidUsersProxy Class](#fakturoidusersproxy-class) |
| [FakturoidWebhooksProxy Class](#fakturoidwebhooksproxy-class) | [InvoiceStatusCondition Enum](#invoicestatuscondition-enum) | [InvoiceTypeCondition Enum](#invoicetypecondition-enum) |
## Credential Class

Namespace: Graspea.Fakturoid.Client

A client secret and its cache key; replaced as a whole.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Secret** | string |  |
| **Key** | string |  |
## Entry Class

Namespace: Graspea.Fakturoid.Client

The state of one credential key; changed under the gate only.

## FakturoidBlankAsNullInt32Converter Class

Namespace: Graspea.Fakturoid.Client

Base class: JsonConverter<int?>

Reads an integer the API may return as a number, a numeric string, null or an empty string (empty = null).

### Properties

| Name | Type | Summary |
|---|---|---|
| **HandleNull** | bool |  |
| **Type** | Type |  |
| **ConverterStrategy** | ConverterStrategy |  |
| **SupportsCreateObjectDelegate** | bool |  |
| **CanPopulate** | bool |  |
| **CanUseDirectReadOrWrite** | bool |  |
| **CanHaveMetadata** | bool |  |
| **CanBePolymorphic** | bool |  |
| **RequiresReadAhead** | bool |  |
| **IsRootLevelMultiContentStreamingConverter** | bool |  |
| **UsesDefaultHandleNull** | bool |  |
| **HandleNullOnRead** | bool |  |
| **HandleNullOnWrite** | bool |  |
| **SourceConverterForCastingConverter** | JsonConverter |  |
| **ElementType** | Type |  |
| **KeyType** | Type |  |
| **NullableElementConverter** | JsonConverter |  |
| **IsValueType** | bool |  |
| **IsInternalConverter** | bool |  |
| **IsInternalConverterForNumberType** | bool |  |
| **IsConvertibleCollection** | bool |  |
| **ConstructorIsParameterized** | bool |  |
| **ConstructorInfo** | ConstructorInfo |  |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)](#readref-utf8jsonreader-reader-type-typetoconvert-jsonserializeroptions-options) | int? | Reads a number, a numeric string, null or an empty string. |
| [Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)](#writeutf8jsonwriter-writer-int--value-jsonserializeroptions-options) | void | Writes a number, or null. |
### Methods

#### Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)

Reads a number, a numeric string, null or an empty string.



#### Returns

int?



#### Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)

Writes a number, or null.



## FakturoidContext Class

Namespace: Graspea.Fakturoid.Client

Class representing connection to Fakturoid API, holds authentication information etc.
Immutable and safe for concurrent use; requests carry their own headers, so the HTTP client it uses is never changed.

### Properties

| Name | Type | Summary |
|---|---|---|
| **AccountName** | string | Gets the Fakturoid account name. |
| **ClientId** | string | Gets the client ID of the OAuth 2 application. |
| **UserAgent** | string | Gets the User-Agent header used for HTTP requests. |
| **RateLimit** | [FakturoidRateLimit](#fakturoidratelimit-class) | Gets the rate-limit state from the most recent API response that carried the rate-limit headers; null until then.<br>Last writer wins when requests run concurrently. |
| **BankAccounts** | [FakturoidBankAccountsProxy](#fakturoidbankaccountsproxy-class) | Gets the bank accounts. |
| **Events** | [FakturoidEventsProxy](#fakturoideventsproxy-class) | Gets the events. |
| **Expenses** | [FakturoidExpensesProxy](#fakturoidexpensesproxy-class) | Gets the expenses. |
| **ExpensePayments** | [FakturoidExpensePaymentsProxy](#fakturoidexpensepaymentsproxy-class) | Gets the expense payments. |
| **Generators** | [FakturoidGeneratorsProxy](#fakturoidgeneratorsproxy-class) | Gets the generators. |
| **InboxFiles** | [FakturoidInboxFilesProxy](#fakturoidinboxfilesproxy-class) | Gets the inbox files. |
| **InventoryItems** | [FakturoidInventoryItemsProxy](#fakturoidinventoryitemsproxy-class) | Gets the inventory items. |
| **InventoryMoves** | [FakturoidInventoryMovesProxy](#fakturoidinventorymovesproxy-class) | Gets the inventory moves. |
| **Invoices** | [FakturoidInvoicesProxy](#fakturoidinvoicesproxy-class) | Gets the invoices. |
| **InvoiceMessage** | [FakturoidInvoiceMessageProxy](#fakturoidinvoicemessageproxy-class) | Gets the invoice message. |
| **InvoicePayments** | [FakturoidInvoicePaymentsProxy](#fakturoidinvoicepaymentsproxy-class) | Gets the invoice payments. |
| **NumberFormats** | [FakturoidNumberFormatsProxy](#fakturoidnumberformatsproxy-class) | Gets the number formats. |
| **RecurringGenerators** | [FakturoidRecurringGeneratorsProxy](#fakturoidrecurringgeneratorsproxy-class) | Gets the recurring generators. |
| **Subjects** | [FakturoidSubjectsProxy](#fakturoidsubjectsproxy-class) | Gets the subjects. |
| **Todos** | [FakturoidTodosProxy](#fakturoidtodosproxy-class) | Gets the todos. |
| **Users** | [FakturoidUsersProxy](#fakturoidusersproxy-class) | Gets the users. |
| **Webhooks** | [FakturoidWebhooksProxy](#fakturoidwebhooksproxy-class) | Gets the webhooks. |
| **Pipeline** | [FakturoidPipeline](#fakturoidpipeline-class) | Gets the pipeline that sends the requests of this context. |
### Constructors

| Name | Summary |
|---|---|
| [FakturoidContext(FakturoidContextOptions options)](#fakturoidcontextfakturoidcontextoptions-options) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class on the default transport: one HTTP client and handler per process,<br>shared by all contexts and static calls without a transport of their own, never disposed by a context.<br>It retires its connections after **Graspea.Fakturoid.Client.FakturoidContextOptions.ConnectionLifetime**, does not keep cookies and does not follow redirects. |
| [FakturoidContext(HttpClient httpClient, FakturoidContextOptions options)](#fakturoidcontexthttpclient-httpclient-fakturoidcontextoptions-options) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that sends through the given client, for example a typed client of IHttpClientFactory.<br>The client is never changed or disposed and may be shared: every request carries its own headers and an absolute URI.<br>A client from IHttpClientFactory keeps its handler, so keep such a context no longer than the factory's handler lifetime, or use the constructor with a factory. |
| [FakturoidContext(HttpMessageHandler handler, FakturoidContextOptions options)](#fakturoidcontexthttpmessagehandler-handler-fakturoidcontextoptions-options) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that sends through the given handler. The handler is never disposed;<br>**Graspea.Fakturoid.Client.FakturoidContext.Dispose** disposes only the client the context made around it. |
| [FakturoidContext(Func<HttpClient> httpClientFactory, FakturoidContextOptions options)](#fakturoidcontextfunchttpclient-httpclientfactory-fakturoidcontextoptions-options) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that asks the factory for a client for every operation and never keeps it,<br>for example \<c\>() => factory.CreateClient("fakturoid")\</c\> of IHttpClientFactory; such a context may live as long as the application. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [Dispose()](#dispose) | void | Disposes the HTTP client the context made around a supplied handler, if any. A supplied client, handler or factory and the default transport are never disposed.<br>Calling it again does nothing. |
| [ExchangeAuthorizationCodeAsync(FakturoidContextOptions options, string code, string redirectUri, HttpClient httpClient, CancellationToken cancellationToken)](#exchangeauthorizationcodeasyncfakturoidcontextoptions-options-string-code-string-redirecturi-httpclient-httpclient-cancellationtoken-cancellationtoken) | Task<[FakturoidAccessToken](#fakturoidaccesstoken-class)> | Exchanges the authorization code for tokens (OAuth 2 Authorization Code Flow). |
| [GetAccessTokenAsync(CancellationToken cancellationToken)](#getaccesstokenasynccancellationtoken-cancellationtoken) | ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)> | Gets an access token for the Fakturoid API: the one an API call would use now, from the access-token cache or the built-in store, or a new one when there is none<br>or it expires within five minutes. The token request is retried like a GET (**Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetries**). |
| [GetAccountInfoAsync(CancellationToken cancellationToken)](#getaccountinfoasynccancellationtoken-cancellationtoken) | Task<[FakturoidAccount](#fakturoidaccount-class)> | Gets the account information. |
| [GetAuthorizationUrl(string clientId, string redirectUri, string state)](#getauthorizationurlstring-clientid-string-redirecturi-string-state) | string | Builds the URL to which the user is sent to authorize the application (OAuth 2 Authorization Code Flow). |
| [GetCurrentUserAsync(FakturoidContextOptions options, HttpClient httpClient, CancellationToken cancellationToken)](#getcurrentuserasyncfakturoidcontextoptions-options-httpclient-httpclient-cancellationtoken-cancellationtoken) | Task<[FakturoidUser](#fakturoiduser-class)> | Gets the current user and the accounts the user can access, without an account name.<br>Use it after **Graspea.Fakturoid.Client.FakturoidContext.ExchangeAuthorizationCodeAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.String,System.String,System.Net.Http.HttpClient,System.Threading.CancellationToken)** to find the account slug. It returns the user that Fakturoid answers for the access token of the options.<br>Set **Graspea.Fakturoid.Client.FakturoidContextOptions.OAuthFlow** to **Graspea.Fakturoid.Client.FakturoidOAuthFlow.AuthorizationCode** so that options without a refresh token are rejected instead of using the Client Credentials Flow. |
| [RevokeRefreshTokenAsync(CancellationToken cancellationToken)](#revokerefreshtokenasynccancellationtoken-cancellationtoken) | Task | Revokes the refresh token of this context (Authorization Code Flow) and removes its access token from the built-in store and from the access-token cache,<br>for every context with these credentials, whatever its account name. To revoke without a context, use **Graspea.Fakturoid.Client.FakturoidContext.RevokeRefreshTokenAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.Net.Http.HttpClient,System.Threading.CancellationToken)**. |
| [RevokeRefreshTokenAsync(FakturoidContextOptions options, HttpClient httpClient, CancellationToken cancellationToken)](#revokerefreshtokenasyncfakturoidcontextoptions-options-httpclient-httpclient-cancellationtoken-cancellationtoken) | Task | Revokes the refresh token in **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken** (Authorization Code Flow) without a context or an account name, and removes the access token<br>obtained with it from the built-in store and from **Graspea.Fakturoid.Client.FakturoidContextOptions.AccessTokenCache**, as **Graspea.Fakturoid.Client.FakturoidContext.RevokeRefreshTokenAsync(System.Threading.CancellationToken)** does.<br>Fakturoid documents: "Revoking deletes both access and refresh tokens (the user will need to allow integration access again if needed)." |
### Fields

| Name | Type | Summary |
|---|---|---|
| **ACCESS_TOKEN_URL** | string | URL for obtaining access token using OAuth 2 |
| **AUTHORIZATION_URL** | string | URL of the OAuth 2 authorization endpoint (Authorization Code Flow) |
| **REVOKE_TOKEN_URL** | string | URL for revoking a refresh token |
### Constructors

#### FakturoidContext(FakturoidContextOptions options)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class on the default transport: one HTTP client and handler per process,
shared by all contexts and static calls without a transport of their own, never disposed by a context.
It retires its connections after **Graspea.Fakturoid.Client.FakturoidContextOptions.ConnectionLifetime**, does not keep cookies and does not follow redirects.

| Parameter | Type | Description |
|---|---|---|
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings; the context keeps a copy. |


#### FakturoidContext(HttpClient httpClient, FakturoidContextOptions options)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that sends through the given client, for example a typed client of IHttpClientFactory.
The client is never changed or disposed and may be shared: every request carries its own headers and an absolute URI.
A client from IHttpClientFactory keeps its handler, so keep such a context no longer than the factory's handler lifetime, or use the constructor with a factory.

| Parameter | Type | Description |
|---|---|---|
| httpClient | HttpClient | The HTTP client. |
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings; the context keeps a copy. |


#### FakturoidContext(HttpMessageHandler handler, FakturoidContextOptions options)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that sends through the given handler. The handler is never disposed;
**Graspea.Fakturoid.Client.FakturoidContext.Dispose** disposes only the client the context made around it.

| Parameter | Type | Description |
|---|---|---|
| handler | HttpMessageHandler | The HTTP message handler. |
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings; the context keeps a copy. |


#### FakturoidContext(Func\<HttpClient\> httpClientFactory, FakturoidContextOptions options)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidContext** class that asks the factory for a client for every operation and never keeps it,
for example <c>() =&gt; factory.CreateClient("fakturoid")</c> of IHttpClientFactory; such a context may live as long as the application.

| Parameter | Type | Description |
|---|---|---|
| httpClientFactory | Func<HttpClient> | The factory; called once per operation. Its clients are never changed or disposed. |
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings; the context keeps a copy. |


### Methods

#### Dispose()

Disposes the HTTP client the context made around a supplied handler, if any. A supplied client, handler or factory and the default transport are never disposed.
Calling it again does nothing.



#### ExchangeAuthorizationCodeAsync(FakturoidContextOptions options, string code, string redirectUri, HttpClient httpClient, CancellationToken cancellationToken)

Exchanges the authorization code for tokens (OAuth 2 Authorization Code Flow).

| Parameter | Type | Description |
|---|---|---|
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings: **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientId**, **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientSecret**, **Graspea.Fakturoid.Client.FakturoidContextOptions.UserAgent** and **Graspea.Fakturoid.Client.FakturoidContextOptions.BaseAddress**; the account name and the refresh token are ignored. With **Graspea.Fakturoid.Client.FakturoidContextOptions.OAuthFlow** set to **Graspea.Fakturoid.Client.FakturoidOAuthFlow.ClientCredentials** the call throws **System.ArgumentException**. |
| code | string | The authorization code received on the redirect URI. |
| redirectUri | string | The redirect URI used when requesting the code. |
| httpClient | HttpClient | Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidAccessToken](#fakturoidaccesstoken-class)>

The tokens. Set **Graspea.Fakturoid.Client.Models.FakturoidAccessToken.RefreshToken** as **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken**, and pass it to **Graspea.Fakturoid.Client.FakturoidContext.GetCurrentUserAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.Net.Http.HttpClient,System.Threading.CancellationToken)** to find the accounts.

#### GetAccessTokenAsync(CancellationToken cancellationToken)

Gets an access token for the Fakturoid API: the one an API call would use now, from the access-token cache or the built-in store, or a new one when there is none
or it expires within five minutes. The token request is retried like a GET (**Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetries**).

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)>

The access token, its expiry as the server reported it (local time) and its type.

#### GetAccountInfoAsync(CancellationToken cancellationToken)

Gets the account information.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidAccount](#fakturoidaccount-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidAccount** class containing the account information.

#### GetAuthorizationUrl(string clientId, string redirectUri, string state)

Builds the URL to which the user is sent to authorize the application (OAuth 2 Authorization Code Flow).

| Parameter | Type | Description |
|---|---|---|
| clientId | string | The client ID. |
| redirectUri | string | The redirect URI registered for the application. |
| state | string | Optional opaque value returned unchanged to the redirect URI. |


#### Returns

string

The authorization URL.

#### GetCurrentUserAsync(FakturoidContextOptions options, HttpClient httpClient, CancellationToken cancellationToken)

Gets the current user and the accounts the user can access, without an account name.
Use it after **Graspea.Fakturoid.Client.FakturoidContext.ExchangeAuthorizationCodeAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.String,System.String,System.Net.Http.HttpClient,System.Threading.CancellationToken)** to find the account slug. It returns the user that Fakturoid answers for the access token of the options.
Set **Graspea.Fakturoid.Client.FakturoidContextOptions.OAuthFlow** to **Graspea.Fakturoid.Client.FakturoidOAuthFlow.AuthorizationCode** so that options without a refresh token are rejected instead of using the Client Credentials Flow.

| Parameter | Type | Description |
|---|---|---|
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings; the account name is ignored. With **Graspea.Fakturoid.Client.FakturoidContextOptions.AccessTokenCache**, the token obtained here is reused by the contexts with the same credentials. |
| httpClient | HttpClient | Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidUser](#fakturoiduser-class)>

The current **Graspea.Fakturoid.Client.Models.FakturoidUser**; **Graspea.Fakturoid.Client.Models.FakturoidUser.Accounts** lists the accounts and **Graspea.Fakturoid.Client.Models.FakturoidUser.DefaultAccount** the default slug.

#### RevokeRefreshTokenAsync(CancellationToken cancellationToken)

Revokes the refresh token of this context (Authorization Code Flow) and removes its access token from the built-in store and from the access-token cache,
for every context with these credentials, whatever its account name. To revoke without a context, use **Graspea.Fakturoid.Client.FakturoidContext.RevokeRefreshTokenAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.Net.Http.HttpClient,System.Threading.CancellationToken)**.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the token is revoked.

#### RevokeRefreshTokenAsync(FakturoidContextOptions options, HttpClient httpClient, CancellationToken cancellationToken)

Revokes the refresh token in **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken** (Authorization Code Flow) without a context or an account name, and removes the access token
obtained with it from the built-in store and from **Graspea.Fakturoid.Client.FakturoidContextOptions.AccessTokenCache**, as **Graspea.Fakturoid.Client.FakturoidContext.RevokeRefreshTokenAsync(System.Threading.CancellationToken)** does.
Fakturoid documents: "Revoking deletes both access and refresh tokens (the user will need to allow integration access again if needed)."

| Parameter | Type | Description |
|---|---|---|
| options | [FakturoidContextOptions](#fakturoidcontextoptions-class) | The settings: **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientId**, **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientSecret** or **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientSecretProvider**,<br>            **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken** (required), **Graspea.Fakturoid.Client.FakturoidContextOptions.UserAgent**, **Graspea.Fakturoid.Client.FakturoidContextOptions.BaseAddress**, the timeouts and |
| httpClient | HttpClient | Optional HTTP client, used for this call only and never changed or disposed; null uses the default transport. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the token is revoked.

## FakturoidContextOptions Class

Namespace: Graspea.Fakturoid.Client

Settings of a **Graspea.Fakturoid.Client.FakturoidContext** and of its static methods. A context copies them when it is created, so changing the object afterwards has no effect on it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **AccountName** | string | Gets or sets the account name, the slug in the API URL. Required by the constructors; the static methods ignore it. |
| **ClientId** | string | Gets or sets the client ID of the OAuth 2 application. Required. |
| **ClientSecret** | string | Gets or sets the client secret of the OAuth 2 application. Required unless **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientSecretProvider** is set; setting both is an error. |
| **ClientSecretProvider** | Func<string> | Gets or sets a function that returns the client secret. It is called before every attempt, so a rotated secret is used by the next request<br>without a new context. Use it instead of **Graspea.Fakturoid.Client.FakturoidContextOptions.ClientSecret**; a null or empty result throws **System.InvalidOperationException** before any request. |
| **RefreshToken** | string | Gets or sets the refresh token of the Authorization Code Flow. Null or empty uses the Client Credentials Flow,<br>unless **Graspea.Fakturoid.Client.FakturoidContextOptions.OAuthFlow** is **Graspea.Fakturoid.Client.FakturoidOAuthFlow.AuthorizationCode**, which makes it an error. |
| **OAuthFlow** | [FakturoidOAuthFlow](#fakturoidoauthflow-enum) | Gets or sets the OAuth 2 flow. The default, **Graspea.Fakturoid.Client.FakturoidOAuthFlow.Automatic**, keeps the choice of earlier versions.<br>Set an explicit flow to have the settings checked before any request: **Graspea.Fakturoid.Client.FakturoidOAuthFlow.AuthorizationCode** requires **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken**<br>(null, empty or white space throws **System.ArgumentException**), and **Graspea.Fakturoid.Client.FakturoidOAuthFlow.ClientCredentials** forbids it.<br>A value that is not defined throws **System.ArgumentException**. The value is copied when a context is created. |
| **UserAgent** | string | Gets or sets the User-Agent header sent with every request. Required: Fakturoid wants the name of your application and a technical contact,<br>\<c\>"YourAppName (admin@example.com)"\</c\>, in printable ASCII, and rejects requests without it. |
| **AccessTokenCache** | [IFakturoidAccessTokenCache](#ifakturoidaccesstokencache-interface) | Gets or sets where the access tokens are kept. Set, the library reads it before every attempt and keeps no token of its own in front of it.<br>Null uses the built-in store: in memory, shared by all contexts of the process. |
| **BaseAddress** | Uri | Gets or sets the root of the API: an absolute https URI without user info, query or fragment; a missing trailing slash is added.<br>The default is \<c\>https://app.fakturoid.cz/api/v3/\</c\>. |
| **AttemptTimeout** | TimeSpan | Gets or sets the time one request may take: a token request or one attempt of an API request, including its body; for a download,<br>the time to the response headers and the longest pause of the body. The default is 30 seconds; **System.Threading.Timeout.InfiniteTimeSpan** turns it off.<br>When it runs out the attempt fails with **System.TimeoutException**, and the retry rules decide whether another one follows. |
| **OperationTimeout** | TimeSpan | Gets or sets the time one call may take, with its token request, retries and waits. The default is 100 seconds; **System.Threading.Timeout.InfiniteTimeSpan** turns it off.<br>A download is covered as a whole, including the copy into the caller's stream: the writes to the stream get the operation token, and a single stalled read<br>is still bounded by **Graspea.Fakturoid.Client.FakturoidContextOptions.AttemptTimeout**. When it runs out the call throws **System.TimeoutException**. |
| **MaxRetries** | int | Gets or sets how many times a failed request is sent again. The default is 3; 0 sends each request once.<br>HTTP 429 is retried for every method; 408, 500, 502, 503, 504, a failure without a response and an **Graspea.Fakturoid.Client.FakturoidContextOptions.AttemptTimeout** only for GET, PUT and DELETE,<br>or for POST and PATCH when **Graspea.Fakturoid.Client.FakturoidContextOptions.AllowWriteRetries** is set. The single resend after HTTP 401 with a new access token is not counted. |
| **AllowWriteRetries** | bool | Gets or sets whether POST and PATCH requests are retried like GET, PUT and DELETE (after HTTP 408, 500, 502, 503, 504, a failure without a response or **Graspea.Fakturoid.Client.FakturoidContextOptions.AttemptTimeout**).<br>The default is false, and the value is copied when the context is created. Set it only for a context whose writes are safe to repeat: a retried write the server had already<br>applied is applied twice, for example as a second invoice. A host that wants retried writes for some calls uses a second context, which shares the transport and the access tokens.<br>Without it, POST and PATCH are retried only after HTTP 429 and resent once after HTTP 401 with a new access token; both mean the server did not apply the request. |
| **RetryBaseDelay** | TimeSpan | Gets or sets the wait before the first retry when the server signals none; it doubles with every retry, with random jitter. The default is 1 second. |
| **MaxRetryDelay** | TimeSpan | Gets or sets the longest wait before a retry. When the server asks for a longer wait (Retry-After, or the reset time of the rate limit on HTTP 429),<br>or the wait would outlast **Graspea.Fakturoid.Client.FakturoidContextOptions.OperationTimeout**, the call fails at once. The default is 60 seconds. |
| **ConnectionLifetime** | TimeSpan | Gets or sets how long the default transport keeps a connection before it opens a new one, which resolves DNS again. The default is 5 minutes.<br>Only the default transport uses it, and it is one per process: the first context or static call that uses it sets the value, and one with another value throws **System.ArgumentException**. |
| **MaxConnectionsPerServer** | int? | Gets or sets the maximum number of concurrent connections of the default transport to the API host. Null means 20 on modern .NET and sets no limit on .NET Framework,<br>where a value set here is written to the API host's ServicePoint and so applies to all code of the process that calls the API host. In an app that targets .NET Framework 4.6.1 to 4.7.1,<br>the System.Net.Http 4.2.0.0 that the build adds for .NET Standard libraries writes the limit of every handler (\<c\>ServicePointManager.DefaultConnectionLimit\</c\> unless set)<br>on each request, so there the latest request to the API host sets the limit. Process-wide like **Graspea.Fakturoid.Client.FakturoidContextOptions.ConnectionLifetime**.<br>On .NET Framework the limit is the one of the API host and covers all connections. On .NET 8 and 9 (the .NET Standard 2.0 build) it applies to each handler: when the library<br>replaces its handler after **Graspea.Fakturoid.Client.FakturoidContextOptions.ConnectionLifetime**, the old handler keeps its connections until its running requests finish, so for that time the connections to the API host<br>can exceed the value by up to this value for each handler still finishing. |
| **Observer** | [FakturoidObserver](#fakturoidobserver-class) | Gets or sets the observer of the operations of the contexts and static calls created with these options; null (the default) observes nothing.<br>It is called on the flow of every call, so it must be thread-safe and quick. The context copies the reference when it is created. |
| **OnRefreshTokenRotated** | Func<[FakturoidRefreshTokenRotation](#fakturoidrefreshtokenrotation-class), CancellationToken, Task> | Gets or sets the function that receives a refresh token returned in the answer to a refresh_token grant when it is not blank and differs from **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken**.<br>Fakturoid's documented refresh response contains no refresh token and its documentation does not describe rotation; this is a safeguard for an answer that does.<br>Store **Graspea.Fakturoid.Client.FakturoidRefreshTokenRotation.RefreshToken** durably before the returned task completes, and only while the stored value still is<br>**Graspea.Fakturoid.Client.FakturoidRefreshTokenRotation.PreviousRefreshToken**; then create contexts with it. A context never changes its own refresh token.<br>Null (the default) keeps the behaviour of earlier versions: the returned value is not used. |
| **AllowInsecureBaseAddress** | bool | Lets the tests use http on a loopback IP address. Any other http address is still refused. |
| **UtcNow** | Func<DateTimeOffset> | The clock of token expiry, of Retry-After dates and of the remaining operation time; the tests replace it. |
| **Delay** | Func<TimeSpan, CancellationToken, Task> | The wait before a retry; the tests replace it. |
| **Jitter** | Func<double> | The jitter of the back-off, a number from 0 to 1; the tests replace it. |
## FakturoidCreateOnlyAttribute Class

Namespace: Graspea.Fakturoid.Client

Base class: Attribute

Marks a member sent on create only; update (PATCH) bodies skip it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **TypeId** | Object |  |
## FakturoidDateConverter Class

Namespace: Graspea.Fakturoid.Client

Base class: JsonConverter<DateTime>

Writes a date-only API attribute as yyyy-MM-dd; reads any ISO 8601 date or date-time.

### Properties

| Name | Type | Summary |
|---|---|---|
| **HandleNull** | bool |  |
| **Type** | Type |  |
| **ConverterStrategy** | ConverterStrategy |  |
| **SupportsCreateObjectDelegate** | bool |  |
| **CanPopulate** | bool |  |
| **CanUseDirectReadOrWrite** | bool |  |
| **CanHaveMetadata** | bool |  |
| **CanBePolymorphic** | bool |  |
| **RequiresReadAhead** | bool |  |
| **IsRootLevelMultiContentStreamingConverter** | bool |  |
| **UsesDefaultHandleNull** | bool |  |
| **HandleNullOnRead** | bool |  |
| **HandleNullOnWrite** | bool |  |
| **SourceConverterForCastingConverter** | JsonConverter |  |
| **ElementType** | Type |  |
| **KeyType** | Type |  |
| **NullableElementConverter** | JsonConverter |  |
| **IsValueType** | bool |  |
| **IsInternalConverter** | bool |  |
| **IsInternalConverterForNumberType** | bool |  |
| **IsConvertibleCollection** | bool |  |
| **ConstructorIsParameterized** | bool |  |
| **ConstructorInfo** | ConstructorInfo |  |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)](#readref-utf8jsonreader-reader-type-typetoconvert-jsonserializeroptions-options) | DateTime | Reads an ISO 8601 date or date-time. |
| [Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)](#writeutf8jsonwriter-writer-datetime-value-jsonserializeroptions-options) | void | Writes the date part as yyyy-MM-dd. |
### Methods

#### Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)

Reads an ISO 8601 date or date-time.



#### Returns

DateTime



#### Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)

Writes the date part as yyyy-MM-dd.



## FakturoidDefaultTransport Class

Namespace: Graspea.Fakturoid.Client

The HTTP transport of the contexts and static calls that get none of their own: one per process, created on first use and never disposed.
Its connections are retired after **Graspea.Fakturoid.Client.FakturoidContextOptions.ConnectionLifetime**, so a new connection resolves DNS again; the first user
sets that and **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxConnectionsPerServer** for the whole process.
Cookies and automatic redirects are off; proxy, TLS and decompression stay as the host has them, and no process-wide networking setting is written
except the connection limit of the API host on .NET Framework (see **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxConnectionsPerServer**).

## FakturoidEventSource Class

Namespace: Graspea.Fakturoid.Client

Base class: EventSource

The events of the library, under the name <c>Graspea-Fakturoid-Client</c>: listen with an **System.Diagnostics.Tracing.EventListener**, dotnet-trace or PerfView.
Payloads are fixed: methods, path templates such as <c>invoices/{id}.json</c> (never the account name, a record ID or the query string), counts, status codes and type names; never a header, a body, a token, a secret or a cache key.
A retry is Informational; Warning is reserved for a call that finally failed, once per call. A call the caller cancelled logs no failure.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Name** | string |  |
| **Guid** | Guid |  |
| **Settings** | EventSourceSettings |  |
| **ConstructionException** | Exception |  |
| **ProviderMetadata** | ReadOnlySpan<byte> |  |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ObserverFailed(string hook, string exceptionType)](#observerfailedstring-hook-string-exceptiontype) | void |  |
| [RequestFailed(string method, string path, int attempts, string reason)](#requestfailedstring-method-string-path-int-attempts-string-reason) | void |  |
| [RequestRetry(string method, string path, int attempt, string reason, long delayMilliseconds)](#requestretrystring-method-string-path-int-attempt-string-reason-long-delaymilliseconds) | void |  |
| [RequestStart(string method, string path, int attempt)](#requeststartstring-method-string-path-int-attempt) | void |  |
| [RequestStop(string method, string path, int attempt, int status, long elapsedMilliseconds)](#requeststopstring-method-string-path-int-attempt-int-status-long-elapsedmilliseconds) | void |  |
| [TokenAcquired(string flow, string source, long secondsToExpiry)](#tokenacquiredstring-flow-string-source-long-secondstoexpiry) | void |  |
| [TokenCacheFailed(string operation, string exceptionType)](#tokencachefailedstring-operation-string-exceptiontype) | void |  |
| [TokenRefused(string path)](#tokenrefusedstring-path) | void |  |
### Methods

#### ObserverFailed(string hook, string exceptionType)





#### RequestFailed(string method, string path, int attempts, string reason)





#### RequestRetry(string method, string path, int attempt, string reason, long delayMilliseconds)





#### RequestStart(string method, string path, int attempt)





#### RequestStop(string method, string path, int attempt, int status, long elapsedMilliseconds)





#### TokenAcquired(string flow, string source, long secondsToExpiry)





#### TokenCacheFailed(string operation, string exceptionType)





#### TokenRefused(string path)





## FakturoidException Class

Namespace: Graspea.Fakturoid.Client

Base class: Exception

The exception representing error returned by Fakturoid API.

### Properties

| Name | Type | Summary |
|---|---|---|
| **StatusCode** | HttpStatusCode? | Gets the HTTP status code of the response. |
| **UnusableToken** | bool | Gets or sets whether this is a 200 answer of the token endpoint without a usable token; the observer classifies it as \<c\>unusable_token\</c\>. |
| **ResponseHeaders** | IReadOnlyDictionary<string, IReadOnlyList<string>> | Gets a copy of the response and content headers, keyed case-insensitively.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) a value that holds a secret the library sent, as it is or percent-encoded, is replaced whole with \<c\>***\</c\>, and a header whose name holds one is left out. See **Graspea.Fakturoid.Client.FakturoidException.ResponseBody**. |
| **ResponseBody** | string | Gets the HTTP response body as string. It is the server's text: it can repeat values you sent.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) this property is always null, because the raw answer can repeat what the library sent (client secret, refresh token, authorization code). **Graspea.Fakturoid.Client.FakturoidException.ErrorCode** and **Graspea.Fakturoid.Client.FakturoidException.ErrorDescription** stay for diagnostics.<br>For every other endpoint it is the raw body. |
| **Errors** | IEnumerable<KeyValuePair<string, string>> | Gets the errors returned by Fakturoid API. |
| **ErrorCode** | string | Gets the error code from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body, e.g. \<c\>document_locked\</c\>. |
| **ErrorDescription** | string | Gets the error description from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body. |
| **Message** | string | Gets a message that describes the current exception, including the error description returned by the API when there is one. |
| **TargetSite** | MethodBase |  |
| **Data** | IDictionary |  |
| **InnerException** | Exception |  |
| **HelpLink** | string |  |
| **Source** | string |  |
| **HResult** | int |  |
| **StackTrace** | string |  |
### Constructors

| Name | Summary |
|---|---|
| [FakturoidException()](#fakturoidexception) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string message)](#fakturoidexceptionstring-message) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string format, Object[] args)](#fakturoidexceptionstring-format-object-args) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string message, Exception innerException)](#fakturoidexceptionstring-message-exception-innerexception) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string format, Exception innerException, Object[] args)](#fakturoidexceptionstring-format-exception-innerexception-object-args) | Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class. |
### Constructors

#### FakturoidException()

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class.



#### FakturoidException(string message)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| message | string | The message that describes the error. |


#### FakturoidException(string format, Object[] args)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| format | string | The format. |
| args | Object[] | The args. |


#### FakturoidException(string message, Exception innerException)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| message | string | The error message that explains the reason for the exception. |
| innerException | Exception | The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. |


#### FakturoidException(string format, Exception innerException, Object[] args)

Initializes a new instance of the **Graspea.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| format | string | The format. |
| innerException | Exception | The inner exception. |
| args | Object[] | The args. |


## FakturoidExtensionMethods Class

Namespace: Graspea.Fakturoid.Client



### Methods

| Name | Returns | Summary |
|---|---|---|
| [FakturoidJsonContent(Object value, JsonSerializerOptions options)](#fakturoidjsoncontentobject-value-jsonserializeroptions-options) | string | Serializes a request body to JSON. A null value gives an empty string, which is sent as empty content. |
### Methods

#### FakturoidJsonContent(Object value, JsonSerializerOptions options)

Serializes a request body to JSON. A null value gives an empty string, which is sent as empty content.



#### Returns

string



## FakturoidInvalidGrantException Class

Namespace: Graspea.Fakturoid.Client

Base class: [FakturoidException](#fakturoidexception-class)

Thrown when the OAuth token endpoint answers <c>invalid_grant</c>. The library does not retry it.
Fakturoid does not document which situations produce it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **StatusCode** | HttpStatusCode? | Gets the HTTP status code of the response. |
| **UnusableToken** | bool | Gets or sets whether this is a 200 answer of the token endpoint without a usable token; the observer classifies it as \<c\>unusable_token\</c\>. |
| **ResponseHeaders** | IReadOnlyDictionary<string, IReadOnlyList<string>> | Gets a copy of the response and content headers, keyed case-insensitively.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) a value that holds a secret the library sent, as it is or percent-encoded, is replaced whole with \<c\>***\</c\>, and a header whose name holds one is left out. See **Graspea.Fakturoid.Client.FakturoidException.ResponseBody**. |
| **ResponseBody** | string | Gets the HTTP response body as string. It is the server's text: it can repeat values you sent.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) this property is always null, because the raw answer can repeat what the library sent (client secret, refresh token, authorization code). **Graspea.Fakturoid.Client.FakturoidException.ErrorCode** and **Graspea.Fakturoid.Client.FakturoidException.ErrorDescription** stay for diagnostics.<br>For every other endpoint it is the raw body. |
| **Errors** | IEnumerable<KeyValuePair<string, string>> | Gets the errors returned by Fakturoid API. |
| **ErrorCode** | string | Gets the error code from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body, e.g. \<c\>document_locked\</c\>. |
| **ErrorDescription** | string | Gets the error description from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body. |
| **Message** | string | Gets a message that describes the current exception, including the error description returned by the API when there is one. |
| **TargetSite** | MethodBase |  |
| **Data** | IDictionary |  |
| **InnerException** | Exception |  |
| **HelpLink** | string |  |
| **Source** | string |  |
| **HResult** | int |  |
| **StackTrace** | string |  |
## FakturoidJson Class

Namespace: Graspea.Fakturoid.Client

Serializer options shared by the whole library.

## FakturoidOAuthFlow Enum

Namespace: Graspea.Fakturoid.Client

The OAuth 2 flow of **Graspea.Fakturoid.Client.FakturoidContextOptions.OAuthFlow**.

### Values

| Name | Summary |
|---|---|
| **Automatic** | Chosen from **Graspea.Fakturoid.Client.FakturoidContextOptions.RefreshToken**: a refresh token selects the Authorization Code Flow, none (null or empty) the Client Credentials Flow.<br>This is the behaviour of earlier versions. |
| **ClientCredentials** | The Client Credentials Flow. A refresh token is an error. |
| **AuthorizationCode** | The Authorization Code Flow. A missing refresh token is an error, except for **Graspea.Fakturoid.Client.FakturoidContext.ExchangeAuthorizationCodeAsync(Graspea.Fakturoid.Client.FakturoidContextOptions,System.String,System.String,System.Net.Http.HttpClient,System.Threading.CancellationToken)**, which obtains one. |
## FakturoidObserver Class

Namespace: Graspea.Fakturoid.Client

Receives the operations of the calls made with the options that carry it (**Graspea.Fakturoid.Client.FakturoidContextOptions.Observer**). Every hook is called synchronously,
inside an async method of the library, on the flow of the call: an ambient value set in a *Starting hook (such as <c>Activity.Current</c>) is in effect for the requests
that follow and is gone when the library method returns. The base methods do nothing. Within 3.x this class and its payload types change only by additions:
new hooks are virtual methods that do nothing, new information is new get-only properties. A hook that throws is caught and reported on the event source;
it never changes the outcome of a call. The string properties of the payloads hold no secret, header, body, entity ID or query value (**Graspea.Fakturoid.Client.FakturoidOperation.AccountName** is the account slug), and the payloads are valid during the hook only. **Graspea.Fakturoid.Client.FakturoidOperation.Error** is the exception the caller gets, with the server's message, response headers and body.

### Methods

| Name | Returns | Summary |
|---|---|---|
| [OperationEnded(FakturoidOperation operation, Object state)](#operationendedfakturoidoperation-operation-object-state) | void | Called exactly once for every operation that started, also when **Graspea.Fakturoid.Client.FakturoidObserver.OperationStarting(Graspea.Fakturoid.Client.FakturoidOperation)** threw (**state** is then null). |
| [OperationStarting(FakturoidOperation operation)](#operationstartingfakturoidoperation-operation) | Object | Called when an operation starts: one API request with its token, retries, waits and the reading of its result, or one token-only call. |
| [RetryScheduled(FakturoidOperation operation, Object state, FakturoidRetry retry)](#retryscheduledfakturoidoperation-operation-object-state-fakturoidretry-retry) | void | Called when a failed attempt is going to be retried, before the wait. |
| [TokenCacheFailed(FakturoidTokenCacheFailure failure)](#tokencachefailedfakturoidtokencachefailure-failure) | void | Called when the access-token cache threw and the call went on without it (the cache fails open). |
| [TokenRequestEnded(FakturoidTokenRequest request, Object state)](#tokenrequestendedfakturoidtokenrequest-request-object-state) | void | Called when a token request that started has ended, whatever the outcome. |
| [TokenRequestStarting(FakturoidTokenRequest request)](#tokenrequeststartingfakturoidtokenrequest-request) | Object | Called when a token request starts. Only the call that leads the token request for the token store sees it; callers that wait for it see none. |
### Methods

#### OperationEnded(FakturoidOperation operation, Object state)

Called exactly once for every operation that started, also when **Graspea.Fakturoid.Client.FakturoidObserver.OperationStarting(Graspea.Fakturoid.Client.FakturoidOperation)** threw (**state** is then null).

| Parameter | Type | Description |
|---|---|---|
| operation | [FakturoidOperation](#fakturoidoperation-class) | The operation, with its outcome. |
| state | Object | What **Graspea.Fakturoid.Client.FakturoidObserver.OperationStarting(Graspea.Fakturoid.Client.FakturoidOperation)** returned. |


#### OperationStarting(FakturoidOperation operation)

Called when an operation starts: one API request with its token, retries, waits and the reading of its result, or one token-only call.

| Parameter | Type | Description |
|---|---|---|
| operation | [FakturoidOperation](#fakturoidoperation-class) | The operation; only its name, method, event and account are known yet. |


#### Returns

Object

A state object that the other hooks of this operation receive, or null.

#### RetryScheduled(FakturoidOperation operation, Object state, FakturoidRetry retry)

Called when a failed attempt is going to be retried, before the wait.

| Parameter | Type | Description |
|---|---|---|
| operation | [FakturoidOperation](#fakturoidoperation-class) | The operation. |
| state | Object | What **Graspea.Fakturoid.Client.FakturoidObserver.OperationStarting(Graspea.Fakturoid.Client.FakturoidOperation)** returned. |
| retry | [FakturoidRetry](#fakturoidretry-class) | The retry. |


#### TokenCacheFailed(FakturoidTokenCacheFailure failure)

Called when the access-token cache threw and the call went on without it (the cache fails open).

| Parameter | Type | Description |
|---|---|---|
| failure | [FakturoidTokenCacheFailure](#fakturoidtokencachefailure-class) | The failure. |


#### TokenRequestEnded(FakturoidTokenRequest request, Object state)

Called when a token request that started has ended, whatever the outcome.

| Parameter | Type | Description |
|---|---|---|
| request | [FakturoidTokenRequest](#fakturoidtokenrequest-class) | The token request, with its outcome. |
| state | Object | What **Graspea.Fakturoid.Client.FakturoidObserver.TokenRequestStarting(Graspea.Fakturoid.Client.FakturoidTokenRequest)** returned. |


#### TokenRequestStarting(FakturoidTokenRequest request)

Called when a token request starts. Only the call that leads the token request for the token store sees it; callers that wait for it see none.

| Parameter | Type | Description |
|---|---|---|
| request | [FakturoidTokenRequest](#fakturoidtokenrequest-class) | The token request. |


#### Returns

Object

A state object that **Graspea.Fakturoid.Client.FakturoidObserver.TokenRequestEnded(Graspea.Fakturoid.Client.FakturoidTokenRequest,System.Object)** receives, or null.

## FakturoidObserverGuard Class

Namespace: Graspea.Fakturoid.Client

Calls the hooks of a **Graspea.Fakturoid.Client.FakturoidObserver** so that none of them can change the outcome of a call: an exception is caught and written to the event source.
Every method does nothing for a null observer.

## FakturoidOperation Class

Namespace: Graspea.Fakturoid.Client

One operation: one API request with its token, retries, waits and the reading of its result, or one token-only call.
Its strings hold no secret, header, body, entity ID or query value other than a known event action. The library sets the outcome before it calls the hook that reads it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Name** | string | Gets the name of the operation: the method and the path template, for example \<c\>GET invoices/{id}.json\</c\> or \<c\>POST invoices/{id}/fire.json\</c\>, or \<c\>GetAccessToken\</c\>. |
| **Method** | string | Gets the HTTP method (\<c\>GET\</c\>, \<c\>POST\</c\>, \<c\>PUT\</c\>, \<c\>PATCH\</c\> or \<c\>DELETE\</c\>); null for \<c\>GetAccessToken\</c\>. |
| **Event** | string | Gets the event action of a \<c\>fire.json\</c\> request (\<c\>{value}\</c\> when it is not a known one); null for any other request. |
| **AccountName** | string | Gets the account name of the context; null for the static calls. |
| **StatusCode** | int? | Gets the status code of the final attempt's API response; null when it got none. |
| **Retries** | int | Gets the number of retries, which **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetries** limits; the resend after HTTP 401 is not one. |
| **TokenRefused** | bool | Gets whether the API refused the access token and the call was resent once with a new one. |
| **Error** | Exception | Gets the exception the caller gets; null on success. It carries the server's message, response headers and body, which can repeat submitted values and identifiers:<br>an observer that records it must keep those out of its output (record **Graspea.Fakturoid.Client.FakturoidOperation.ErrorType** instead). |
| **ErrorType** | string | Gets the classification of **Graspea.Fakturoid.Client.FakturoidOperation.Error**: \<c\>invalid_grant\</c\>, \<c\>unusable_token\</c\>, \<c\>refresh_token_handover\</c\> (when \<c\>OnRefreshTokenRotated\</c\> threw), the status code as a string when it is 400 or above (for example \<c\>503\</c\>), or the full name of the exception type;<br>null on success and when the caller cancelled. |
| **FailureCause** | string | Gets why the call gave up: \<c\>not_retryable\</c\>, \<c\>retries_exhausted\</c\>, \<c\>delay_too_long\</c\>, \<c\>no_time_left\</c\> or \<c\>operation_timeout\</c\>; null on success and when the caller cancelled. |
| **Canceled** | bool | Gets whether the call ended because the caller's token was cancelled. |
| **NameFactory** | Func<string> | Computes **Graspea.Fakturoid.Client.FakturoidOperation.Name** on first read, so an observer that does not read it costs nothing. |
## FakturoidOperationName Class

Namespace: Graspea.Fakturoid.Client

Derives the low-cardinality name of an operation from its method and URI: <c>GET invoices/{id}.json</c>. Only the literal segments the library itself sends
are kept; any other segment is a placeholder, so no entity ID, slug or free value reaches a name, and the query string never does.

## FakturoidOperationScope Class

Namespace: Graspea.Fakturoid.Client

One observed operation: the payload the observer sees, the state it returned, and the guarantee that **Graspea.Fakturoid.Client.FakturoidObserver.OperationEnded(Graspea.Fakturoid.Client.FakturoidOperation,System.Object)** is called once.
Whoever opens a scope ends it, in a <c>finally</c>, and records the exception in an exception filter (<c>when (scope?.Record(ex) == true)</c>, which is never true,
so no stack is touched). A scope belongs to one flow and is not thread-safe. Without an observer there is no scope (null), and the pipeline allocates nothing.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Observer** | [FakturoidObserver](#fakturoidobserver-class) |  |
| **Operation** | [FakturoidOperation](#fakturoidoperation-class) |  |
| **State** | Object | Gets what **Graspea.Fakturoid.Client.FakturoidObserver.OperationStarting(Graspea.Fakturoid.Client.FakturoidOperation)** returned, or null. |
## FakturoidPipeline Class

Namespace: Graspea.Fakturoid.Client

Sends the requests of one context or one static call. Every attempt builds a new request from the settings: an absolute URI under the base address,
and Authorization, Accept and User-Agent on the message, with the access token read right before it. The client it gets is never changed,
and no **System.Net.Http.HttpResponseMessage** leaves it. Timeouts use linked token sources, never HttpClient.Timeout; failed attempts are retried
by the rules of **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetries**, and an HTTP 401 is resent once with a new access token.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Options** | [FakturoidContextOptions](#fakturoidcontextoptions-class) | Gets the checked settings. |
| **RateLimit** | [FakturoidRateLimit](#fakturoidratelimit-class) | Gets the rate-limit state of the most recent response that carried it; last writer wins. |
## FakturoidRateLimit Class

Namespace: Graspea.Fakturoid.Client

Rate-limit state reported by the API in the X-RateLimit-Policy and X-RateLimit response headers.

### Properties

| Name | Type | Summary |
|---|---|---|
| **PolicyQuantity** | int? | Gets the maximum number of requests per window (\<c\>q\</c\> of the X-RateLimit-Policy header). |
| **PolicyInterval** | int? | Gets the length of the window in seconds (\<c\>w\</c\> of the X-RateLimit-Policy header). |
| **RemainingQuantity** | int? | Gets the number of requests left in the current window (\<c\>r\</c\> of the X-RateLimit header). |
| **RemainingInterval** | int? | Gets the number of seconds until the current window resets (\<c\>t\</c\> of the X-RateLimit header). |
## FakturoidRateLimitException Class

Namespace: Graspea.Fakturoid.Client

Base class: [FakturoidException](#fakturoidexception-class)

Thrown when the API answers 429 Too Many Requests and the library does not retry: **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetries** is used up,
or the wait the server asks for (**Graspea.Fakturoid.Client.FakturoidRateLimitException.RetryAfter**) is longer than **Graspea.Fakturoid.Client.FakturoidContextOptions.MaxRetryDelay** or the time left of the call.
The quota and window come from the rate-limit headers (e.g. 400 requests per 60 s).

### Properties

| Name | Type | Summary |
|---|---|---|
| **RetryAfterFromHeader** | bool | Gets whether **Graspea.Fakturoid.Client.FakturoidRateLimitException.RetryAfter** comes from the Retry-After header (true) or from the reset time of the rate limit (false); for the observer's delay source. |
| **RetryAfter** | TimeSpan? | Gets the wait the server asked for before the next request: the Retry-After header (seconds or a date), else the reset time of the rate limit. |
| **RateLimit** | [FakturoidRateLimit](#fakturoidratelimit-class) | Gets the rate-limit state reported with the response. |
| **PolicyQuantity** | int? | Gets the maximum number of requests per window. |
| **PolicyInterval** | int? | Gets the length of the window in seconds. |
| **RemainingQuantity** | int? | Gets the number of requests left in the current window. |
| **RemainingInterval** | int? | Gets the number of seconds until the window resets. |
| **StatusCode** | HttpStatusCode? | Gets the HTTP status code of the response. |
| **UnusableToken** | bool | Gets or sets whether this is a 200 answer of the token endpoint without a usable token; the observer classifies it as \<c\>unusable_token\</c\>. |
| **ResponseHeaders** | IReadOnlyDictionary<string, IReadOnlyList<string>> | Gets a copy of the response and content headers, keyed case-insensitively.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) a value that holds a secret the library sent, as it is or percent-encoded, is replaced whole with \<c\>***\</c\>, and a header whose name holds one is left out. See **Graspea.Fakturoid.Client.FakturoidException.ResponseBody**. |
| **ResponseBody** | string | Gets the HTTP response body as string. It is the server's text: it can repeat values you sent.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) this property is always null, because the raw answer can repeat what the library sent (client secret, refresh token, authorization code). **Graspea.Fakturoid.Client.FakturoidException.ErrorCode** and **Graspea.Fakturoid.Client.FakturoidException.ErrorDescription** stay for diagnostics.<br>For every other endpoint it is the raw body. |
| **Errors** | IEnumerable<KeyValuePair<string, string>> | Gets the errors returned by Fakturoid API. |
| **ErrorCode** | string | Gets the error code from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body, e.g. \<c\>document_locked\</c\>. |
| **ErrorDescription** | string | Gets the error description from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body. |
| **Message** | string | Gets a message that describes the current exception, including the error description returned by the API when there is one. |
| **TargetSite** | MethodBase |  |
| **Data** | IDictionary |  |
| **InnerException** | Exception |  |
| **HelpLink** | string |  |
| **Source** | string |  |
| **HResult** | int |  |
| **StackTrace** | string |  |
## FakturoidReadOnlyAttribute Class

Namespace: Graspea.Fakturoid.Client

Base class: Attribute

Marks a member the API returns but never accepts; it is read, never written.

### Properties

| Name | Type | Summary |
|---|---|---|
| **TypeId** | Object |  |
## FakturoidRefreshTokenHandoverException Class

Namespace: Graspea.Fakturoid.Client

Base class: [FakturoidException](#fakturoidexception-class)

Thrown to the call that led a token request when **Graspea.Fakturoid.Client.FakturoidContextOptions.OnRefreshTokenRotated** threw.
The access token of that answer was stored and other calls use it; this call sent no API request and is not retried. The returned refresh token is lost unless
the function stored it. **System.Exception.InnerException** is the exception of the function and holds whatever the function put there: do not put the token into it.
The message of this exception holds no token; log it rather than **System.Exception.ToString**, which includes the inner exception.

### Properties

| Name | Type | Summary |
|---|---|---|
| **StatusCode** | HttpStatusCode? | Gets the HTTP status code of the response. |
| **UnusableToken** | bool | Gets or sets whether this is a 200 answer of the token endpoint without a usable token; the observer classifies it as \<c\>unusable_token\</c\>. |
| **ResponseHeaders** | IReadOnlyDictionary<string, IReadOnlyList<string>> | Gets a copy of the response and content headers, keyed case-insensitively.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) a value that holds a secret the library sent, as it is or percent-encoded, is replaced whole with \<c\>***\</c\>, and a header whose name holds one is left out. See **Graspea.Fakturoid.Client.FakturoidException.ResponseBody**. |
| **ResponseBody** | string | Gets the HTTP response body as string. It is the server's text: it can repeat values you sent.<br>For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) this property is always null, because the raw answer can repeat what the library sent (client secret, refresh token, authorization code). **Graspea.Fakturoid.Client.FakturoidException.ErrorCode** and **Graspea.Fakturoid.Client.FakturoidException.ErrorDescription** stay for diagnostics.<br>For every other endpoint it is the raw body. |
| **Errors** | IEnumerable<KeyValuePair<string, string>> | Gets the errors returned by Fakturoid API. |
| **ErrorCode** | string | Gets the error code from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body, e.g. \<c\>document_locked\</c\>. |
| **ErrorDescription** | string | Gets the error description from an \<c\>{ "error": ..., "error_description": ... }\</c\> response body. |
| **Message** | string | Gets a message that describes the current exception, including the error description returned by the API when there is one. |
| **TargetSite** | MethodBase |  |
| **Data** | IDictionary |  |
| **InnerException** | Exception |  |
| **HelpLink** | string |  |
| **Source** | string |  |
| **HResult** | int |  |
| **StackTrace** | string |  |
## FakturoidRefreshTokenRotation Class

Namespace: Graspea.Fakturoid.Client

A refresh token, returned in the answer to a refresh_token grant, that differs from the one sent: the argument of **Graspea.Fakturoid.Client.FakturoidContextOptions.OnRefreshTokenRotated**.
Both values are secrets: **Graspea.Fakturoid.Client.FakturoidRefreshTokenRotation.ToString** returns neither; do not log or serialize the object.

### Properties

| Name | Type | Summary |
|---|---|---|
| **PreviousRefreshToken** | string | Gets the refresh token that was sent: find the stored connection with it, and replace the stored value only while it still is this one. |
| **RefreshToken** | string | Gets the refresh token the answer carried. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ToString()](#tostring) | string | Returns the type name, never a token. |
### Methods

#### ToString()

Returns the type name, never a token.



#### Returns

string

The type name.

## FakturoidResponse Struct

Namespace: Graspea.Fakturoid.Client

A successful response, already read and disposed.

### Properties

| Name | Type | Summary |
|---|---|---|
| **StatusCode** | HttpStatusCode |  |
| **Location** | Uri |  |
| **Body** | string |  |
| **Token** | [FakturoidCachedAccessToken](#fakturoidcachedaccesstoken-class) | Gets the access token of a call that only gets a token; null for a request. |
## FakturoidRetry Class

Namespace: Graspea.Fakturoid.Client

One retry of an operation, going to happen after the wait.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Attempt** | int | Gets the number of the attempt that failed, starting at 1. |
| **ErrorType** | string | Gets the classification of the failure that is retried, as **Graspea.Fakturoid.Client.FakturoidOperation.ErrorType**. |
| **Delay** | TimeSpan | Gets the wait before the retry. |
| **DelaySource** | string | Gets where the wait comes from: \<c\>retry_after\</c\>, \<c\>rate_limit_reset\</c\> or \<c\>back_off\</c\>. |
## FakturoidTokenCacheFailure Class

Namespace: Graspea.Fakturoid.Client

A failure of the access-token cache that the call survived (the cache fails open).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Operation** | string | Gets the cache operation that threw: \<c\>get\</c\>, \<c\>set\</c\> or \<c\>remove\</c\>. |
| **ErrorType** | string | Gets the full name of the exception type the cache threw. |
## FakturoidTokenRequest Class

Namespace: Graspea.Fakturoid.Client

One request for an access token, led by the call that needs it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **GrantType** | string | Gets the OAuth 2 grant: \<c\>client_credentials\</c\> or \<c\>refresh_token\</c\>. |
| **StatusCode** | int? | Gets the status code of the token endpoint; null when it did not answer. |
| **ErrorType** | string | Gets the classification of the failure, as **Graspea.Fakturoid.Client.FakturoidOperation.ErrorType**; null on success and when the request was abandoned. |
| **Abandoned** | bool | Gets whether the call that led the request was cancelled or ran out of time, so another call has to lead a new one. A failure of any other kind is not an abandonment. |
| **RefreshTokenRotated** | bool | Gets whether the answer to a refresh_token grant carried a refresh token that differs from the one sent. The token itself is never part of a payload. |
## FakturoidTokenResult Class

Namespace: Graspea.Fakturoid.Client

The outcome of getting an access token for one attempt: a token, a failure of the token request (an error status, no response or the attempt timeout),
or, between a leader and its waiters only, **Graspea.Fakturoid.Client.FakturoidTokenResult.Abandoned**.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Token** | [FakturoidCachedAccessToken](#fakturoidcachedaccesstoken-class) |  |
| **RotatedRefreshToken** | string | Gets the refresh token a refresh_token grant answered with when it is not blank and differs from the one sent; only between the token request and its leader.<br>The store takes it out before the result is shared, so the callers that wait never see it. |
| **Failure** | Exception |  |
| **FailureInfo** | ExceptionDispatchInfo | Gets the failure captured once, so that every caller that waited for it throws it with its original stack trace and adds only its own frames. |
| **KeepCopy** | bool | Whether the store keeps the token: always without a cache; with a cache only after one of its calls threw, as the fail-open copy. |
## FakturoidTokenStore Class

Namespace: Graspea.Fakturoid.Client

The access tokens of the process, one entry per credential key, never per account, context or client. Without a supplied cache the entries hold the tokens;
with one they hold only the token request in flight, the refused token and, after a cache call threw, a fail-open copy that is read after the cache, never before it.
One token request at a time per key: the first caller leads it and the others wait for its result.

## FakturoidTransport Class

Namespace: Graspea.Fakturoid.Client

Base class: MulticastDelegate

Gives the HTTP client for one operation; the lease, when there is one, is disposed when the operation ends.

### Properties

| Name | Type | Summary |
|---|---|---|
| **HasSingleTarget** | bool |  |
| **Target** | Object |  |
| **Method** | MethodInfo |  |
### Constructors

| Name | Summary |
|---|---|
| [FakturoidTransport(Object object, IntPtr method)](#fakturoidtransportobject-object-intptr-method) |  |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [BeginInvoke(out IDisposable lease, AsyncCallback callback, Object object)](#begininvokeout-idisposable-lease-asynccallback-callback-object-object) | IAsyncResult |  |
| [EndInvoke(out IDisposable lease, IAsyncResult result)](#endinvokeout-idisposable-lease-iasyncresult-result) | HttpClient |  |
| [Invoke(out IDisposable lease)](#invokeout-idisposable-lease) | HttpClient |  |
### Constructors

#### FakturoidTransport(Object object, IntPtr method)





### Methods

#### BeginInvoke(out IDisposable lease, AsyncCallback callback, Object object)





#### Returns

IAsyncResult



#### EndInvoke(out IDisposable lease, IAsyncResult result)





#### Returns

HttpClient



#### Invoke(out IDisposable lease)





#### Returns

HttpClient



## IFakturoidAccessTokenCache Interface

Namespace: Graspea.Fakturoid.Client

Stores OAuth access tokens outside a **Graspea.Fakturoid.Client.FakturoidContext**, so that contexts and processes share them instead of each requesting its own.
Implement it over your store (memory, a database, Redis, or memory in front of one of them) and set it as **Graspea.Fakturoid.Client.FakturoidContextOptions.AccessTokenCache**.
Implementations must be safe for concurrent calls.

### Remarks

**Graspea.Fakturoid.Client.IFakturoidAccessTokenCache.GetAsync(System.String,System.Threading.CancellationToken)** runs before every attempt, and the library keeps no token of its own in front of it; keep a memory layer in front of a store across the network.
The keys are opaque and contain no secret in clear. The values are bearer tokens: protect the store accordingly.
The cache is an optimization: when a method throws, the library works as without a cache, unless the cancellation token it passed is cancelled; then the exception ends the call.
Failures are reported on the event source <c>Graspea-Fakturoid-Client</c> by their type only; log the details in your implementation.

### Methods

| Name | Returns | Summary |
|---|---|---|
| [GetAsync(string key, CancellationToken cancellationToken)](#getasyncstring-key-cancellationtoken-cancellationtoken) | Task<[FakturoidCachedAccessToken](#fakturoidcachedaccesstoken-class)> | Gets the token stored under the key. |
| [RemoveAsync(string key, string accessToken, CancellationToken cancellationToken)](#removeasyncstring-key-string-accesstoken-cancellationtoken-cancellationtoken) | Task | Removes the entry under the key, but only while it still holds the given access token, so that a newer token stored by another context or process stays.<br>Called after the API refuses the token (HTTP 401) and after the refresh token is revoked. |
| [SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken)](#setasyncstring-key-fakturoidcachedaccesstoken-token-cancellationtoken-cancellationtoken) | Task | Stores the token under the key, replacing any previous one. Keep it no longer than until **Graspea.Fakturoid.Client.Models.FakturoidCachedAccessToken.ExpiresAt**. |
### Methods

#### GetAsync(string key, CancellationToken cancellationToken)

Gets the token stored under the key.

| Parameter | Type | Description |
|---|---|---|
| key | string | The cache key. |
| cancellationToken | CancellationToken | The cancellation token of the caller's operation. |


#### Returns

Task<[FakturoidCachedAccessToken](#fakturoidcachedaccesstoken-class)>

The stored token, or null when there is none.

#### RemoveAsync(string key, string accessToken, CancellationToken cancellationToken)

Removes the entry under the key, but only while it still holds the given access token, so that a newer token stored by another context or process stays.
Called after the API refuses the token (HTTP 401) and after the refresh token is revoked.

| Parameter | Type | Description |
|---|---|---|
| key | string | The cache key. |
| accessToken | string | The access token to remove. |
| cancellationToken | CancellationToken | The cancellation token of the caller's operation. |


#### Returns

Task

A task that completes when the token is removed.

#### SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken)

Stores the token under the key, replacing any previous one. Keep it no longer than until **Graspea.Fakturoid.Client.Models.FakturoidCachedAccessToken.ExpiresAt**.

| Parameter | Type | Description |
|---|---|---|
| key | string | The cache key. |
| token | [FakturoidCachedAccessToken](#fakturoidcachedaccesstoken-class) | The token to store. |
| cancellationToken | CancellationToken | The cancellation token of the caller's operation. |


#### Returns

Task

A task that completes when the token is stored.

## Lease Class

Namespace: Graspea.Fakturoid.Client

One handler of the recycling. Each counts the operations that rented it, so an operation that outlives any number of recycles returns to its own.

### Methods

| Name | Returns | Summary |
|---|---|---|
| [Dispose()](#dispose) | void | Returns one rent; the last return of a retired lease disposes its handler. |
### Methods

#### Dispose()

Returns one rent; the last return of a retired lease disposes its handler.



## OptionsUse Enum

Namespace: Graspea.Fakturoid.Client

What a checked copy of **Graspea.Fakturoid.Client.FakturoidContextOptions** is used for.

### Values

| Name | Summary |
|---|---|
| **Context** |  |
| **CurrentUser** |  |
| **Exchange** |  |
| **Revoke** |  |
## FakturoidAccessToken Class

Namespace: Graspea.Fakturoid.Client.Models

Access token returned by the OAuth 2 token endpoint.

### Properties

| Name | Type | Summary |
|---|---|---|
| **AccessToken** | string | Gets or sets the access token. |
| **TokenType** | string | Gets or sets the type of the token. |
| **ExpiresIn** | int | Gets or sets the expiration time in seconds. |
| **RefreshToken** | string | Gets or sets the refresh token. Returned by the authorization-code exchange. Fakturoid's documented refresh response contains no refresh token; see **Graspea.Fakturoid.Client.FakturoidContextOptions.OnRefreshTokenRotated**. |
## FakturoidAccount Class

Namespace: Graspea.Fakturoid.Client.Models

Account data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Subdomain** | string | Subdomain. |
| **Plan** | string | Subscription plan. |
| **PlanPrice** | int | Price of subscription plan. |
| **PlanPaidUsers** | int | Number of paid users. |
| **InvoiceEmail** | string | Email for sending invoices. |
| **Phone** | string | Phone number. |
| **Web** | string | Account owner's website. |
| **Name** | string | The name of the company. |
| **FullName** | string | Name of the account holder. |
| **RegistrationNo** | string | Registration number. |
| **VatNo** | string | Tax identification number. |
| **LocalVatNo** | string | Tax identification number for SK subject. |
| **VatMode** | string | VAT mode. |
| **VatPriceMode** | string | VAT calculation mode. |
| **Street** | string | Street. |
| **City** | string | City. |
| **Zip** | string | Postal code. |
| **Country** | string | Country (ISO Code). |
| **Currency** | string | Default currency (ISO Code). |
| **UnitName** | string | Default measurement unit. |
| **VatRate** | int | Default VAT rate. |
| **DisplayedNote** | string | Invoice footer. |
| **InvoiceNote** | string | Text before lines. |
| **Due** | int | Default number of days until an invoice becomes overdue. |
| **InvoiceLanguage** | string | Default invoice language. |
| **InvoicePaymentMethod** | string | Default payment method. |
| **InvoiceProforma** | bool | Issue proforma by default. |
| **InvoiceHideBankAccountForPayments** | string[] | Hide bank account for payments. |
| **FixedExchangeRate** | bool | Fixed exchange rate. |
| **InvoiceSelfbilling** | bool | Selfbilling enabled? |
| **DefaultEstimateType** | string | Default estimate in English. |
| **SendOverdueEmail** | bool | Send overdue reminders automatically? |
| **OverdueEmailDays** | int | Days after the due date to send an automatic overdue reminder? |
| **SendRepeatedReminders** | bool | Send automatic overdue reminders repeatedly? |
| **SendDueDateReminderEmail** | bool? | Send due date reminder emails automatically? |
| **DueDateReminderEmailDays** | int? | Number of days before the due date to send the due date reminder. |
| **SendInvoiceFromProformaEmail** | bool | Send email automatically when proforma is paid? |
| **SendThankYouEmail** | bool | Send a thank you email when invoices is paid automatically? |
| **InvoicePaypal** | bool | PayPal enabled for all invoices? |
| **InvoiceGopay** | bool | GoPay enabled for all invoices? |
| **DigitooEnabled** | bool | Digitoo service enabled? |
| **DigitooAutoProcessingEnabled** | bool | Digitoo service auto processing enabled. |
| **DigitooExtractionsRemaining** | int | Number of remaining extractions by Digitoo service. |
| **ApiCallsLimit** | int? | Monthly API request quota. |
| **ApiCallsUsed** | int? | Number of API requests made this month, updated hourly. |
| **Eet** | bool? | EET is set up and included in the plan. EET settings are changed only in the app. |
| **InvoiceEet** | bool? | New invoices are registered in EET by default. EET settings are changed only in the app. |
| **EetCertificateValid** | bool? | EET is set up, included in the plan, and the certificate is valid and not rejected. |
| **FlatTaxEetOff** | bool? | Flat tax band 1 in EET OFF mode. Informational only. |
| **CreatedAt** | DateTimeOffset | Account creation date. |
| **UpdatedAt** | DateTimeOffset | The date the account was last modified. |
## FakturoidAllowedScopes Class

Namespace: Graspea.Fakturoid.Client.Models

Values of **Graspea.Fakturoid.Client.Models.FakturoidUser.AllowedScope** and **Graspea.Fakturoid.Client.Models.FakturoidUserAccount.AllowedScope** as Fakturoid's API documentation lists them.
Treat the list as not exhaustive: handle a value that is not listed here.

### Fields

| Name | Type | Summary |
|---|---|---|
| **Invoices** | string | Value \<c\>invoices\</c\>. |
| **Expenses** | string | Value \<c\>expenses\</c\>. |
| **Reports** | string | Value \<c\>reports\</c\>. |
## FakturoidAttachment Class

Namespace: Graspea.Fakturoid.Client.Models

Attachment of a document, for download or upload.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int? | Unique identifier in Fakturoid. |
| **Filename** | string | Attachment file name.<br>Default: attachment.{extension} |
| **ContentType** | string | Attachment file MIME type (download only). |
| **DownloadUrl** | string | API URL for file download (download only). |
| **DataUrl** | string | Attachment contents in the form of a Data URI.<br>Required when uploading. |
## FakturoidBankAccount Class

Namespace: Graspea.Fakturoid.Client.Models

Bank account data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **Name** | string | Account name. |
| **Currency** | string | Currency. |
| **Number** | string | Account number. |
| **Iban** | string | IBAN code. |
| **SwiftBic** | string | BIC (for SWIFT payments). |
| **Pairing** | bool | Pairing of incoming payments. |
| **ExpensePairing** | bool | Pairing of outgoing payments. |
| **PaymentAdjustment** | bool | Small amount settlement when matching payments. |
| **Default** | bool | Default bank account. |
| **CreatedAt** | DateTimeOffset | Date and time of bank account creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last bank account update. |
## FakturoidCachedAccessToken Class

Namespace: Graspea.Fakturoid.Client.Models

Access token as kept in an **Graspea.Fakturoid.Client.IFakturoidAccessTokenCache**. A plain data class: serialize it with any serializer.

### Properties

| Name | Type | Summary |
|---|---|---|
| **AccessToken** | string | Gets or sets the access token. |
| **TokenType** | string | Gets or sets the type of the token (\<c\>Bearer\</c\>). |
| **ExpiresAt** | DateTimeOffset | Gets or sets the time (UTC) when the token expires, as the server reported it. Use it as the absolute expiration of the cache entry;<br>the library asks for a new token five minutes before it. |
## FakturoidEetRecord Class

Namespace: Graspea.Fakturoid.Client.Models

EET sale record of an invoice.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **VatNo** | string | VAT number the sale was recorded for. |
| **Number** | string | Document number. |
| **Store** | int? | EET unit number (evidenční jednotka, as registered in DIS+). |
| **CashRegister** | string | EET cash register id. |
| **PaidAt** | DateTimeOffset? | Time of the sale: the moment the invoice with eet true was saved. |
| **Total** | decimal? | Amount of the sale. The API sends it as a string; it is negative for a cancellation or correction. |
| **Status** | string | State of the sale.<br>Values: waiting, waiting_for_certificate, recorded, failed<br>Legacy EET 1.0: waiting, pkp, fik |
| **Pok** | string | Confirmation code (POK). |
| **PokReceivedAt** | DateTimeOffset? | Date and time the POK was received. |
| **ErrorCode** | int? | EET error code: -1 and 8 temporary (still waiting), 4 invalid signature (waiting_for_certificate), others permanent (failed). |
| **ErrorText** | string | EET error text. |
| **RejectedAt** | DateTimeOffset? | Date and time the sale was rejected. |
| **FinishedAt** | DateTimeOffset? | Date and time the sale was finished. |
| **Warnings** | List<[FakturoidEetWarning](#fakturoideetwarning-class)> | EET warnings. |
| **Attempts** | int? | Number of attempts to send the sale. |
| **LastAttemptAt** | DateTimeOffset? | Date and time of the last attempt. |
| **LastUuid** | string | UUID of the last attempt. |
| **Playground** | bool? | True for the EET playground; the POK ends with -ff. |
| **Fik** | string | Fiscal identification code (EET 1.0 only). |
| **Bkp** | string | Security code of the taxpayer (EET 1.0 only). |
| **Pkp** | string | Signature code of the taxpayer (EET 1.0 only). |
| **FikReceivedAt** | DateTimeOffset? | Date and time the FIK was received (EET 1.0 only). |
| **VatBase0** | decimal? | Base amount not subject to VAT (EET 1.0 only). |
| **VatBase1** | decimal? | Base amount for the basic VAT rate (EET 1.0 only). |
| **VatBase2** | decimal? | Base amount for the first lowered VAT rate (EET 1.0 only). |
| **VatBase3** | decimal? | Base amount for the second lowered VAT rate (EET 1.0 only). |
| **Vat1** | decimal? | VAT amount for the basic VAT rate (EET 1.0 only). |
| **Vat2** | decimal? | VAT amount for the first lowered VAT rate (EET 1.0 only). |
| **Vat3** | decimal? | VAT amount for the second lowered VAT rate (EET 1.0 only). |
| **External** | bool? | True when the payment was recorded outside Fakturoid and the codes were supplied through the API (EET 1.0 only). |
| **InvoiceId** | int? | ID of the invoice the sale belongs to. |
| **CreatedAt** | DateTimeOffset? | Date and time of record creation. |
| **UpdatedAt** | DateTimeOffset? | Date and time of last record update. |
## FakturoidEetWarning Class

Namespace: Graspea.Fakturoid.Client.Models

EET warning (codes 1, 4, 5, 6).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Code** | int? | Warning code: 1, 4, 5 or 6. |
| **Text** | string | Warning text. |
## FakturoidEvent Class

Namespace: Graspea.Fakturoid.Client.Models

Event data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Name** | string | Event name |
| **CreatedAt** | DateTimeOffset | Date and time of event creation |
| **Text** | string | Text of the event |
| **RelatedObjects** | List<[FakturoidRelatedObject](#fakturoidrelatedobject-class)> | Attributes of objects related to the event |
| **User** | [FakturoidEventUser](#fakturoideventuser-class) | User details |
| **Params** | Object | Parameters with details about event, specific for each type of event |
## FakturoidEventUser Class

Namespace: Graspea.Fakturoid.Client.Models

User related to event

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | User ID |
| **FullName** | string | Full user name |
| **Avatar** | string | Avatar URL |
## FakturoidExpense Class

Namespace: Graspea.Fakturoid.Client.Models

Expense data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **CustomId** | string | Identifier in your application. |
| **Number** | string | Expense number. Default: Calculate new number automatically. |
| **OriginalNumber** | string | Original expense number. |
| **VariableSymbol** | string | Variable symbol. |
| **SupplierName** | string | Subject company name. |
| **SupplierStreet** | string | Subject address street. |
| **SupplierCity** | string | Subject address city. |
| **SupplierZip** | string | Subject address postal code. |
| **SupplierCountry** | string | Subject address country (ISO Code). |
| **SupplierRegistrationNo** | string | Subject registration number (IČO). |
| **SupplierVatNo** | string | Subject VAT number (DIČ). |
| **SupplierLocalVatNo** | string | Subject SK DIČ (only for Slovakia, does not start with country code). |
| **SubjectId** | int? | Subject ID. |
| **Status** | string | Current state of the expense. Values: open, overdue, paid. |
| **DocumentType** | string | Type of expense document. Values: invoice, bill (Receipt), other. Default: invoice. |
| **IssuedOn** | DateTime? | Date of issue.<br>The caller passes the local calendar date; the time and the DateTimeKind are ignored. |
| **TaxableFulfillmentDue** | DateTime? | Chargeable event date. |
| **ReceivedOn** | DateTime? | Date when you received the expense from your supplier. |
| **DueOn** | DateTime? | Date when the expense becomes overdue. |
| **RemindDueDate** | bool? | Remind the upcoming due date with a Todo. Default: true. |
| **PaidOn** | DateTime? | Date when the expense was marked as paid. |
| **LockedAt** | DateTime? | Date and time when the expense was locked. |
| **Description** | string | Expense description. |
| **PrivateNote** | string | Private note. |
| **Tags** | List<string> | List of tags. |
| **BankAccount** | string | Supplier bank account number. Default: Inherit from supplier subject. |
| **Iban** | string | Supplier bank account IBAN. Default: Inherit from supplier subject. |
| **SwiftBic** | string | Supplier bank account BIC (for SWIFT payments). Default: Inherit from supplier subject. |
| **PaymentMethod** | string | Payment method. Values: bank, cash, cod (cash on delivery), card, paypal, custom. Default: bank. |
| **CustomPaymentMethod** | string | Custom payment method (payment_method attribute must be set to custom, otherwise the custom_payment_method value is ignored and set to null). Value: String up to 20 characters. |
| **Currency** | string | Currency ISO Code. Default: Inherit from account settings. |
| **ExchangeRate** | decimal? | Exchange rate (required if expense currency differs from account currency). |
| **TransferredTaxLiability** | bool? | Self-assesment of VAT? Default: false. |
| **SupplyCode** | string | Supply code for statement about expenses in reverse charge. |
| **VatPriceMode** | string | Calculate VAT from base or final amount. Values: without_vat, from_total_with_vat. Default: without_vat. |
| **ProportionalVatDeduction** | int? | Proportional VAT deduction (percent). Default: 100. |
| **TaxDeductible** | bool? | Tax deductible. Default: true. |
| **RoundTotal** | bool? | Round the total. Default: false. |
| **RoundingAdjustment** | decimal? | Rounding adjustment amount. |
| **Subtotal** | decimal? | Total without VAT. |
| **Total** | decimal? | Total with VAT. |
| **NativeSubtotal** | decimal? | Total without VAT in the account currency. |
| **NativeTotal** | decimal? | Total with VAT in the account currency. |
| **Lines** | List<[FakturoidLine](#fakturoidline-class)> | List of lines to expense. |
| **VatRatesSummary** | List<[FakturoidVatRateSummary](#fakturoidvatratesummary-class)> | VAT rates summary. |
| **Payments** | List<[FakturoidExpensePayment](#fakturoidexpensepayment-class)> | List of payments. |
| **Attachments** | List<[FakturoidAttachment](#fakturoidattachment-class)> | List of attachments.<br>Only the entries with **Graspea.Fakturoid.Client.Models.FakturoidAttachment.DataUrl** are sent, as uploads; entries read from the API are never sent, and the list is not sent when no entry has DataUrl. |
| **HtmlUrl** | string | Expense HTML web address. |
| **Url** | string | Expense API address. |
| **SubjectUrl** | string | Subject API address. |
| **CreatedAt** | DateTimeOffset | Date and time of expense creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last expense update. |
## FakturoidExpensePayment Class

Namespace: Graspea.Fakturoid.Client.Models

Expense payment data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **PaidOn** | DateTime? | Payment date<br>Default: Today<br>The caller passes the local calendar date; the time and the DateTimeKind are ignored. |
| **Currency** | string | Currency ISO Code (same as expense currency) |
| **Amount** | decimal? | Paid amount in document currency<br>Default: Remaining amount to pay |
| **NativeAmount** | decimal? | Paid amount in account currency<br>Default: Remaining amount to pay converted to account currency |
| **MarkDocumentAsPaid** | bool? | Mark document as paid?<br>Default: true if the total paid amount becomes greater or equal to remaining amount to pay |
| **VariableSymbol** | string | Payment variable symbol<br>Default: Expense variable symbol |
| **BankAccountId** | int? | Bank account ID<br>Default: Expense bank account or default bank account |
| **CreatedAt** | DateTimeOffset | The date and time of payment creation |
| **UpdatedAt** | DateTimeOffset | The date and time of last payment update |
## FakturoidGenerator Class

Namespace: Graspea.Fakturoid.Client.Models

Generator

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **CustomId** | string | Identifier in your application |
| **Name** | string | Template name |
| **Proforma** | bool? | Issue invoice as a proforma<br>Default: false |
| **Paypal** | bool? | Show PayPal pay button on invoice<br>Default: false |
| **Gopay** | bool? | Show GoPay pay button on invoice<br>Default: false |
| **TaxDateAtEndOfLastMonth** | bool? | Set CED at the end of last month<br>Default: false |
| **Due** | int? | Number of days until the invoice is overdue<br>Default: Inherit from account settings |
| **SubjectId** | int? | Subject ID |
| **NumberFormatId** | int? | Number format ID<br>Default: Inherit from default account settings |
| **Note** | string | Text before invoice lines |
| **FooterNote** | string | Text in invoice footer |
| **LegacyBankDetails** | [FakturoidLegacyBankDetails](#fakturoidlegacybankdetails-class) | Display IBAN, BIC (SWIFT) and bank account number for legacy templates set without bank account ID<br>Default: null |
| **BankAccountId** | int? | Bank account ID<br>Default: Inherit from account settings |
| **IbanVisibility** | string | Controls IBAN visibility on the document webinvoice and PDF. IBAN must be valid to show<br>Values: automatically, always<br>Default: automatically |
| **Tags** | List<string> | List of tags |
| **OrderNumber** | string | Order number |
| **Currency** | string | Currency ISO code<br>Default: Inherit from account settings |
| **ExchangeRate** | decimal? | Exchange rate |
| **PaymentMethod** | string | Payment method<br>Values: bank, cash, cod (cash on delivery), card, paypal, custom<br>Default: Inherit from account settings |
| **CustomPaymentMethod** | string | Custom payment method (payment_method attribute must be set to custom, otherwise the custom_payment_method value is ignored and set to null)<br>Value: String up to 20 characters<br>Default: Inherit from account settings if default account payment method is set to custom |
| **Language** | string | Invoice language<br>Values: cz, sk, en, de, fr, it, es, ru, pl, hu, ro<br>Default: Inherit from account settings |
| **VatPriceMode** | string | Calculate VAT from base or final amount, more info in a table below<br>Values: without_vat, from_total_with_vat<br>Default: Inherit from account settings |
| **TransferredTaxLiability** | bool? | Use reverse charge<br>Default: false |
| **SupplyCode** | int? | Supply code for reverse charge<br>List of codes |
| **Oss** | string | Use OSS mode on invoice<br>Values: disabled, service, goods<br>Default: disabled |
| **RoundTotal** | bool? | Round total amount (VAT included)<br>Default: false |
| **RoundingAdjustment** | decimal? | Rounding adjustment of the total amount |
| **Eet** | bool? | Invoices created from this template are registered in EET 2.0 accordingly. Null inherits the account's invoice_eet |
| **Subtotal** | decimal? | Total amount without VAT |
| **Total** | decimal? | Total amount with VAT |
| **NativeSubtotal** | decimal? | Total amount without VAT in the account currency |
| **NativeTotal** | decimal? | Total amount with VAT in the account currency |
| **Lines** | List<[FakturoidLine](#fakturoidline-class)> | List of lines to invoice |
| **HtmlUrl** | string | Template HTML web address |
| **Url** | string | Template API address |
| **SubjectUrl** | string | API address of subject |
| **CreatedAt** | DateTimeOffset | Date and time of template creation |
| **UpdatedAt** | DateTimeOffset | Date and time of last template update |
## FakturoidInboxFile Class

Namespace: Graspea.Fakturoid.Client.Models

Inbox file

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **Filename** | string | File name (with extension). |
| **Attachment** | string | File contents as a data URI (data:application/pdf;base64,...)<br>Required on create, never returned |
| **Bytesize** | int | File size in bytes |
| **SendToOcr** | bool? | The file will be sent to OCR |
| **SentToOcrAt** | DateTime? | The date and time the file was sent to OCR |
| **OcrStatus** | string | OCR file processing status<br>Values: created, processing, processing_failed, processing_rejected, processed<br>Note: null value is returned when the file is not sent to OCR |
| **OcrCompletedAt** | DateTime? | The date and time the OCR file was completed |
| **DownloadUrl** | string | URL to download the file |
| **CreatedAt** | DateTimeOffset | The date and time of file creation |
| **UpdatedAt** | DateTimeOffset | The date and time of last file update |
## FakturoidInventory Class

Namespace: Graspea.Fakturoid.Client.Models

Inventory information.

### Properties

| Name | Type | Summary |
|---|---|---|
| **ItemId** | int? | ID of the related inventory item. |
| **Sku** | string | Stock Keeping Unit (SKU). |
| **ArticleNumberType** | string | Article number type (only if article_number is present).<br>Values: ian, ean, isbn |
| **ArticleNumber** | string | Article number (if present). |
| **MoveId** | int? | ID of the related inventory move. |
## FakturoidInventoryItem Class

Namespace: Graspea.Fakturoid.Client.Models

Inventory item data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **Name** | string | Item name. |
| **Sku** | string | Stock Keeping Unit (SKU). Required if track_quantity is enabled. |
| **ArticleNumberType** | string | Article number type. Values: ian, ean, isbn. Default: ian. |
| **ArticleNumber** | string | Article number. |
| **UnitName** | string | Unit of measure. |
| **TrackQuantity** | bool? | Track quantity via inventory moves? Default: false. |
| **Quantity** | decimal? | Quantity in stock. Required on create when track_quantity is true; afterwards changed only via inventory moves. |
| **MinQuantity** | decimal? | Minimum stock quantity. |
| **MaxQuantity** | decimal? | Maximum stock quantity. |
| **AllowBelowZero** | bool? | Allow quantity below zero. Default: false. |
| **LowQuantityDate** | DateTime? | Date when item quantity dropped below min_quantity. |
| **NativePurchasePrice** | decimal? | Unit purchase price without VAT in account currency. Required if track_quantity is enabled. |
| **NativeRetailPrice** | decimal? | Unit retail price without VAT in account currency. |
| **VatRate** | string | VAT rate. Values: standard (21%), reduced (15%), reduced2 (10%), zero (0%). |
| **AverageNativePurchasePrice** | decimal? | Average purchase price in account currency. |
| **SupplyType** | string | Item type. Values: goods, service. Default: goods. |
| **Archived** | bool | If item is archived. |
| **RetailPrices** | List<[FakturoidRetailPrice](#fakturoidretailprice-class)> | Retail prices in other currencies. |
| **PrivateNote** | string | Private note. |
| **SuggestFor** | string | Suggest item for documents. Values: invoices, expenses, both. Default: both. |
| **CreatedAt** | DateTimeOffset | Date and time of item creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last item update. |
## FakturoidInventoryMove Class

Namespace: Graspea.Fakturoid.Client.Models

Inventory move.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **Direction** | string | Move direction. Values: in, out. Set on create; it cannot be changed afterwards. |
| **MovedOn** | DateTime? | Move date. |
| **QuantityChange** | decimal? | Item quantity in move. |
| **PurchasePrice** | decimal? | Purchase price per unit (without VAT). Required on create. |
| **PurchaseCurrency** | string | Purchase currency. Values: Currency code (3 characters). Default: Inherit from account settings. |
| **NativePurchasePrice** | decimal? | Unit purchase price in account currency. |
| **RetailPrice** | decimal? | Retail price per unit. |
| **RetailCurrency** | string | Retail currency. Values: Currency code (3 characters). Default: Inherit from account settings. |
| **NativeRetailPrice** | decimal? | Retail price in account currency. |
| **PrivateNote** | string | Private note. |
| **InventoryItemId** | int? | Inventory item ID. |
| **Document** | [FakturoidInventoryMoveDocument](#fakturoidinventorymovedocument-class) | Details about document and line the move is tied to. Default: null. |
| **CreatedAt** | DateTimeOffset | Date and time of move creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last move update. |
## FakturoidInventoryMoveDocument Class

Namespace: Graspea.Fakturoid.Client.Models

Document related to inventory move.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Gets or sets the document ID. |
| **Type** | string | Gets or sets the type of document.<br>Values: Estimate, Expense, ExpenseGenerator, Generator, Invoice |
| **LineId** | int | Gets or sets the document line ID. |
## FakturoidInvoice Class

Namespace: Graspea.Fakturoid.Client.Models

Invoice data.

### Remarks

Once an EET sale exists, number, currency, exchange_rate, vat_price_mode, round_total, transferred_tax_liability, oss, document_type, eet, eet_store, eet_cash_register, the deducted tax documents and the lines (adding, removing, quantity, vat_rate, price) cannot change (422) and the invoice cannot be deleted (403 document_locked).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **CustomId** | string | Identifier in your application. |
| **DocumentType** | string | Type of document.<br>Values: partial_proforma, proforma, correction, tax_document, final_invoice, invoice |
| **ProformaFollowupDocument** | string | What to issue after a proforma is paid.<br>Values: final_invoice_paid, final_invoice, tax_document, none |
| **TaxDocumentIds** | List<int> | Required only when creating a final invoice from tax documents. |
| **CorrectionId** | int? | ID of the invoice being corrected. |
| **Number** | string | Document number. |
| **NumberFormatId** | int? | ID of a number format. |
| **VariableSymbol** | string | Variable symbol. |
| **YourName** | string | Name of your company. |
| **YourStreet** | string | Your address street. |
| **YourCity** | string | Your address city. |
| **YourZip** | string | Your address postal code. |
| **YourCountry** | string | Your address country (ISO code). |
| **YourRegistrationNo** | string | Your registration number (IČO). |
| **YourVatNo** | string | Your VAT number (DIČ). |
| **YourLocalVatNo** | string | Your SK DIČ (only for Slovakia, does not start with country code). |
| **ClientName** | string | Subject company name. |
| **ClientStreet** | string | Subject address street. |
| **ClientCity** | string | Subject address city. |
| **ClientZip** | string | Subject address postal code. |
| **ClientCountry** | string | Subject address country (ISO code). |
| **ClientHasDeliveryAddress** | bool? | Enable delivery address. |
| **ClientDeliveryName** | string | Subject company delivery name. |
| **ClientDeliveryStreet** | string | Subject delivery address street. |
| **ClientDeliveryCity** | string | Subject delivery address city. |
| **ClientDeliveryZip** | string | Subject delivery address postal code. |
| **ClientDeliveryCountry** | string | Subject delivery address country (ISO code). |
| **ClientRegistrationNo** | string | Subject registration number. |
| **ClientVatNo** | string | Subject VAT number. |
| **ClientLocalVatNo** | string | Subject SK DIČ (only for Slovakia, does not start with country code). |
| **SubjectId** | int? | Subject ID. |
| **SubjectCustomId** | string | Subject identifier in your application. |
| **GeneratorId** | int? | Generator ID from which the document was generated. |
| **RelatedId** | int? | ID of related document. |
| **Paypal** | bool? | Enable PayPal payment button on invoice. |
| **Gopay** | bool? | Enable GoPay payment button on invoice. |
| **Token** | string | Token string for the webinvoice URL. |
| **Status** | string | Current state of the document.<br>Values: open, sent, overdue, paid, cancelled, uncollectible |
| **OrderNumber** | string | Order number in your application. |
| **IssuedOn** | DateTime? | Date of issue.<br>The caller passes the local calendar date; the time and the DateTimeKind are ignored. |
| **TaxableFulfillmentDue** | string | Chargeable event date.<br>Date, format yyyy-MM-dd. |
| **Due** | int? | Number of days until the invoice becomes overdue. |
| **DueOn** | DateTime | Date when the invoice becomes overdue. |
| **SentAt** | DateTime? | Date and time of sending the document via email. |
| **PaidOn** | DateTime? | Date when the document was marked as paid. |
| **ReminderSentAt** | DateTime? | Date and time of sending a reminder. |
| **LastReminderSentAt** | DateTime? | Date and time of sending the last reminder. |
| **DueDateReminderSentAt** | DateTime? | Date and time of sending the due date reminder. |
| **CancelledAt** | DateTime? | Date and time when the invoice was cancelled (only for non-VAT-payers). |
| **UncollectibleAt** | DateTime? | Date and time when an invoice was marked as uncollectible. |
| **LockedAt** | DateTime? | Date and time when the document was locked. |
| **WebinvoiceSeenOn** | DateTime? | Date when the client visited the webinvoice. |
| **Note** | string | Text before lines. |
| **FooterNote** | string | Invoice footer. |
| **PrivateNote** | string | Private note. |
| **Tags** | List<string> | List of tags. |
| **BankAccountId** | int? | Bank account ID (used only on create action). |
| **BankAccount** | string | Bank account number. |
| **Iban** | string | IBAN. |
| **SwiftBic** | string | BIC (for SWIFT payments). |
| **IbanVisibility** | string | Controls IBAN visibility on the document webinvoice and PDF.<br>Values: automatically, always |
| **ShowAlreadyPaidNoteInPdf** | bool? | Show „Do not pay, …“ on document webinvoice and PDF. |
| **PaymentMethod** | string | Payment method.<br>Values: bank, cash, cod, card, paypal, custom |
| **CustomPaymentMethod** | string | Custom payment method. |
| **HideBankAccount** | bool? | Hide bank account on webinvoice and PDF. |
| **Theme** | string | Invoice visual theme.<br>Values: solaris, aurora, phoenix, orion, lyra, vega<br>Default: Inherit from account settings |
| **QrPayment** | bool? | Show QR payment code on webinvoice and PDF.<br>Default: Inherit from account settings |
| **Currency** | string | Currency ISO code. |
| **ExchangeRate** | decimal? | Exchange rate (required if document currency differs from account currency). |
| **Language** | string | Language of the document.<br>Values: cz, sk, en, de, fr, it, es, ru, pl, hu, ro |
| **TransferredTaxLiability** | bool? | Use reverse charge. |
| **SupplyCode** | string | Supply code for statement about invoices in reverse charge. |
| **Oss** | string | Use OSS mode.<br>Values: disabled, service, goods |
| **VatPriceMode** | string | Calculate VAT from base or final amount.<br>Values: without_vat, from_total_with_vat |
| **RoundTotal** | bool? | Round total amount (VAT included). |
| **Eet** | bool? | Record the invoice as a sale in EET 2.0 (Czech electronic sales records).<br>Null = not sent: the invoice inherits from its proforma or corrected document, else the account's invoice_eet.<br>Cannot be set to false once a sale exists (422). Before 1 Jan 2027 the production environment stores false.<br>If a sale cannot be created, the API saves the invoice without error and with eet false; check Eet and EetRecords in the response. |
| **EetStore** | int? | EET unit number (evidenční jednotka, as registered in DIS+), 1-999999999.<br>Null in a response = account default. |
| **EetCashRegister** | string | EET cash register id, max 20 chars [A-Za-z0-9 .,:;/#-_].<br>Null in a response = account default. |
| **Subtotal** | decimal? | Total without VAT. |
| **Total** | decimal? | Total with VAT. |
| **NativeSubtotal** | decimal? | Total without VAT in the account currency. |
| **NativeTotal** | decimal? | Total with VAT in the account currency. |
| **RoundingAdjustment** | decimal? | Rounding adjustment (difference caused by rounding the total amount). |
| **RemainingAmount** | decimal? | Remaining amount to pay (VAT included). |
| **RemainingNativeAmount** | decimal? | Remaining amount to pay in the account currency (VAT included). |
| **EetRecords** | List<[FakturoidEetRecord](#fakturoideetrecord-class)> | EET sale records of the invoice.<br>Every GET request counts against the API limit; prefer the invoice_eet_status_changed webhook to polling this list. |
| **Lines** | List<[FakturoidLine](#fakturoidline-class)> | List of lines to invoice. |
| **VatRatesSummary** | List<[FakturoidVatRateSummary](#fakturoidvatratesummary-class)> | VAT rates summary. |
| **PaidAdvances** | List<[FakturoidInvoicePaidAdvance](#fakturoidinvoicepaidadvance-class)> | List of paid advances (if final invoice). |
| **Payments** | List<[FakturoidInvoicePayment](#fakturoidinvoicepayment-class)> | List of payments. |
| **Attachments** | List<[FakturoidAttachment](#fakturoidattachment-class)> | List of attachments.<br>Only the entries with **Graspea.Fakturoid.Client.Models.FakturoidAttachment.DataUrl** are sent, as uploads; entries read from the API are never sent, and the list is not sent when no entry has DataUrl. |
| **HtmlUrl** | string | Document HTML web address. |
| **PublicHtmlUrl** | string | Webinvoice web address. |
| **Url** | string | Document API address. |
| **PdfUrl** | string | PDF download address. |
| **SubjectUrl** | string | Subject API address. |
| **CreatedAt** | DateTimeOffset | Date and time of document creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last document update. |
## FakturoidInvoiceMessage Class

Namespace: Graspea.Fakturoid.Client.Models

Invoice message

### Properties

| Name | Type | Summary |
|---|---|---|
| **Subject** | string | Email subject<br>Default: Inherit from account settings |
| **Email** | string | Email address<br>Default: Inherit from invoice subject |
| **EmailCopy** | string | Email copy address<br>Default: Inherit from invoice subject |
| **Message** | string | Email message<br>Default: Inherit from account settings |
| **DeliverNow** | bool? | Deliver e-mail immediately if you are outside of the delivery times set in settings<br>Default: false<br>This option has effect only if you have set e-mail delivery window in Fakturoid settings and you are outside of the given times. If the delivery times are not set or you are in the given window e-mail are always sent immediately. |
| **ReplaceWithDefaults** | bool? | Replace empty fields with default values from subject and account e-mail settings.<br>Default: true<br>When false, empty email, email_copy, subject and message are not replaced. |
## FakturoidInvoicePaidAdvance Class

Namespace: Graspea.Fakturoid.Client.Models

Paid advance

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Tax document ID. |
| **Number** | string | Document number. |
| **VariableSymbol** | string | Variable symbol. |
| **PaidOn** | DateTime | Date of payment. |
| **VatRate** | decimal? | VAT rate. |
| **Price** | decimal? | Price for given VAT rate. |
| **Vat** | decimal? | VAT for given VAT rate. |
## FakturoidInvoicePayment Class

Namespace: Graspea.Fakturoid.Client.Models

Invoice payment data.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **PaidOn** | DateTime? | Payment date (date only, yyyy-MM-dd).<br>Default: Today<br>The caller passes the local calendar date; the time and the DateTimeKind are ignored. |
| **Currency** | string | Currency ISO Code (same as invoice currency). |
| **Amount** | decimal? | Paid amount in document currency.<br>Default: Remaining amount to pay |
| **NativeAmount** | decimal? | Paid amount in account currency.<br>Default: Remaining amount to pay converted to account currency |
| **MarkDocumentAsPaid** | bool? | Mark document as paid?<br>Default: true if the total paid amount becomes greater or equal to remaining amount to pay |
| **ProformaFollowupDocument** | string | Issue a followup document with payment.<br>Only for proformas and mark_document_as_paid must be true.<br>Values: final_invoice_paid, final_invoice, tax_document, none |
| **SendThankYouEmail** | bool? | Send thank-you email?<br>mark_document_as_paid must be true<br>Default: Inherit from account settings |
| **VariableSymbol** | string | Payment variable symbol.<br>Default: Invoice variable symbol |
| **BankAccountId** | int? | Bank account ID.<br>Default: Invoice bank account or default bank account |
| **TaxDocumentId** | int? | Tax document ID (if present). |
| **CreatedAt** | DateTimeOffset | The date and time of payment creation. |
| **UpdatedAt** | DateTimeOffset | The date and time of last payment update. |
## FakturoidLegacyBankDetails Class

Namespace: Graspea.Fakturoid.Client.Models

Legacy bank account details

### Properties

| Name | Type | Summary |
|---|---|---|
| **BankAccount** | string | Bank account number |
| **Iban** | string | IBAN |
| **SwiftBic** | string | BIC (for SWIFT payments) |
## FakturoidLine Class

Namespace: Graspea.Fakturoid.Client.Models

Invoice line.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int? | Unique identifier in Fakturoid.<br>Send back to update this line; omit to add a new line. |
| **Name** | string | Line name. |
| **Quantity** | decimal? | Quantity.<br>Default: 1 |
| **UnitName** | string | Unit name. |
| **UnitPrice** | decimal? | Unit price.<br>Required on create. |
| **VatRate** | decimal? | VAT rate.<br>Default: 0 |
| **UnitPriceWithoutVat** | decimal | Unit price without VAT. |
| **UnitPriceWithVat** | decimal | Unit price including VAT. |
| **TotalPriceWithoutVat** | decimal | Total price without VAT. |
| **TotalVat** | decimal | Total VAT. |
| **NativeTotalPriceWithoutVat** | decimal | Total price without VAT in account currency. |
| **NativeTotalVat** | decimal | Total VAT in account currency. |
| **InventoryItemId** | int? | ID of the related inventory item. |
| **Sku** | string | Stock Keeping Unit (SKU). |
| **Inventory** | [FakturoidInventory](#fakturoidinventory-class) | Inventory information (remove = null). |
| **Destroy** | bool? | Set true together with Id to delete the line. |
## FakturoidNumberFormat Class

Namespace: Graspea.Fakturoid.Client.Models

Invoice number format.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **Format** | string | Format. |
| **Preview** | string | Preview of number format. |
| **Default** | bool | Default number format. |
| **CreatedAt** | DateTimeOffset | Date and time of number format creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last number format update. |
## FakturoidRecurringGenerator Class

Namespace: Graspea.Fakturoid.Client.Models

Recurring invoice generator.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **CustomId** | string | Identifier in your application. |
| **Name** | string | Generator name. |
| **Active** | bool | Generator is active or paused. |
| **Proforma** | bool? | Issue invoice as a proforma. |
| **Paypal** | bool? | Show PayPal pay button on invoice. |
| **Gopay** | bool? | Show GoPay pay button on invoice. |
| **StartDate** | DateTime? | Start date. |
| **EndDate** | DateTime? | End date. |
| **MonthsPeriod** | int? | Number of months until the next invoice. |
| **Period** | int? | Number of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator.PeriodType** units until the next invoice. |
| **PeriodType** | string | Unit of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator.Period**. |
| **NextOccurrenceOn** | DateTime? | Next invoice date. |
| **LastDayInMonth** | bool? | Issue an invoice on the last day of the month. |
| **TaxDateAtEndOfLastMonth** | bool? | Set CED at the end of last month. |
| **Due** | int? | Number of days until the invoice is overdue. |
| **SendEmail** | bool? | Send invoice by email. |
| **SubjectId** | int? | Subject ID. |
| **NumberFormatId** | int? | Number format ID. |
| **Note** | string | Text before invoice lines. |
| **FooterNote** | string | Text in invoice footer. |
| **LegacyBankDetails** | [FakturoidLegacyBankDetails](#fakturoidlegacybankdetails-class) | Display IBAN, BIC (SWIFT) and bank account number for legacy generators set without bank account ID. |
| **BankAccountId** | int? | Bank account ID. |
| **IbanVisibility** | string | Controls IBAN visibility on the document webinvoice and PDF. IBAN must be valid to show. |
| **Tags** | List<string> | List of tags. |
| **OrderNumber** | string | Order number. |
| **Currency** | string | Currency ISO code. |
| **ExchangeRate** | decimal? | Exchange rate. |
| **PaymentMethod** | string | Payment method. |
| **CustomPaymentMethod** | string | Custom payment method (payment_method attribute must be set to custom, otherwise the custom_payment_method value is ignored and set to null). |
| **Language** | string | Invoice language. |
| **VatPriceMode** | string | Calculate VAT from base or final amount. |
| **TransferredTaxLiability** | bool? | Use reverse charge. |
| **SupplyCode** | int? | Supply code for reverse charge. |
| **Oss** | string | Use OSS mode on invoice. |
| **RoundTotal** | bool? | Round total amount (VAT included). |
| **RoundingAdjustment** | decimal? | Rounding adjustment of the total amount. |
| **Eet** | bool? | Invoices created by this generator are registered in EET 2.0 accordingly. |
| **Subtotal** | decimal? | Total amount without VAT. |
| **Total** | decimal? | Total amount with VAT. |
| **NativeSubtotal** | decimal? | Total amount without VAT in the account currency. |
| **NativeTotal** | decimal? | Total amount with VAT in the account currency. |
| **Lines** | List<[FakturoidLine](#fakturoidline-class)> | List of lines to invoice. You can use variables for inserting dates to your text. |
| **HtmlUrl** | string | Generator HTML web address. |
| **Url** | string | Generator API address. |
| **SubjectUrl** | string | API address of subject. |
| **CreatedAt** | DateTimeOffset | Date and time of generator creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last generator update. |
## FakturoidRelatedObject Class

Namespace: Graspea.Fakturoid.Client.Models

Represents an object related to the event.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Type** | string | Type of the object related to the event<br>Values: Invoice, Subject, Expense, Generator, RecurringGenerator, ExpenseGenerator, Estimate |
| **Id** | int | ID of the object related to event |
## FakturoidRetailPrice Class

Namespace: Graspea.Fakturoid.Client.Models

Retail price of an inventory item in a currency other than the account currency.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int? | Unique identifier in Fakturoid. Send it back to update or delete the price. |
| **Amount** | decimal? | Retail price per unit. Required. |
| **Currency** | string | Currency code (3 characters). Required. |
| **CreatedAt** | DateTimeOffset | Date and time of price creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last price update. |
| **Destroy** | bool? | Set to true together with **Graspea.Fakturoid.Client.Models.FakturoidRetailPrice.Id** to delete the price. |
## FakturoidSubject Class

Namespace: Graspea.Fakturoid.Client.Models

Subject (contact).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **CustomId** | string | Identifier in your application |
| **UserId** | int? | User ID who created the subject |
| **Type** | string | Type of subject. Values: "customer", "supplier", "both". Default: "customer" |
| **Name** | string | Name of the subject |
| **FullName** | string | Contact person name |
| **Email** | string | Main email address to receive invoice emails |
| **EmailCopy** | string | Email copy address to receive invoice emails |
| **Phone** | string | Phone number |
| **Web** | string | Web page |
| **Street** | string | Street |
| **City** | string | City |
| **Zip** | string | ZIP or postal code |
| **Country** | string | Country (ISO code). Default: Account setting |
| **HasDeliveryAddress** | bool? | Enable delivery address. Default: false |
| **DeliveryName** | string | Delivery address name |
| **DeliveryStreet** | string | Delivery address street |
| **DeliveryCity** | string | Delivery address city |
| **DeliveryZip** | string | Delivery address ZIP or postal code |
| **DeliveryCountry** | string | Delivery address country (ISO code). Default: Account setting |
| **Due** | int? | Number of days until an invoice is due for this subject. Default: Inherit from account settings |
| **Currency** | string | Currency (ISO code). Default: Inherit from account settings |
| **Language** | string | Invoice language. Default: Inherit from account settings |
| **PrivateNote** | string | Private note |
| **RegistrationNo** | string | Registration number (IČO) |
| **VatNo** | string | VAT-payer VAT number (DIČ, IČ DPH in Slovakia, typically starts with the country code) |
| **LocalVatNo** | string | SK DIČ (only in Slovakia, does not start with country code) |
| **Unreliable** | bool? | Unreliable VAT-payer |
| **UnreliableCheckedAt** | DateTime? | Date of last check for unreliable VAT-payer |
| **LegalForm** | string | Legal form |
| **VatMode** | string | VAT mode |
| **BankAccount** | string | Bank account number |
| **Iban** | string | IBAN |
| **SwiftBic** | string | SWIFT/BIC |
| **VariableSymbol** | string | Fixed variable symbol (used for all invoices for this client instead of invoice number) |
| **SettingUpdateFromAres** | string | Whether to update subject data from ARES. Used to override account settings. Values: inherit, on, off. Default: inherit |
| **AresUpdate** | bool? | Whether to update subject data from ARES. Used to override account settings. Default: true. Deprecated in favor of setting_update_from_ares; ignored by the API when that attribute is also sent, which is always the case for a subject read from the API, so change **Graspea.Fakturoid.Client.Models.FakturoidSubject.SettingUpdateFromAres** instead |
| **SettingInvoicePdfAttachments** | string | Whether to attach invoice PDF in email. Used to override account settings. Values: inherit, on, off. Default: inherit |
| **SettingEstimatePdfAttachments** | string | Whether to attach estimate PDF in email. Used to override account settings. Values: inherit, on, off. Default: inherit |
| **SettingInvoiceSendReminders** | string | Whether to send overdue invoice email reminders. Used to override account settings. Values: inherit, on, off. Default: inherit |
| **SettingInvoiceSendDueDateReminders** | string | Send due date reminder e-mails before the due date. Used to override account settings. Values: inherit, on, off. Default: inherit |
| **SuggestionEnabled** | bool? | Suggest for documents. Default: true |
| **CustomEmailText** | string | New invoice custom email text |
| **OverdueEmailText** | string | Overdue reminder custom email text |
| **DueDateReminderEmailText** | string | Due date reminder custom email text |
| **InvoiceFromProformaEmailText** | string | Proforma paid custom email text |
| **ThankYouEmailText** | string | Thanks for payment custom email text |
| **CustomEstimateEmailText** | string | Estimate custom email text |
| **WebinvoiceHistory** | string | Webinvoice history. Values: null, "disabled", "recent", "client_portal". Default: null (inherit from account settings) |
| **InvoiceReverseCharge** | bool? | Reverse charge default for new invoices in the web app. Default: false |
| **InvoiceSupplyCode** | string | Default supply code for new invoices in the web app |
| **HtmlUrl** | string | Subject HTML web address |
| **Url** | string | Subject API address |
| **ClientPortalUrl** | string | Client portal address. Filled only when the client portal is available for the subject |
| **CreatedAt** | DateTimeOffset | Date and time of subject creation |
| **UpdatedAt** | DateTimeOffset | Date and time of last subject update |
## FakturoidTodo Class

Namespace: Graspea.Fakturoid.Client.Models

Todo task.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **Name** | string | Todo name. |
| **CreatedAt** | DateTimeOffset | Date and time of todo creation. |
| **CompletedAt** | DateTime? | Date and time of todo completion. |
| **Text** | string | Todo text. |
| **RelatedObjects** | List<[FakturoidRelatedObject](#fakturoidrelatedobject-class)> | Attributes of objects related to the todo. |
| **Params** | Object | Parameters with details about todo, specific for each type of todo. |
## FakturoidUser Class

Namespace: Graspea.Fakturoid.Client.Models

User

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **FullName** | string | User full name |
| **Email** | string | User email |
| **AvatarUrl** | string | User avatar URL |
| **DefaultAccount** | string | Default account slug (Only on the /user.json endpoint); may be null, then choose from the accounts |
| **Permission** | string | User permission for the current account. Values: see **Graspea.Fakturoid.Client.Models.FakturoidUserPermissions**. |
| **AllowedScope** | List<string> | List of allowed scopes. Values: see **Graspea.Fakturoid.Client.Models.FakturoidAllowedScopes**. |
| **Accounts** | List<[FakturoidUserAccount](#fakturoiduseraccount-class)> | List of accounts the user has access to (Only on the /user.json endpoint) |
## FakturoidUserAccount Class

Namespace: Graspea.Fakturoid.Client.Models

User account information.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Slug** | string | Account URL slug.<br>Goes to https://app.fakturoid.cz/api/v3/accounts/{slug}/… |
| **Logo** | string | Account logo URL. |
| **Name** | string | Account name. |
| **RegistrationNo** | string | Account registration number. |
| **Permission** | string | Current user account permission. Values: see **Graspea.Fakturoid.Client.Models.FakturoidUserPermissions**. |
| **AllowedScope** | string[] | List of allowed scopes for current user. Values: see **Graspea.Fakturoid.Client.Models.FakturoidAllowedScopes**. |
## FakturoidUserPermissions Class

Namespace: Graspea.Fakturoid.Client.Models

Values of **Graspea.Fakturoid.Client.Models.FakturoidUser.Permission** and **Graspea.Fakturoid.Client.Models.FakturoidUserAccount.Permission** that appear in the examples of Fakturoid's API documentation.
The list is not exhaustive: the API values of other permission levels are not documented. Compare ordinally and handle a value that is not listed here.

### Fields

| Name | Type | Summary |
|---|---|---|
| **Owner** | string | Value \<c\>owner\</c\>. |
| **Read** | string | Value \<c\>read\</c\>. |
## FakturoidVatRateSummary Class

Namespace: Graspea.Fakturoid.Client.Models

VAT rate summary.

### Properties

| Name | Type | Summary |
|---|---|---|
| **VatRate** | decimal | VAT rate. |
| **Base** | decimal | Base total. |
| **Vat** | decimal | VAT total. |
| **Currency** | string | Currency. |
| **NativeBase** | decimal | Base total in account currency. |
| **NativeVat** | decimal | VAT total in account currency. |
| **NativeCurrency** | string | Account currency. |
## FakturoidWebhook Class

Namespace: Graspea.Fakturoid.Client.Models

Webhook

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **WebhookUrl** | string | URL of webhook endpoint |
| **AuthHeader** | string | Value sent as the Authorization header of every delivery |
| **Active** | bool? | Send webhook? |
| **Events** | List<string> | List of events when webhook is fired. Event names, see **Graspea.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **Url** | string | Webhook API address |
| **FailedDeliveriesUuid** | Guid? | Identifier for the failed-deliveries endpoint |
| **CreatedAt** | DateTimeOffset | Date and time of webhook creation |
| **UpdatedAt** | DateTimeOffset | Date and time of last webhook update |
## FakturoidWebhookDeliveryAttempt Class

Namespace: Graspea.Fakturoid.Client.Models

One attempt to deliver a webhook.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **RequestId** | string | Identifier of the request. |
| **ResponseStatus** | string | Response status, e.g. "ssl_error" or an HTTP status. |
| **ResponseContentType** | string | Content type of the response. |
| **ResponseBody** | string | Body of the response. |
| **StartedAt** | DateTimeOffset? | Date and time the attempt started. |
| **FinishedAt** | DateTimeOffset? | Date and time the attempt finished. |
| **CreatedAt** | DateTimeOffset | Date and time of creation. |
## FakturoidWebhookEvents Class

Namespace: Graspea.Fakturoid.Client.Models

Names of events that can trigger a webhook.

### Fields

| Name | Type | Summary |
|---|---|---|
| **InvoiceCreated** | string | Event \<c\>invoice_created\</c\>. |
| **InvoiceUpdated** | string | Event \<c\>invoice_updated\</c\>. |
| **InvoiceRemoved** | string | Event \<c\>invoice_removed\</c\>. |
| **InvoiceRestored** | string | Event \<c\>invoice_restored\</c\>. |
| **InvoiceOverdue** | string | Event \<c\>invoice_overdue\</c\>. |
| **InvoicePaid** | string | Event \<c\>invoice_paid\</c\>. |
| **InvoicePaymentAdded** | string | Event \<c\>invoice_payment_added\</c\>. |
| **InvoicePaymentRemoved** | string | Event \<c\>invoice_payment_removed\</c\>. |
| **InvoiceSent** | string | Event \<c\>invoice_sent\</c\>. |
| **InvoiceLocked** | string | Event \<c\>invoice_locked\</c\>. |
| **InvoiceUnlocked** | string | Event \<c\>invoice_unlocked\</c\>. |
| **InvoiceCancelled** | string | Event \<c\>invoice_cancelled\</c\>. |
| **InvoiceCancellationRemoved** | string | Event \<c\>invoice_cancellation_removed\</c\>. |
| **InvoiceUncollectible** | string | Event \<c\>invoice_uncollectible\</c\>. |
| **InvoiceUncollectibleRemoved** | string | Event \<c\>invoice_uncollectible_removed\</c\>. |
| **InvoiceEetStatusChanged** | string | EET 2.0 sale state changed (not sent when the sale is created); body.invoice is the full invoice. |
| **GeneratorCreated** | string | Event \<c\>generator_created\</c\>. |
| **GeneratorUpdated** | string | Event \<c\>generator_updated\</c\>. |
| **GeneratorRemoved** | string | Event \<c\>generator_removed\</c\>. |
| **GeneratorRestored** | string | Event \<c\>generator_restored\</c\>. |
| **RecurringGeneratorCreated** | string | Event \<c\>recurring_generator_created\</c\>. |
| **RecurringGeneratorUpdated** | string | Event \<c\>recurring_generator_updated\</c\>. |
| **RecurringGeneratorRemoved** | string | Event \<c\>recurring_generator_removed\</c\>. |
| **RecurringGeneratorRestored** | string | Event \<c\>recurring_generator_restored\</c\>. |
| **RecurringGeneratorInvoiceCreated** | string | Event \<c\>recurring_generator_invoice_created\</c\>. |
| **RecurringGeneratorPaused** | string | Event \<c\>recurring_generator_paused\</c\>. |
| **ExpenseCreated** | string | Event \<c\>expense_created\</c\>. |
| **ExpenseUpdated** | string | Event \<c\>expense_updated\</c\>. |
| **ExpenseRemoved** | string | Event \<c\>expense_removed\</c\>. |
| **ExpenseRestored** | string | Event \<c\>expense_restored\</c\>. |
| **ExpenseOverdue** | string | Event \<c\>expense_overdue\</c\>. |
| **ExpensePaid** | string | Event \<c\>expense_paid\</c\>. |
| **ExpensePaymentAdded** | string | Event \<c\>expense_payment_added\</c\>. |
| **ExpensePaymentRemoved** | string | Event \<c\>expense_payment_removed\</c\>. |
| **ExpenseLocked** | string | Event \<c\>expense_locked\</c\>. |
| **ExpenseUnlocked** | string | Event \<c\>expense_unlocked\</c\>. |
| **InboxFileCreated** | string | Event \<c\>inbox_file_created\</c\>. |
| **InboxFileUpdated** | string | Event \<c\>inbox_file_updated\</c\>. |
| **InboxFileRemoved** | string | Event \<c\>inbox_file_removed\</c\>. |
| **InboxFileRemovedAll** | string | Event \<c\>inbox_file_removed_all\</c\>. |
| **InboxFileOcrProcessingFailed** | string | Event \<c\>inbox_file_ocr_processing_failed\</c\>. |
| **InboxFileOcrProcessingRejected** | string | Event \<c\>inbox_file_ocr_processing_rejected\</c\>. |
| **InboxFileOcrProcessed** | string | Event \<c\>inbox_file_ocr_processed\</c\>. |
| **InventoryItemCreated** | string | Event \<c\>inventory_item_created\</c\>. |
| **InventoryItemUpdated** | string | Event \<c\>inventory_item_updated\</c\>. |
| **InventoryItemRemoved** | string | Event \<c\>inventory_item_removed\</c\>. |
| **InventoryItemArchived** | string | Event \<c\>inventory_item_archived\</c\>. |
| **InventoryItemUnarchived** | string | Event \<c\>inventory_item_unarchived\</c\>. |
| **InventoryMoveCreated** | string | Event \<c\>inventory_move_created\</c\>. |
| **InventoryMoveUpdated** | string | Event \<c\>inventory_move_updated\</c\>. |
| **InventoryMoveRemoved** | string | Event \<c\>inventory_move_removed\</c\>. |
| **SubjectCreated** | string | Event \<c\>subject_created\</c\>. |
| **SubjectUpdated** | string | Event \<c\>subject_updated\</c\>. |
| **SubjectRemoved** | string | Event \<c\>subject_removed\</c\>. |
## FakturoidWebhookFailedDelivery Class

Namespace: Graspea.Fakturoid.Client.Models

Webhook delivery that failed.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **EventName** | string | Name of the event, see **Graspea.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **IdempotencyKey** | string | Idempotency key of the delivery. |
| **Url** | string | URL the delivery was sent to. |
| **Body** | [FakturoidWebhookPayload](#fakturoidwebhookpayload-class) | Payload of the delivery. |
| **CreatedAt** | DateTimeOffset | Date and time of creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last update. |
| **Deliveries** | List<[FakturoidWebhookDeliveryAttempt](#fakturoidwebhookdeliveryattempt-class)> | Delivery attempts. |
## FakturoidWebhookPayload Class

Namespace: Graspea.Fakturoid.Client.Models

Body of a webhook delivery.

### Remarks

Deliveries carry an Idempotency-Key header; deduplicate by it. Verify the Authorization header against the webhook's **Graspea.Fakturoid.Client.Models.FakturoidWebhook.AuthHeader** with **Graspea.Fakturoid.Client.Models.FakturoidWebhookPayload.VerifyAuthorizationHeader(System.String,System.String)**.

### Properties

| Name | Type | Summary |
|---|---|---|
| **WebhookId** | int | Identifier of the webhook that was fired. |
| **EventName** | string | Name of the event, see **Graspea.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **CreatedAt** | DateTimeOffset | Date and time of the event. |
| **Body** | JsonElement | Event payload: resource objects keyed by name (invoice, expense, subject, payment, inbox_files {count}, ...). |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [GetBodyObject(string key)](#getbodyobjectstring-key) | T | Deserializes one resource object from **Graspea.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**, e.g. \<c\>GetBodyObject<FakturoidInvoice>("invoice")\</c\>. |
| [Parse(string json)](#parsestring-json) | [FakturoidWebhookPayload](#fakturoidwebhookpayload-class) | Parses the JSON body of a webhook delivery. |
| [VerifyAuthorizationHeader(string authorizationHeader, string expectedAuthHeader)](#verifyauthorizationheaderstring-authorizationheader-string-expectedauthheader) | bool | Checks the Authorization header of a webhook delivery against the webhook's **Graspea.Fakturoid.Client.Models.FakturoidWebhook.AuthHeader** in constant time. |
### Methods

#### GetBodyObject(string key)

Deserializes one resource object from **Graspea.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**, e.g. <c>GetBodyObject&lt;FakturoidInvoice&gt;("invoice")</c>.

| Parameter | Type | Description |
|---|---|---|
| key | string | The name of the member of **Graspea.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**. |


#### Returns

T

The deserialized object, or the default value when the member is missing or null.

#### Parse(string json)

Parses the JSON body of a webhook delivery.

| Parameter | Type | Description |
|---|---|---|
| json | string | The JSON text received. |


#### Returns

[FakturoidWebhookPayload](#fakturoidwebhookpayload-class)

The parsed **Graspea.Fakturoid.Client.Models.FakturoidWebhookPayload**.

#### VerifyAuthorizationHeader(string authorizationHeader, string expectedAuthHeader)

Checks the Authorization header of a webhook delivery against the webhook's **Graspea.Fakturoid.Client.Models.FakturoidWebhook.AuthHeader** in constant time.

| Parameter | Type | Description |
|---|---|---|
| authorizationHeader | string | The value of the Authorization header received; null or empty gives false. |
| expectedAuthHeader | string | The **Graspea.Fakturoid.Client.Models.FakturoidWebhook.AuthHeader** the webhook was registered with, the whole value including any scheme such as \<c\>Bearer\</c\>. |


#### Returns

bool

True when both values are equal, character for character.

## ExpenseStatusCondition Enum

Namespace: Graspea.Fakturoid.Client.Proxies

Query status condition for listing expenses

### Values

| Name | Summary |
|---|---|
| **Any** | Any status of expense |
| **Open** | Expense is open |
| **Overdue** | Expense is overdue |
| **Paid** | Expense is paid |
## ExpenseTypeCondition Enum

Namespace: Graspea.Fakturoid.Client.Proxies

Query document type condition for listing expenses

### Values

| Name | Summary |
|---|---|
| **Any** | Any type of expense document |
| **Invoice** | Invoice |
| **Bill** | Bill (receipt) |
| **Other** | Other document |
## FakturoidBankAccountsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class form working with bank accounts

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(CancellationToken cancellationToken)](#selectasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidBankAccount](#fakturoidbankaccount-class)>> | Gets asynchronously list of all bank accounts. |
### Methods

#### SelectAsync(CancellationToken cancellationToken)

Gets asynchronously list of all bank accounts.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidBankAccount](#fakturoidbankaccount-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidBankAccount** instances.

## FakturoidEntityProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Proxy class for working with any Fakturoid entity

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
## FakturoidEventsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with events

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of all current events. |
| [SelectAsync(int page, DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of current events, paged by 40. |
| [SelectPaidAsync(DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)](#selectpaidasyncdatetimeoffset--since-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of all current events about paid invoices. |
| [SelectPaidAsync(int page, DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)](#selectpaidasyncint-page-datetimeoffset--since-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of current events about paid invoices, paged by 40. |
### Methods

#### SelectAsync(DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of all current events.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectAsync(int page, DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of current events, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectPaidAsync(DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of all current events about paid invoices.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectPaidAsync(int page, DateTimeOffset? since, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of current events about paid invoices, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidEvent** instances.

## FakturoidExpensePaymentsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with expense payments.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int expenseId, FakturoidExpensePayment payment, CancellationToken cancellationToken)](#createasyncint-expenseid-fakturoidexpensepayment-payment-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously a payment of the expense. |
| [DeleteAsync(int expenseId, int paymentId, CancellationToken cancellationToken)](#deleteasyncint-expenseid-int-paymentid-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously a payment of the expense. |
### Methods

#### CreateAsync(int expenseId, FakturoidExpensePayment payment, CancellationToken cancellationToken)

Creates asynchronously a payment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| payment | [FakturoidExpensePayment](#fakturoidexpensepayment-class) | The new payment. If omitted, Fakturoid applies its defaults (the remaining amount to pay). |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created payment.

#### DeleteAsync(int expenseId, int paymentId, CancellationToken cancellationToken)

Deletes asynchronously a payment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| paymentId | int | The payment id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



## FakturoidExpensesProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with expenses.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidExpense entity, CancellationToken cancellationToken)](#createasyncfakturoidexpense-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new expense. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the expense with specified id. |
| [DownloadAttachmentAsync(int expenseId, int attachmentId, CancellationToken cancellationToken)](#downloadattachmentasyncint-expenseid-int-attachmentid-cancellationtoken-cancellationtoken) | Task<byte[]> | Downloads asynchronously an attachment of the expense. |
| [DownloadAttachmentAsync(int expenseId, int attachmentId, Stream destination, CancellationToken cancellationToken)](#downloadattachmentasyncint-expenseid-int-attachmentid-stream-destination-cancellationtoken-cancellationtoken) | Task<bool> | Downloads asynchronously an attachment of the expense into the destination stream, without holding it in memory. |
| [LockAsync(int id, CancellationToken cancellationToken)](#lockasyncint-id-cancellationtoken-cancellationtoken) | Task | Locks asynchronously the expense. |
| [SearchAsync(string query, IEnumerable<string> tags, CancellationToken cancellationToken)](#searchasyncstring-query-ienumerablestring-tags-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Searches asynchronously all expenses by query and/or tags. |
| [SearchAsync(int page, string query, IEnumerable<string> tags, CancellationToken cancellationToken)](#searchasyncint-page-string-query-ienumerablestring-tags-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Searches asynchronously expenses by query and/or tags with pagination. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-string-variablesymbol-expensestatuscondition-status-expensetypecondition-documenttype-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Gets asynchronously list of all expenses. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-string-variablesymbol-expensestatuscondition-status-expensetypecondition-documenttype-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Gets asynchronously paged list of expenses. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidExpense](#fakturoidexpense-class)> | Selects asynchronously single expense with specified ID. |
| [UnlockAsync(int id, CancellationToken cancellationToken)](#unlockasyncint-id-cancellationtoken-cancellationtoken) | Task | Unlocks asynchronously the expense. |
| [UpdateAsync(FakturoidExpense entity, CancellationToken cancellationToken)](#updateasyncfakturoidexpense-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidExpense](#fakturoidexpense-class)> | Updates asynchronously the specified expense. |
### Methods

#### CreateAsync(FakturoidExpense entity, CancellationToken cancellationToken)

Creates asynchronously the specified new expense.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidExpense](#fakturoidexpense-class) | The new expense. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created expense.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously the expense with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### DownloadAttachmentAsync(int expenseId, int attachmentId, CancellationToken cancellationToken)

Downloads asynchronously an attachment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| attachmentId | int | The attachment id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<byte[]>

The file as a byte array, or <c>null</c> if the API answers with no content.

#### DownloadAttachmentAsync(int expenseId, int attachmentId, Stream destination, CancellationToken cancellationToken)

Downloads asynchronously an attachment of the expense into the destination stream, without holding it in memory.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| attachmentId | int | The attachment id. |
| destination | Stream | The stream that receives the file; it is written to, never disposed. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<bool>

True when the file was written; false, with nothing written, when the API answers with no content.

#### LockAsync(int id, CancellationToken cancellationToken)

Locks asynchronously the expense.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### SearchAsync(string query, IEnumerable\<string\> tags, CancellationToken cancellationToken)

Searches asynchronously all expenses by query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |
| tags | IEnumerable<string> | List only expenses having these tags. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

Collection of search results.

#### SearchAsync(int page, string query, IEnumerable\<string\> tags, CancellationToken cancellationToken)

Searches asynchronously expenses by query and/or tags with pagination.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| query | string | Search string. |
| tags | IEnumerable<string> | List only expenses having these tags. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

Collection of search results.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType, CancellationToken cancellationToken)

Gets asynchronously list of all expenses.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only expenses created since certain date. |
| until | DateTimeOffset? | List only expenses created until certain date. |
| updatedSince | DateTimeOffset? | List only expenses updated since certain date. |
| updatedUntil | DateTimeOffset? | List only expenses updated until certain date. |
| subjectId | int? | List only expenses of the subject with this ID. |
| customId | string | The custom identifier used for filtering. |
| number | string | The expense number used for filtering. |
| variableSymbol | string | The variable symbol used for filtering. |
| status | [ExpenseStatusCondition](#expensestatuscondition-enum) | List only expenses with this status. |
| documentType | [ExpenseTypeCondition](#expensetypecondition-enum) | List only expenses of this document type. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidExpense** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType, CancellationToken cancellationToken)

Gets asynchronously paged list of expenses.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | List only expenses created since certain date. |
| until | DateTimeOffset? | List only expenses created until certain date. |
| updatedSince | DateTimeOffset? | List only expenses updated since certain date. |
| updatedUntil | DateTimeOffset? | List only expenses updated until certain date. |
| subjectId | int? | List only expenses of the subject with this ID. |
| customId | string | The custom identifier used for filtering. |
| number | string | The expense number used for filtering. |
| variableSymbol | string | The variable symbol used for filtering. |
| status | [ExpenseStatusCondition](#expensestatuscondition-enum) | List only expenses with this status. |
| documentType | [ExpenseTypeCondition](#expensetypecondition-enum) | List only expenses of this document type. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidExpense** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single expense with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidExpense](#fakturoidexpense-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidExpense** class.

#### UnlockAsync(int id, CancellationToken cancellationToken)

Unlocks asynchronously the expense.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### UpdateAsync(FakturoidExpense entity, CancellationToken cancellationToken)

Updates asynchronously the specified expense.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidExpense](#fakturoidexpense-class) | The expense to update. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidExpense](#fakturoidexpense-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidExpense** class with modified entity.

## FakturoidGeneratorsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with invoice generators (templates).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidGenerator entity, CancellationToken cancellationToken)](#createasyncfakturoidgenerator-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new generator template. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the generator template with specified id. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--updatedsince-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>> | Gets asynchronously list of all generator templates. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--updatedsince-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>> | Gets asynchronously paged list of generator templates. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidGenerator](#fakturoidgenerator-class)> | Selects asynchronously single generator template with specified ID. |
| [UpdateAsync(FakturoidGenerator entity, CancellationToken cancellationToken)](#updateasyncfakturoidgenerator-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidGenerator](#fakturoidgenerator-class)> | Updates asynchronously the specified generator template. Only the members that are not null are sent. |
### Methods

#### CreateAsync(FakturoidGenerator entity, CancellationToken cancellationToken)

Creates asynchronously the specified new generator template.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidGenerator](#fakturoidgenerator-class) | The new generator template. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created generator template.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously the generator template with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The generator template id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the deletion is done.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of all generator templates.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidGenerator** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously paged list of generator templates.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidGenerator** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single generator template with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The generator template id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidGenerator](#fakturoidgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidGenerator** class.

#### UpdateAsync(FakturoidGenerator entity, CancellationToken cancellationToken)

Updates asynchronously the specified generator template. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidGenerator](#fakturoidgenerator-class) | The generator template to update; its \<c\>Id\</c\> selects the record. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidGenerator](#fakturoidgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidGenerator** class with modified entity.

## FakturoidInboxFilesProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inbox files.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidInboxFile file, CancellationToken cancellationToken)](#createasyncfakturoidinboxfile-file-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new inbox file. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the inbox file with specified id. |
| [DownloadAsync(int id, CancellationToken cancellationToken)](#downloadasyncint-id-cancellationtoken-cancellationtoken) | Task<byte[]> | Downloads asynchronously the inbox file. |
| [DownloadAsync(int id, Stream destination, CancellationToken cancellationToken)](#downloadasyncint-id-stream-destination-cancellationtoken-cancellationtoken) | Task<bool> | Downloads asynchronously the inbox file into the destination stream, without holding it in memory. |
| [SelectAsync(CancellationToken cancellationToken)](#selectasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>> | Gets asynchronously list of all inbox files. |
| [SelectAsync(int page, CancellationToken cancellationToken)](#selectasyncint-page-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>> | Gets asynchronously paged list of inbox files. |
| [SendToOcrAsync(int id, CancellationToken cancellationToken)](#sendtoocrasyncint-id-cancellationtoken-cancellationtoken) | Task | Sends asynchronously the inbox file to OCR. |
### Methods

#### CreateAsync(FakturoidInboxFile file, CancellationToken cancellationToken)

Creates asynchronously the specified new inbox file.

| Parameter | Type | Description |
|---|---|---|
| file | [FakturoidInboxFile](#fakturoidinboxfile-class) | The new inbox file. **Graspea.Fakturoid.Client.Models.FakturoidInboxFile.Attachment** is required. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created inbox file.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously the inbox file with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### DownloadAsync(int id, CancellationToken cancellationToken)

Downloads asynchronously the inbox file.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<byte[]>

The file as a byte array, or <c>null</c> if the API answers with no content.

#### DownloadAsync(int id, Stream destination, CancellationToken cancellationToken)

Downloads asynchronously the inbox file into the destination stream, without holding it in memory.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |
| destination | Stream | The stream that receives the file; it is written to, never disposed. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<bool>

True when the file was written; false, with nothing written, when the API answers with no content.

#### SelectAsync(CancellationToken cancellationToken)

Gets asynchronously list of all inbox files.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInboxFile** instances.

#### SelectAsync(int page, CancellationToken cancellationToken)

Gets asynchronously paged list of inbox files.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInboxFile** instances.

#### SendToOcrAsync(int id, CancellationToken cancellationToken)

Sends asynchronously the inbox file to OCR.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



## FakturoidInventoryItemsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inventory items.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ArchiveAsync(int id, CancellationToken cancellationToken)](#archiveasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Archives asynchronously the inventory item. |
| [CreateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken)](#createasyncfakturoidinventoryitem-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new inventory item. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the inventory item with specified id. |
| [SearchAsync(string query, CancellationToken cancellationToken)](#searchasyncstring-query-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Searches asynchronously all inventory items. |
| [SearchAsync(int page, string query, CancellationToken cancellationToken)](#searchasyncint-page-string-query-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Searches asynchronously all inventory items with pagination. |
| [SelectArchivedAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)](#selectarchivedasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously list of all archived inventory items. |
| [SelectArchivedAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)](#selectarchivedasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously paged list of archived inventory items. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously list of all inventory items. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously paged list of inventory items. |
| [SelectLowQuantityAsync(CancellationToken cancellationToken)](#selectlowquantityasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously all inventory items whose quantity is below the minimum quantity. |
| [SelectLowQuantityAsync(int page, CancellationToken cancellationToken)](#selectlowquantityasyncint-page-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously one page of inventory items whose quantity is below the minimum quantity. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Selects asynchronously single inventory item with specified ID. |
| [UnarchiveAsync(int id, CancellationToken cancellationToken)](#unarchiveasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Unarchives asynchronously the inventory item. |
| [UpdateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken)](#updateasyncfakturoidinventoryitem-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Updates asynchronously the specified inventory item. Only the members that are not null are sent. |
### Methods

#### ArchiveAsync(int id, CancellationToken cancellationToken)

Archives asynchronously the inventory item.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

#### CreateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken)

Creates asynchronously the specified new inventory item.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInventoryItem](#fakturoidinventoryitem-class) | The new inventory item. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created inventory item.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously the inventory item with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the deletion is done.

#### SearchAsync(string query, CancellationToken cancellationToken)

Searches asynchronously all inventory items.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

Collection of search results.

#### SearchAsync(int page, string query, CancellationToken cancellationToken)

Searches asynchronously all inventory items with pagination.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| query | string | Search string. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

Collection of search results.

#### SelectArchivedAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)

Gets asynchronously list of all archived inventory items.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectArchivedAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)

Gets asynchronously paged list of archived inventory items.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)

Gets asynchronously list of all inventory items.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku, CancellationToken cancellationToken)

Gets asynchronously paged list of inventory items.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectLowQuantityAsync(CancellationToken cancellationToken)

Gets asynchronously all inventory items whose quantity is below the minimum quantity.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectLowQuantityAsync(int page, CancellationToken cancellationToken)

Gets asynchronously one page of inventory items whose quantity is below the minimum quantity.

| Parameter | Type | Description |
|---|---|---|
| page | int | Page number (1-based). |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single inventory item with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** class.

#### UnarchiveAsync(int id, CancellationToken cancellationToken)

Unarchives asynchronously the inventory item.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

#### UpdateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken)

Updates asynchronously the specified inventory item. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInventoryItem](#fakturoidinventoryitem-class) | The inventory item to update; its \<c\>Id\</c\> selects the record. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

## FakturoidInventoryMovesProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inventory moves.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken)](#createasyncint-inventoryitemid-fakturoidinventorymove-move-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new inventory move. |
| [DeleteAsync(int inventoryItemId, int id, CancellationToken cancellationToken)](#deleteasyncint-inventoryitemid-int-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the inventory move. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--inventoryitemid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>> | Gets asynchronously list of all inventory moves. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--inventoryitemid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>> | Gets asynchronously paged list of inventory moves. |
| [SelectSingleAsync(int inventoryItemId, int id, CancellationToken cancellationToken)](#selectsingleasyncint-inventoryitemid-int-id-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)> | Selects asynchronously single inventory move. |
| [UpdateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken)](#updateasyncint-inventoryitemid-fakturoidinventorymove-move-cancellationtoken-cancellationtoken) | Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)> | Updates asynchronously the specified inventory move. The direction of an existing move cannot be changed. |
### Methods

#### CreateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken)

Creates asynchronously the specified new inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| move | [FakturoidInventoryMove](#fakturoidinventorymove-class) | The new inventory move. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created inventory move.

#### DeleteAsync(int inventoryItemId, int id, CancellationToken cancellationToken)

Deletes asynchronously the inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| id | int | The inventory move id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the deletion is done.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId, CancellationToken cancellationToken)

Gets asynchronously list of all inventory moves.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only moves created since certain date. |
| until | DateTimeOffset? | List only moves created until certain date. |
| updatedSince | DateTimeOffset? | List only moves updated since certain date. |
| updatedUntil | DateTimeOffset? | List only moves updated until certain date. |
| inventoryItemId | int? | List only moves of the inventory item with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryMove** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId, CancellationToken cancellationToken)

Gets asynchronously paged list of inventory moves.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only moves created since certain date. |
| until | DateTimeOffset? | List only moves created until certain date. |
| updatedSince | DateTimeOffset? | List only moves updated since certain date. |
| updatedUntil | DateTimeOffset? | List only moves updated until certain date. |
| inventoryItemId | int? | List only moves of the inventory item with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidInventoryMove** instances.

#### SelectSingleAsync(int inventoryItemId, int id, CancellationToken cancellationToken)

Selects asynchronously single inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| id | int | The inventory move id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryMove** class.

#### UpdateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken)

Updates asynchronously the specified inventory move. The direction of an existing move cannot be changed.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| move | [FakturoidInventoryMove](#fakturoidinventorymove-class) | The inventory move to update; its \<c\>Id\</c\> selects the record. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInventoryMove** class with modified entity.

## FakturoidInvoiceMessageProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for sending messages related to invoices

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SendAsync(int invoiceId, FakturoidInvoiceMessage message, CancellationToken cancellationToken)](#sendasyncint-invoiceid-fakturoidinvoicemessage-message-cancellationtoken-cancellationtoken) | Task | Sends message to the invoice's subject |
### Methods

#### SendAsync(int invoiceId, FakturoidInvoiceMessage message, CancellationToken cancellationToken)

Sends message to the invoice's subject

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| message | [FakturoidInvoiceMessage](#fakturoidinvoicemessage-class) | Optional message,  [](https://www.fakturoid.cz/api/v3/invoice-messages) |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that represents the asynchronous operation.

## FakturoidInvoicePaymentsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for invoice payments

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int invoiceId, FakturoidInvoicePayment payment, CancellationToken cancellationToken)](#createasyncint-invoiceid-fakturoidinvoicepayment-payment-cancellationtoken-cancellationtoken) | Task<int> | Create payment for the invoice |
| [CreateTaxDocumentAsync(int invoiceId, int paymentId, CancellationToken cancellationToken)](#createtaxdocumentasyncint-invoiceid-int-paymentid-cancellationtoken-cancellationtoken) | Task<[FakturoidInvoicePayment](#fakturoidinvoicepayment-class)> | Issues a tax document for a payment on a proforma; returns the payment with tax_document_id. Also used for EET partial payments. |
| [DeleteAsync(int invoiceId, int paymentId, CancellationToken cancellationToken)](#deleteasyncint-invoiceid-int-paymentid-cancellationtoken-cancellationtoken) | Task | Delete payment for the invoice |
### Methods

#### CreateAsync(int invoiceId, FakturoidInvoicePayment payment, CancellationToken cancellationToken)

Create payment for the invoice

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| payment | [FakturoidInvoicePayment](#fakturoidinvoicepayment-class) | [](https://www.fakturoid.cz/api/v3/invoice-payments) |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created payment.

#### CreateTaxDocumentAsync(int invoiceId, int paymentId, CancellationToken cancellationToken)

Issues a tax document for a payment on a proforma; returns the payment with tax_document_id. Also used for EET partial payments.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| paymentId | int | Identification of the payment |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInvoicePayment](#fakturoidinvoicepayment-class)>

The payment, with its tax document ID.

#### DeleteAsync(int invoiceId, int paymentId, CancellationToken cancellationToken)

Delete payment for the invoice

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| paymentId | int | Identification of the payment |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that represents the asynchronous operation.

## FakturoidInvoicesProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with invoices.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [Cancel(int invoiceId, CancellationToken cancellationToken)](#cancelint-invoiceid-cancellationtoken-cancellationtoken) | Task | Cancels the specified invoice asynchronously. |
| [CreateAsync(FakturoidInvoice entity, CancellationToken cancellationToken)](#createasyncfakturoidinvoice-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new invoice. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously invoice with specified id. |
| [DownloadAttachment(int invoiceId, int attachmentId, CancellationToken cancellationToken)](#downloadattachmentint-invoiceid-int-attachmentid-cancellationtoken-cancellationtoken) | Task<byte[]> | Downloads the attachment for the specified invoice asynchronously. |
| [DownloadAttachment(int invoiceId, int attachmentId, Stream destination, CancellationToken cancellationToken)](#downloadattachmentint-invoiceid-int-attachmentid-stream-destination-cancellationtoken-cancellationtoken) | Task<bool> | Downloads the attachment for the specified invoice asynchronously into the destination stream, without holding it in memory. |
| [DownloadPdfAsync(int id, CancellationToken cancellationToken)](#downloadpdfasyncint-id-cancellationtoken-cancellationtoken) | Task<byte[]> | Downloads the PDF representation of the specified invoice asynchronously. |
| [DownloadPdfAsync(int id, Stream destination, CancellationToken cancellationToken)](#downloadpdfasyncint-id-stream-destination-cancellationtoken-cancellationtoken) | Task<bool> | Downloads the PDF representation of the specified invoice asynchronously into the destination stream, without holding it in memory. |
| [LockAsync(int invoiceId, CancellationToken cancellationToken)](#lockasyncint-invoiceid-cancellationtoken-cancellationtoken) | Task | Locks the specified invoice asynchronously. |
| [MarkAsSent(int invoiceId, CancellationToken cancellationToken)](#markassentint-invoiceid-cancellationtoken-cancellationtoken) | Task | Marks the specified invoice as sent asynchronously. |
| [MarkAsUncollectibleAsync(int invoiceId, CancellationToken cancellationToken)](#markasuncollectibleasyncint-invoiceid-cancellationtoken-cancellationtoken) | Task | Marks the specified invoice as uncollectible asynchronously. |
| [SearchAsync(string query, IEnumerable<string> tags, CancellationToken cancellationToken)](#searchasyncstring-query-ienumerablestring-tags-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Searches asynchronously for invoices based on the specified query and/or tags. |
| [SearchAsync(int page, string query, IEnumerable<string> tags, CancellationToken cancellationToken)](#searchasyncint-page-string-query-ienumerablestring-tags-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Searches asynchronously for invoices based on the specified query and/or tags. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-invoicestatuscondition-status-invoicetypecondition-documenttype-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Selects asynchronously a list of invoices based on the specified conditions. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-invoicestatuscondition-status-invoicetypecondition-documenttype-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Selects asynchronously a paged list of invoices based on the specified conditions. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidInvoice](#fakturoidinvoice-class)> | Selects asynchronously single invoice with specified ID. |
| [UndoCancelAsync(int invoiceId, CancellationToken cancellationToken)](#undocancelasyncint-invoiceid-cancellationtoken-cancellationtoken) | Task | Reverts the cancellation of the specified invoice asynchronously. |
| [UndoUncollectibleAsync(int invoiceId, CancellationToken cancellationToken)](#undouncollectibleasyncint-invoiceid-cancellationtoken-cancellationtoken) | Task | Reverts the uncollectible status of the specified invoice asynchronously. |
| [UnlockAsync(int invoiceId, CancellationToken cancellationToken)](#unlockasyncint-invoiceid-cancellationtoken-cancellationtoken) | Task | Unlocks the specified invoice asynchronously. |
| [UpdateAsync(FakturoidInvoice entity, CancellationToken cancellationToken)](#updateasyncfakturoidinvoice-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidInvoice](#fakturoidinvoice-class)> | Updates asynchronously the specified invoice. |
### Methods

#### Cancel(int invoiceId, CancellationToken cancellationToken)

Cancels the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to cancel. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### CreateAsync(FakturoidInvoice entity, CancellationToken cancellationToken)

Creates asynchronously the specified new invoice.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInvoice](#fakturoidinvoice-class) | The new invoice. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created invoice.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously invoice with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The contact id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### DownloadAttachment(int invoiceId, int attachmentId, CancellationToken cancellationToken)

Downloads the attachment for the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice. |
| attachmentId | int | The ID of the attachment. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<byte[]>

A task that represents the asynchronous operation. The task result contains the file bytes, or null when the file cannot be downloaded (204 No Content).

#### DownloadAttachment(int invoiceId, int attachmentId, Stream destination, CancellationToken cancellationToken)

Downloads the attachment for the specified invoice asynchronously into the destination stream, without holding it in memory.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice. |
| attachmentId | int | The ID of the attachment. |
| destination | Stream | The stream that receives the file; it is written to, never disposed. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<bool>

True when the file was written; false, with nothing written, when it cannot be downloaded (204 No Content).

#### DownloadPdfAsync(int id, CancellationToken cancellationToken)

Downloads the PDF representation of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| id | int | The ID of the invoice to download. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<byte[]>

A task that represents the asynchronous operation. The task result contains the PDF file as a byte array or <c>null</c>, if file is not ready yet. If file is not ready, try again in a second or two.

#### DownloadPdfAsync(int id, Stream destination, CancellationToken cancellationToken)

Downloads the PDF representation of the specified invoice asynchronously into the destination stream, without holding it in memory.

| Parameter | Type | Description |
|---|---|---|
| id | int | The ID of the invoice to download. |
| destination | Stream | The stream that receives the PDF; it is written to, never disposed. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<bool>

True when the PDF was written; false, with nothing written, when it is not ready yet (204 No Content). If it is not ready, try again in a second or two.

#### LockAsync(int invoiceId, CancellationToken cancellationToken)

Locks the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to lock. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### MarkAsSent(int invoiceId, CancellationToken cancellationToken)

Marks the specified invoice as sent asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to mark as sent. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### MarkAsUncollectibleAsync(int invoiceId, CancellationToken cancellationToken)

Marks the specified invoice as uncollectible asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to mark as uncollectible. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### SearchAsync(string query, IEnumerable\<string\> tags, CancellationToken cancellationToken)

Searches asynchronously for invoices based on the specified query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| query | string | The search query string. |
| tags | IEnumerable<string> | Tags the invoices must have. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** instances that match the search.

#### SearchAsync(int page, string query, IEnumerable\<string\> tags, CancellationToken cancellationToken)

Searches asynchronously for invoices based on the specified query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| query | string | The search query string. |
| tags | IEnumerable<string> | Tags the invoices must have. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** instances that match the search.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType, CancellationToken cancellationToken)

Selects asynchronously a list of invoices based on the specified conditions.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date from which to start listing invoices. |
| until | DateTimeOffset? | The date until which to list invoices. |
| updatedSince | DateTimeOffset? | The date from which to start listing updated invoices. |
| updatedUntil | DateTimeOffset? | The date until which to list updated invoices. |
| subjectId | int? | The ID of the subject (customer) to filter invoices. |
| customId | string | The custom ID to filter invoices. |
| number | string | The invoice number to filter invoices. |
| status | [InvoiceStatusCondition](#invoicestatuscondition-enum) | The status condition to filter invoices. |
| documentType | [InvoiceTypeCondition](#invoicetypecondition-enum) | The document type condition to filter invoices. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType, CancellationToken cancellationToken)

Selects asynchronously a paged list of invoices based on the specified conditions.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date from which to start listing invoices. |
| until | DateTimeOffset? | The date until which to list invoices. |
| updatedSince | DateTimeOffset? | The date from which to start listing updated invoices. |
| updatedUntil | DateTimeOffset? | The date until which to list updated invoices. |
| subjectId | int? | The ID of the subject (customer) to filter invoices. |
| customId | string | The custom ID to filter invoices. |
| number | string | The invoice number to filter invoices. |
| status | [InvoiceStatusCondition](#invoicestatuscondition-enum) | The status condition to filter invoices. |
| documentType | [InvoiceTypeCondition](#invoicetypecondition-enum) | The document type condition to filter invoices. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single invoice with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The invoice id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInvoice](#fakturoidinvoice-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** class.

#### UndoCancelAsync(int invoiceId, CancellationToken cancellationToken)

Reverts the cancellation of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to undo cancellation. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### UndoUncollectibleAsync(int invoiceId, CancellationToken cancellationToken)

Reverts the uncollectible status of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to undo uncollectible status. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### UnlockAsync(int invoiceId, CancellationToken cancellationToken)

Unlocks the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to unlock. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### UpdateAsync(FakturoidInvoice entity, CancellationToken cancellationToken)

Updates asynchronously the specified invoice.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInvoice](#fakturoidinvoice-class) | The invoice to update. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidInvoice](#fakturoidinvoice-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidInvoice** class with modified entity.

## FakturoidNumberFormatsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with number formats

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(CancellationToken cancellationToken)](#selectasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidNumberFormat](#fakturoidnumberformat-class)>> | Gets asynchronously list of all number formats. |
### Methods

#### SelectAsync(CancellationToken cancellationToken)

Gets asynchronously list of all number formats.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidNumberFormat](#fakturoidnumberformat-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidNumberFormat** instances.

## FakturoidRecurringGeneratorsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with recurring invoice generators.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ActivateAsync(int id, DateTime? nextOccurrenceOn, CancellationToken cancellationToken)](#activateasyncint-id-datetime--nextoccurrenceon-cancellationtoken-cancellationtoken) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Activates asynchronously the paused recurring generator. |
| [CreateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken)](#createasyncfakturoidrecurringgenerator-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new recurring generator. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously the recurring generator with specified id. |
| [PauseAsync(int id, CancellationToken cancellationToken)](#pauseasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Pauses asynchronously the recurring generator. Pausing an already paused or finished generator results in HTTP 422. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-datetimeoffset--updatedsince-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>> | Gets asynchronously list of all recurring generators. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--updatedsince-int--subjectid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>> | Gets asynchronously paged list of recurring generators. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Selects asynchronously single recurring generator with specified ID. |
| [UpdateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken)](#updateasyncfakturoidrecurringgenerator-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Updates asynchronously the specified recurring generator. Only the members that are not null are sent. |
### Methods

#### ActivateAsync(int id, DateTime? nextOccurrenceOn, CancellationToken cancellationToken)

Activates asynchronously the paused recurring generator.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |
| nextOccurrenceOn | DateTime? | Date of the next invoice. When null, the generator chooses it. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

#### CreateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken)

Creates asynchronously the specified new recurring generator.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class) | The new recurring generator. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created recurring generator.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously the recurring generator with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task

A task that completes when the deletion is done.

#### PauseAsync(int id, CancellationToken cancellationToken)

Pauses asynchronously the recurring generator. Pausing an already paused or finished generator results in HTTP 422.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously list of all recurring generators.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId, CancellationToken cancellationToken)

Gets asynchronously paged list of recurring generators.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single recurring generator with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** class.

#### UpdateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken)

Updates asynchronously the specified recurring generator. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class) | The recurring generator to update; its \<c\>Id\</c\> selects the record. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

## FakturoidSubjectsProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with subjects/contacts.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidSubject entity, CancellationToken cancellationToken)](#createasyncfakturoidsubject-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously the specified new subject. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously with specified id. |
| [SearchAsync(string query, CancellationToken cancellationToken)](#searchasyncstring-query-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note. |
| [SearchAsync(int page, string query, CancellationToken cancellationToken)](#searchasyncint-page-string-query-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note with pagination. |
| [SelectAsync(DateTime? createdSince, DateTimeOffset? updatedSince, string customId, CancellationToken cancellationToken)](#selectasyncdatetime--createdsince-datetimeoffset--updatedsince-string-customid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Gets asynchronously list of all subjects. |
| [SelectAsync(int page, DateTime? createdSince, DateTimeOffset? updatedSince, string customId, CancellationToken cancellationToken)](#selectasyncint-page-datetime--createdsince-datetimeoffset--updatedsince-string-customid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Gets asynchronously paged list of subjects |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidSubject](#fakturoidsubject-class)> | Selects asynchronously single subject with specified ID. |
| [UpdateAsync(FakturoidSubject entity, CancellationToken cancellationToken)](#updateasyncfakturoidsubject-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidSubject](#fakturoidsubject-class)> | Updates asynchronously the specified subject. |
### Methods

#### CreateAsync(FakturoidSubject entity, CancellationToken cancellationToken)

Creates asynchronously the specified new subject.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidSubject](#fakturoidsubject-class) | The new subject. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

ID of newly created subject.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The contact id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### SearchAsync(string query, CancellationToken cancellationToken)

Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

Collection of search results.

#### SearchAsync(int page, string query, CancellationToken cancellationToken)

Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note with pagination.

| Parameter | Type | Description |
|---|---|---|
| query | int | Search string. |
| page | string | The page number. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

Collection of search results.

#### SelectAsync(DateTime? createdSince, DateTimeOffset? updatedSince, string customId, CancellationToken cancellationToken)

Gets asynchronously list of all subjects.

| Parameter | Type | Description |
|---|---|---|
| customId | DateTime? | The custom identifier used for filtering. |
| createdSince | DateTimeOffset? | List only subjects created since certain date. |
| updatedSince | string | List only subjects updated since certain date. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidSubject** instances.

#### SelectAsync(int page, DateTime? createdSince, DateTimeOffset? updatedSince, string customId, CancellationToken cancellationToken)

Gets asynchronously paged list of subjects

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| createdSince | DateTime? | List only subjects created since certain date. |
| updatedSince | DateTimeOffset? | List only subjects updated since certain date. |
| customId | string | The custom identifier used for filtering. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidSubject** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Selects asynchronously single subject with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The subject id. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidSubject](#fakturoidsubject-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidSubject** class.

#### UpdateAsync(FakturoidSubject entity, CancellationToken cancellationToken)

Updates asynchronously the specified subject.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidSubject](#fakturoidsubject-class) | The subject to update. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidSubject](#fakturoidsubject-class)>

Instance of **Graspea.Fakturoid.Client.Models.FakturoidSubject** class with modified entity.

## FakturoidTodosProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with todo tasks.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(DateTimeOffset? since, CancellationToken cancellationToken)](#selectasyncdatetimeoffset--since-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>> | Gets asynchronously list of all current todos. |
| [SelectAsync(int page, DateTimeOffset? since, CancellationToken cancellationToken)](#selectasyncint-page-datetimeoffset--since-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>> | Gets asynchronously paged list of current todos |
| [ToggleCompletion(int id, CancellationToken cancellationToken)](#togglecompletionint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidTodo](#fakturoidtodo-class)> | Toggles the completion status of a todo task asynchronously. |
### Methods

#### SelectAsync(DateTimeOffset? since, CancellationToken cancellationToken)

Gets asynchronously list of all current todos.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when todos are to be selected. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidTodo** instances.

#### SelectAsync(int page, DateTimeOffset? since, CancellationToken cancellationToken)

Gets asynchronously paged list of current todos

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when todos are to be selected. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidTodo** instances.

#### ToggleCompletion(int id, CancellationToken cancellationToken)

Toggles the completion status of a todo task asynchronously.

| Parameter | Type | Description |
|---|---|---|
| id | int | The ID of the todo task to toggle. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidTodo](#fakturoidtodo-class)>

The updated **Graspea.Fakturoid.Client.Models.FakturoidTodo** instance.

## FakturoidUsersProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with users.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(CancellationToken cancellationToken)](#selectasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidUser](#fakturoiduser-class)>> | Gets asynchronously list of all users of the account. |
| [SelectCurrentAsync(CancellationToken cancellationToken)](#selectcurrentasynccancellationtoken-cancellationtoken) | Task<[FakturoidUser](#fakturoiduser-class)> | Gets asynchronously the current user, across accounts. |
### Methods

#### SelectAsync(CancellationToken cancellationToken)

Gets asynchronously list of all users of the account.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidUser](#fakturoiduser-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidUser** instances.

#### SelectCurrentAsync(CancellationToken cancellationToken)

Gets asynchronously the current user, across accounts.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidUser](#fakturoiduser-class)>

The current **Graspea.Fakturoid.Client.Models.FakturoidUser**.

## FakturoidWebhooksProxy Class

Namespace: Graspea.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with webhooks.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidWebhook entity, CancellationToken cancellationToken)](#createasyncfakturoidwebhook-entity-cancellationtoken-cancellationtoken) | Task<int> | Creates asynchronously new webhook. |
| [DeleteAsync(int id, CancellationToken cancellationToken)](#deleteasyncint-id-cancellationtoken-cancellationtoken) | Task | Deletes asynchronously webhook. |
| [SelectAsync(CancellationToken cancellationToken)](#selectasynccancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>> | Gets asynchronously list of all webhooks. |
| [SelectAsync(int page, CancellationToken cancellationToken)](#selectasyncint-page-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>> | Gets asynchronously paged list of webhooks, paged by 40. |
| [SelectFailedDeliveriesAsync(Guid failedDeliveriesUuid, CancellationToken cancellationToken)](#selectfaileddeliveriesasyncguid-faileddeliveriesuuid-cancellationtoken-cancellationtoken) | Task<IEnumerable<[FakturoidWebhookFailedDelivery](#fakturoidwebhookfaileddelivery-class)>> | Gets asynchronously list of failed deliveries of a webhook. |
| [SelectSingleAsync(int id, CancellationToken cancellationToken)](#selectsingleasyncint-id-cancellationtoken-cancellationtoken) | Task<[FakturoidWebhook](#fakturoidwebhook-class)> | Gets asynchronously single webhook. |
| [UpdateAsync(FakturoidWebhook entity, CancellationToken cancellationToken)](#updateasyncfakturoidwebhook-entity-cancellationtoken-cancellationtoken) | Task<[FakturoidWebhook](#fakturoidwebhook-class)> | Updates asynchronously existing webhook. |
### Methods

#### CreateAsync(FakturoidWebhook entity, CancellationToken cancellationToken)

Creates asynchronously new webhook.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidWebhook](#fakturoidwebhook-class) | The webhook to create. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<int>

The ID of the new webhook.

#### DeleteAsync(int id, CancellationToken cancellationToken)

Deletes asynchronously webhook.

| Parameter | Type | Description |
|---|---|---|
| id | int | The webhook ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task



#### SelectAsync(CancellationToken cancellationToken)

Gets asynchronously list of all webhooks.

| Parameter | Type | Description |
|---|---|---|
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidWebhook** instances.

#### SelectAsync(int page, CancellationToken cancellationToken)

Gets asynchronously paged list of webhooks, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidWebhook** instances.

#### SelectFailedDeliveriesAsync(Guid failedDeliveriesUuid, CancellationToken cancellationToken)

Gets asynchronously list of failed deliveries of a webhook.

| Parameter | Type | Description |
|---|---|---|
| failedDeliveriesUuid | Guid | The **Graspea.Fakturoid.Client.Models.FakturoidWebhook.FailedDeliveriesUuid** of the webhook. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<IEnumerable<[FakturoidWebhookFailedDelivery](#fakturoidwebhookfaileddelivery-class)>>

List of **Graspea.Fakturoid.Client.Models.FakturoidWebhookFailedDelivery** instances.

#### SelectSingleAsync(int id, CancellationToken cancellationToken)

Gets asynchronously single webhook.

| Parameter | Type | Description |
|---|---|---|
| id | int | The webhook ID. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidWebhook](#fakturoidwebhook-class)>

The **Graspea.Fakturoid.Client.Models.FakturoidWebhook** instance.

#### UpdateAsync(FakturoidWebhook entity, CancellationToken cancellationToken)

Updates asynchronously existing webhook.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidWebhook](#fakturoidwebhook-class) | The webhook to update. Its **Graspea.Fakturoid.Client.Models.FakturoidWebhook.Id** selects the webhook. |
| cancellationToken | CancellationToken | The cancellation token. |


#### Returns

Task<[FakturoidWebhook](#fakturoidwebhook-class)>

The updated **Graspea.Fakturoid.Client.Models.FakturoidWebhook** instance.

## InvoiceStatusCondition Enum

Namespace: Graspea.Fakturoid.Client.Proxies

Query status condition for listing invoices

### Values

| Name | Summary |
|---|---|
| **Any** | Any status of invoice |
| **Open** | Invoice is issued without being paid, sent, overdue or in any other state |
| **Sent** | Invoice was sent and is not overdue |
| **Overdue** | Invoice is overdue |
| **Paid** | Invoice is paid |
| **Cancelled** | Invoice is cancelled (only for VAT-payers) |
| **Uncollectible** | Invoice can no longer be paid and is thus uncollectible |
## InvoiceTypeCondition Enum

Namespace: Graspea.Fakturoid.Client.Proxies

Query invoice type condition for listing invoices.

### Values

| Name | Summary |
|---|---|
| **Any** | Any type of invoice. |
| **Regular** | Regular invoice. |
| **Proforma** | Proforma invoice. |
| **Correction** | Correction invoice. |
| **TaxDocument** | Tax document invoice. |
| **Invoice** | Only invoices (document_type=invoice). |
