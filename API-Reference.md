# Altairis.Fakturoid.Client API documentation

## All types

|   |   |   |
|---|---|---|
| [FakturoidBlankAsNullInt32Converter Class](#fakturoidblankasnullint32converter-class) | [FakturoidContext Class](#fakturoidcontext-class) | [FakturoidCreateOnlyAttribute Class](#fakturoidcreateonlyattribute-class) |
| [FakturoidDateConverter Class](#fakturoiddateconverter-class) | [FakturoidException Class](#fakturoidexception-class) | [FakturoidExtensionMethods Class](#fakturoidextensionmethods-class) |
| [FakturoidJson Class](#fakturoidjson-class) | [FakturoidRateLimit Class](#fakturoidratelimit-class) | [FakturoidRateLimitException Class](#fakturoidratelimitexception-class) |
| [FakturoidReadOnlyAttribute Class](#fakturoidreadonlyattribute-class) | [FakturoidAccessToken Class](#fakturoidaccesstoken-class) | [FakturoidAccount Class](#fakturoidaccount-class) |
| [FakturoidAttachment Class](#fakturoidattachment-class) | [FakturoidBankAccount Class](#fakturoidbankaccount-class) | [FakturoidEetRecord Class](#fakturoideetrecord-class) |
| [FakturoidEetWarning Class](#fakturoideetwarning-class) | [FakturoidEvent Class](#fakturoidevent-class) | [FakturoidEventUser Class](#fakturoideventuser-class) |
| [FakturoidExpense Class](#fakturoidexpense-class) | [FakturoidExpensePayment Class](#fakturoidexpensepayment-class) | [FakturoidGenerator Class](#fakturoidgenerator-class) |
| [FakturoidInboxFile Class](#fakturoidinboxfile-class) | [FakturoidInventory Class](#fakturoidinventory-class) | [FakturoidInventoryItem Class](#fakturoidinventoryitem-class) |
| [FakturoidInventoryMove Class](#fakturoidinventorymove-class) | [FakturoidInventoryMoveDocument Class](#fakturoidinventorymovedocument-class) | [FakturoidInvoice Class](#fakturoidinvoice-class) |
| [FakturoidInvoiceMessage Class](#fakturoidinvoicemessage-class) | [FakturoidInvoicePaidAdvance Class](#fakturoidinvoicepaidadvance-class) | [FakturoidInvoicePayment Class](#fakturoidinvoicepayment-class) |
| [FakturoidLegacyBankDetails Class](#fakturoidlegacybankdetails-class) | [FakturoidLine Class](#fakturoidline-class) | [FakturoidNumberFormat Class](#fakturoidnumberformat-class) |
| [FakturoidRecurringGenerator Class](#fakturoidrecurringgenerator-class) | [FakturoidRelatedObject Class](#fakturoidrelatedobject-class) | [FakturoidRetailPrice Class](#fakturoidretailprice-class) |
| [FakturoidSubject Class](#fakturoidsubject-class) | [FakturoidTodo Class](#fakturoidtodo-class) | [FakturoidUser Class](#fakturoiduser-class) |
| [FakturoidUserAccount Class](#fakturoiduseraccount-class) | [FakturoidVatRateSummary Class](#fakturoidvatratesummary-class) | [FakturoidWebhook Class](#fakturoidwebhook-class) |
| [FakturoidWebhookDeliveryAttempt Class](#fakturoidwebhookdeliveryattempt-class) | [FakturoidWebhookEvents Class](#fakturoidwebhookevents-class) | [FakturoidWebhookFailedDelivery Class](#fakturoidwebhookfaileddelivery-class) |
| [FakturoidWebhookPayload Class](#fakturoidwebhookpayload-class) | [ExpenseStatusCondition Enum](#expensestatuscondition-enum) | [ExpenseTypeCondition Enum](#expensetypecondition-enum) |
| [FakturoidBankAccountsProxy Class](#fakturoidbankaccountsproxy-class) | [FakturoidEntityProxy Class](#fakturoidentityproxy-class) | [FakturoidEventsProxy Class](#fakturoideventsproxy-class) |
| [FakturoidExpensePaymentsProxy Class](#fakturoidexpensepaymentsproxy-class) | [FakturoidExpensesProxy Class](#fakturoidexpensesproxy-class) | [FakturoidGeneratorsProxy Class](#fakturoidgeneratorsproxy-class) |
| [FakturoidInboxFilesProxy Class](#fakturoidinboxfilesproxy-class) | [FakturoidInventoryItemsProxy Class](#fakturoidinventoryitemsproxy-class) | [FakturoidInventoryMovesProxy Class](#fakturoidinventorymovesproxy-class) |
| [FakturoidInvoiceMessageProxy Class](#fakturoidinvoicemessageproxy-class) | [FakturoidInvoicePaymentsProxy Class](#fakturoidinvoicepaymentsproxy-class) | [FakturoidInvoicesProxy Class](#fakturoidinvoicesproxy-class) |
| [FakturoidNumberFormatsProxy Class](#fakturoidnumberformatsproxy-class) | [FakturoidRecurringGeneratorsProxy Class](#fakturoidrecurringgeneratorsproxy-class) | [FakturoidSubjectsProxy Class](#fakturoidsubjectsproxy-class) |
| [FakturoidTodosProxy Class](#fakturoidtodosproxy-class) | [FakturoidUsersProxy Class](#fakturoidusersproxy-class) | [FakturoidWebhooksProxy Class](#fakturoidwebhooksproxy-class) |
| [InvoiceStatusCondition Enum](#invoicestatuscondition-enum) | [InvoiceTypeCondition Enum](#invoicetypecondition-enum) |   |
## FakturoidBlankAsNullInt32Converter Class

Namespace: Altairis.Fakturoid.Client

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

Namespace: Altairis.Fakturoid.Client

Class representing connection to Fakturoid API, holds authentication information etc.

### Properties

| Name | Type | Summary |
|---|---|---|
| **IsAccessTokenValid** | bool |  |
| **AccountName** | string | Gets the Fakturoid account name. |
| **ClientId** | string | Gets the Fakturoid account email address. |
| **ClientSecret** | string | Gets the Fakturoid authentication token. |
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
### Constructors

| Name | Summary |
|---|---|
| [FakturoidContext(string accountName, string clientId, string clientSecret, string userAgent, HttpClient httpClient, string refreshToken)](#fakturoidcontextstring-accountname-string-clientid-string-clientsecret-string-useragent-httpclient-httpclient-string-refreshtoken) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidContext** class. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ExchangeAuthorizationCodeAsync(string clientId, string clientSecret, string code, string redirectUri, string userAgent, HttpClient httpClient)](#exchangeauthorizationcodeasyncstring-clientid-string-clientsecret-string-code-string-redirecturi-string-useragent-httpclient-httpclient) | Task<[FakturoidAccessToken](#fakturoidaccesstoken-class)> | Exchanges the authorization code for tokens (OAuth 2 Authorization Code Flow). |
| [GetAccessTokenAsync()](#getaccesstokenasync) | ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)> | Get the access token for the Fakturoid API. If not valid, it will obtaint a new one. |
| [GetAccountInfoAsync()](#getaccountinfoasync) | Task<[FakturoidAccount](#fakturoidaccount-class)> | Gets the account information. |
| [GetAuthorizationUrl(string clientId, string redirectUri, string state)](#getauthorizationurlstring-clientid-string-redirecturi-string-state) | string | Builds the URL to which the user is sent to authorize the application (OAuth 2 Authorization Code Flow). |
| [RevokeRefreshTokenAsync()](#revokerefreshtokenasync) | Task | Revokes the refresh token of this context (Authorization Code Flow). |
### Fields

| Name | Type | Summary |
|---|---|---|
| **ACCESS_TOKEN_URL** | string | URL for obtaining access token using OAuth 2 |
| **AUTHORIZATION_URL** | string | URL of the OAuth 2 authorization endpoint (Authorization Code Flow) |
| **REVOKE_TOKEN_URL** | string | URL for revoking a refresh token |
### Constructors

#### FakturoidContext(string accountName, string clientId, string clientSecret, string userAgent, HttpClient httpClient, string refreshToken)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidContext** class.

| Parameter | Type | Description |
|---|---|---|
| accountName | string | Account name (accountName). |
| clientId | string | The client ID for OAuth 2 Client Credentials Flow. |
| clientSecret | string | The client secret for OAuth 2 Client Credentials Flow. |
| userAgent | string | The User-Agent HTTP header value. Fakturoid requires it to identify your application and a technical contact, \<c\>"YourAppName (admin@contact.com)"\</c\>; requests without it are rejected. The default is a neutral library identifier without a contact, so pass your own. |
| httpClient | HttpClient | Optional HTTP client to use for requests. <br>If not provided, a new instance will be created and shared between request for the lifetime of this context. <br>The client must be used by this context only: the constructor sets its BaseAddress and default User-Agent and Accept headers,<br>so do not share one instance between contexts or reuse a client that has already sent a request; create one per context.<br>For proper HttpClient lifetime management (.NET Core 2.1.+) use IHttpClientFactory<br>and pass created instance  [](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-9.0) |
| refreshToken | string | Optional refresh token for OAuth 2 Authorization Code Flow. If provided, the client will use this token to authenticate (authorization code flow). |


### Methods

#### ExchangeAuthorizationCodeAsync(string clientId, string clientSecret, string code, string redirectUri, string userAgent, HttpClient httpClient)

Exchanges the authorization code for tokens (OAuth 2 Authorization Code Flow).

| Parameter | Type | Description |
|---|---|---|
| clientId | string | The client ID. |
| clientSecret | string | The client secret. |
| code | string | The authorization code received on the redirect URI. |
| redirectUri | string | The redirect URI used when requesting the code. |
| userAgent | string | The User-Agent HTTP header value. Fakturoid requires it to identify your application and a technical contact, \<c\>"YourAppName (admin@contact.com)"\</c\>; requests without it are rejected. The default is a neutral library identifier without a contact, so pass your own. |
| httpClient | HttpClient | Optional HTTP client. If not provided, a temporary one is created and disposed. |


#### Returns

Task<[FakturoidAccessToken](#fakturoidaccesstoken-class)>

The tokens. Pass **Altairis.Fakturoid.Client.Models.FakturoidAccessToken.RefreshToken** to the constructor as the refresh token.

#### GetAccessTokenAsync()

Get the access token for the Fakturoid API. If not valid, it will obtaint a new one.



#### Returns

ValueTask<(string accessToken, DateTime accessTokenValidity, string accessTokenType)>

Tuple of access token and its validity

#### GetAccountInfoAsync()

Gets the account information.



#### Returns

Task<[FakturoidAccount](#fakturoidaccount-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidAccount** class containing the account information.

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

#### RevokeRefreshTokenAsync()

Revokes the refresh token of this context (Authorization Code Flow).



#### Returns

Task



## FakturoidCreateOnlyAttribute Class

Namespace: Altairis.Fakturoid.Client

Base class: Attribute

Marks a member sent on create only; update (PATCH) bodies skip it.

### Properties

| Name | Type | Summary |
|---|---|---|
| **TypeId** | Object |  |
## FakturoidDateConverter Class

Namespace: Altairis.Fakturoid.Client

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



## FakturoidException Class

Namespace: Altairis.Fakturoid.Client

Base class: Exception

The exception representing error returned by Fakturoid API.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Response** | HttpResponseMessage | Gets or sets the related HTTP response object. |
| **ResponseBody** | string | Gets the HTTP response body as string. |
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
| [FakturoidException()](#fakturoidexception) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string message)](#fakturoidexceptionstring-message) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(HttpResponseMessage response)](#fakturoidexceptionhttpresponsemessage-response) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string format, Object[] args)](#fakturoidexceptionstring-format-object-args) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string message, Exception innerException)](#fakturoidexceptionstring-message-exception-innerexception) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
| [FakturoidException(string format, Exception innerException, Object[] args)](#fakturoidexceptionstring-format-exception-innerexception-object-args) | Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [GetObjectData(SerializationInfo info, StreamingContext context)](#getobjectdataserializationinfo-info-streamingcontext-context) | void | Sets the **System.Runtime.Serialization.SerializationInfo** with information about the exception. |
### Constructors

#### FakturoidException()

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.



#### FakturoidException(string message)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| message | string | The message that describes the error. |


#### FakturoidException(HttpResponseMessage response)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| response | HttpResponseMessage | The HTTP response to get exception information from. |


#### FakturoidException(string format, Object[] args)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| format | string | The format. |
| args | Object[] | The args. |


#### FakturoidException(string message, Exception innerException)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| message | string | The error message that explains the reason for the exception. |
| innerException | Exception | The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. |


#### FakturoidException(string format, Exception innerException, Object[] args)

Initializes a new instance of the **Altairis.Fakturoid.Client.FakturoidException** class.

| Parameter | Type | Description |
|---|---|---|
| format | string | The format. |
| innerException | Exception | The inner exception. |
| args | Object[] | The args. |


### Methods

#### GetObjectData(SerializationInfo info, StreamingContext context)

Sets the **System.Runtime.Serialization.SerializationInfo** with information about the exception.

| Parameter | Type | Description |
|---|---|---|
| info | SerializationInfo | The **System.Runtime.Serialization.SerializationInfo** that holds the serialized object data about the exception being thrown. |
| context | StreamingContext | The **System.Runtime.Serialization.StreamingContext** that contains contextual information about the source or destination. |


## FakturoidExtensionMethods Class

Namespace: Altairis.Fakturoid.Client



### Methods

| Name | Returns | Summary |
|---|---|---|
| [EnsureFakturoidSuccessAsync(HttpResponseMessage r)](#ensurefakturoidsuccessasynchttpresponsemessage-r) | Task | Throws **Altairis.Fakturoid.Client.FakturoidException** (or **Altairis.Fakturoid.Client.FakturoidRateLimitException**) when the response is not successful. |
| [FakturoidJsonContent(Object value, JsonSerializerOptions options)](#fakturoidjsoncontentobject-value-jsonserializeroptions-options) | HttpContent | Creates JSON request content. A null value gives empty content. |
| [FakturoidReadAsAsync(HttpContent content)](#fakturoidreadasasynchttpcontent-content) | Task<T> | Reads and deserializes the response body using **Altairis.Fakturoid.Client.FakturoidJson.Options**. |
### Methods

#### EnsureFakturoidSuccessAsync(HttpResponseMessage r)

Throws **Altairis.Fakturoid.Client.FakturoidException** (or **Altairis.Fakturoid.Client.FakturoidRateLimitException**) when the response is not successful.



#### Returns

Task



#### FakturoidJsonContent(Object value, JsonSerializerOptions options)

Creates JSON request content. A null value gives empty content.



#### Returns

HttpContent



#### FakturoidReadAsAsync(HttpContent content)

Reads and deserializes the response body using **Altairis.Fakturoid.Client.FakturoidJson.Options**.



#### Returns

Task<T>



## FakturoidJson Class

Namespace: Altairis.Fakturoid.Client

Serializer options shared by the whole library.

## FakturoidRateLimit Class

Namespace: Altairis.Fakturoid.Client

Rate-limit state reported by the API in the X-RateLimit-Policy and X-RateLimit response headers.

### Properties

| Name | Type | Summary |
|---|---|---|
| **PolicyQuantity** | int? | Gets the maximum number of requests per window (\<c\>q\</c\> of the X-RateLimit-Policy header). |
| **PolicyInterval** | int? | Gets the length of the window in seconds (\<c\>w\</c\> of the X-RateLimit-Policy header). |
| **RemainingQuantity** | int? | Gets the number of requests left in the current window (\<c\>r\</c\> of the X-RateLimit header). |
| **RemainingInterval** | int? | Gets the number of seconds until the current window resets (\<c\>t\</c\> of the X-RateLimit header). |
## FakturoidRateLimitException Class

Namespace: Altairis.Fakturoid.Client

Base class: [FakturoidException](#fakturoidexception-class)

Thrown when the API answers 429 Too Many Requests. The quota and window come from the rate-limit headers (e.g. 400 requests per 60 s); wait **Altairis.Fakturoid.Client.FakturoidRateLimitException.RemainingInterval** seconds before retrying.

### Properties

| Name | Type | Summary |
|---|---|---|
| **RateLimit** | [FakturoidRateLimit](#fakturoidratelimit-class) | Gets the rate-limit state reported with the response. |
| **PolicyQuantity** | int? | Gets the maximum number of requests per window. |
| **PolicyInterval** | int? | Gets the length of the window in seconds. |
| **RemainingQuantity** | int? | Gets the number of requests left in the current window. |
| **RemainingInterval** | int? | Gets the number of seconds until the window resets; wait this long before retrying. |
| **Response** | HttpResponseMessage | Gets or sets the related HTTP response object. |
| **ResponseBody** | string | Gets the HTTP response body as string. |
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

Namespace: Altairis.Fakturoid.Client

Base class: Attribute

Marks a member the API returns but never accepts; it is read, never written.

### Properties

| Name | Type | Summary |
|---|---|---|
| **TypeId** | Object |  |
## FakturoidAccessToken Class

Namespace: Altairis.Fakturoid.Client.Models

Access token returned by the OAuth 2 token endpoint.

### Properties

| Name | Type | Summary |
|---|---|---|
| **AccessToken** | string | Gets or sets the access token. |
| **TokenType** | string | Gets or sets the type of the token. |
| **ExpiresIn** | int | Gets or sets the expiration time in seconds. |
| **RefreshToken** | string | Gets or sets the refresh token. Returned only by the authorization-code exchange; refresh does not rotate it. |
## FakturoidAccount Class

Namespace: Altairis.Fakturoid.Client.Models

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
## FakturoidAttachment Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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
## FakturoidEetRecord Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

EET warning (codes 1, 4, 5, 6).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Code** | int? | Warning code: 1, 4, 5 or 6. |
| **Text** | string | Warning text. |
## FakturoidEvent Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

User related to event

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | User ID |
| **FullName** | string | Full user name |
| **Avatar** | string | Avatar URL |
## FakturoidExpense Class

Namespace: Altairis.Fakturoid.Client.Models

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
| **Attachments** | List<[FakturoidAttachment](#fakturoidattachment-class)> | List of attachments.<br>Only attachments with **Altairis.Fakturoid.Client.Models.FakturoidAttachment.DataUrl** are uploaded. To add files to an existing document, assign a new list holding only the new attachments; do not append to the list read from the API. |
| **HtmlUrl** | string | Expense HTML web address. |
| **Url** | string | Expense API address. |
| **SubjectUrl** | string | Subject API address. |
| **CreatedAt** | DateTimeOffset | Date and time of expense creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last expense update. |
## FakturoidExpensePayment Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

Document related to inventory move.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Gets or sets the document ID. |
| **Type** | string | Gets or sets the type of document.<br>Values: Estimate, Expense, ExpenseGenerator, Generator, Invoice |
| **LineId** | int | Gets or sets the document line ID. |
## FakturoidInvoice Class

Namespace: Altairis.Fakturoid.Client.Models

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
| **Attachments** | List<[FakturoidAttachment](#fakturoidattachment-class)> | List of attachments.<br>Only attachments with **Altairis.Fakturoid.Client.Models.FakturoidAttachment.DataUrl** are uploaded. To add files to an existing document, assign a new list holding only the new attachments; do not append to the list read from the API. |
| **HtmlUrl** | string | Document HTML web address. |
| **PublicHtmlUrl** | string | Webinvoice web address. |
| **Url** | string | Document API address. |
| **PdfUrl** | string | PDF download address. |
| **SubjectUrl** | string | Subject API address. |
| **CreatedAt** | DateTimeOffset | Date and time of document creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last document update. |
## FakturoidInvoiceMessage Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

Legacy bank account details

### Properties

| Name | Type | Summary |
|---|---|---|
| **BankAccount** | string | Bank account number |
| **Iban** | string | IBAN |
| **SwiftBic** | string | BIC (for SWIFT payments) |
## FakturoidLine Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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
| **Period** | int? | Number of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator.PeriodType** units until the next invoice. |
| **PeriodType** | string | Unit of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator.Period**. |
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

Namespace: Altairis.Fakturoid.Client.Models

Represents an object related to the event.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Type** | string | Type of the object related to the event<br>Values: Invoice, Subject, Expense, Generator, RecurringGenerator, ExpenseGenerator, Estimate |
| **Id** | int | ID of the object related to event |
## FakturoidRetailPrice Class

Namespace: Altairis.Fakturoid.Client.Models

Retail price of an inventory item in a currency other than the account currency.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int? | Unique identifier in Fakturoid. Send it back to update or delete the price. |
| **Amount** | decimal? | Retail price per unit. Required. |
| **Currency** | string | Currency code (3 characters). Required. |
| **CreatedAt** | DateTimeOffset | Date and time of price creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last price update. |
| **Destroy** | bool? | Set to true together with **Altairis.Fakturoid.Client.Models.FakturoidRetailPrice.Id** to delete the price. |
## FakturoidSubject Class

Namespace: Altairis.Fakturoid.Client.Models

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
| **AresUpdate** | bool? | Whether to update subject data from ARES. Used to override account settings. Default: true. Deprecated in favor of setting_update_from_ares; ignored by the API when that attribute is also sent, which is always the case for a subject read from the API, so change **Altairis.Fakturoid.Client.Models.FakturoidSubject.SettingUpdateFromAres** instead |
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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

User

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **FullName** | string | User full name |
| **Email** | string | User email |
| **AvatarUrl** | string | User avatar URL |
| **DefaultAccount** | string | Default account slug (Only on the /user.json endpoint) |
| **Permission** | string | User permission for the current account |
| **AllowedScope** | List<string> | List of allowed scopes. Values: reports, expenses, invoices |
| **Accounts** | List<[FakturoidUserAccount](#fakturoiduseraccount-class)> | List of accounts the user has access to (Only on the /user.json endpoint) |
## FakturoidUserAccount Class

Namespace: Altairis.Fakturoid.Client.Models

User account information.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Slug** | string | Account URL slug.<br>Goes to https://app.fakturoid.cz/api/v3/accounts/{slug}/… |
| **Logo** | string | Account logo URL. |
| **Name** | string | Account name. |
| **RegistrationNo** | string | Account registration number. |
| **Permission** | string | Current user account permission. |
| **AllowedScope** | string[] | List of allowed scopes for current user.<br>Values: reports, expenses, invoices |
## FakturoidVatRateSummary Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

Webhook

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid |
| **WebhookUrl** | string | URL of webhook endpoint |
| **AuthHeader** | string | Value sent as the Authorization header of every delivery |
| **Active** | bool? | Send webhook? |
| **Events** | List<string> | List of events when webhook is fired. Event names, see **Altairis.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **Url** | string | Webhook API address |
| **FailedDeliveriesUuid** | Guid? | Identifier for the failed-deliveries endpoint |
| **CreatedAt** | DateTimeOffset | Date and time of webhook creation |
| **UpdatedAt** | DateTimeOffset | Date and time of last webhook update |
## FakturoidWebhookDeliveryAttempt Class

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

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

Namespace: Altairis.Fakturoid.Client.Models

Webhook delivery that failed.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Id** | int | Unique identifier in Fakturoid. |
| **EventName** | string | Name of the event, see **Altairis.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **IdempotencyKey** | string | Idempotency key of the delivery. |
| **Url** | string | URL the delivery was sent to. |
| **Body** | [FakturoidWebhookPayload](#fakturoidwebhookpayload-class) | Payload of the delivery. |
| **CreatedAt** | DateTimeOffset | Date and time of creation. |
| **UpdatedAt** | DateTimeOffset | Date and time of last update. |
| **Deliveries** | List<[FakturoidWebhookDeliveryAttempt](#fakturoidwebhookdeliveryattempt-class)> | Delivery attempts. |
## FakturoidWebhookPayload Class

Namespace: Altairis.Fakturoid.Client.Models

Body of a webhook delivery.

### Remarks

Deliveries carry an Idempotency-Key header; deduplicate by it. Verify the Authorization header equals the webhook's **Altairis.Fakturoid.Client.Models.FakturoidWebhook.AuthHeader**.

### Properties

| Name | Type | Summary |
|---|---|---|
| **WebhookId** | int | Identifier of the webhook that was fired. |
| **EventName** | string | Name of the event, see **Altairis.Fakturoid.Client.Models.FakturoidWebhookEvents**. |
| **CreatedAt** | DateTimeOffset | Date and time of the event. |
| **Body** | JsonElement | Event payload: resource objects keyed by name (invoice, expense, subject, payment, inbox_files {count}, ...). |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [GetBodyObject(string key)](#getbodyobjectstring-key) | T | Deserializes one resource object from **Altairis.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**, e.g. \<c\>GetBodyObject<FakturoidInvoice>("invoice")\</c\>. |
| [Parse(string json)](#parsestring-json) | [FakturoidWebhookPayload](#fakturoidwebhookpayload-class) | Parses the JSON body of a webhook delivery. |
### Methods

#### GetBodyObject(string key)

Deserializes one resource object from **Altairis.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**, e.g. <c>GetBodyObject&lt;FakturoidInvoice&gt;("invoice")</c>.

| Parameter | Type | Description |
|---|---|---|
| key | string | The name of the member of **Altairis.Fakturoid.Client.Models.FakturoidWebhookPayload.Body**. |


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

The parsed **Altairis.Fakturoid.Client.Models.FakturoidWebhookPayload**.

## ExpenseStatusCondition Enum

Namespace: Altairis.Fakturoid.Client.Proxies

Query status condition for listing expenses

### Values

| Name | Summary |
|---|---|
| **Any** | Any status of expense |
| **Open** | Expense is open |
| **Overdue** | Expense is overdue |
| **Paid** | Expense is paid |
## ExpenseTypeCondition Enum

Namespace: Altairis.Fakturoid.Client.Proxies

Query document type condition for listing expenses

### Values

| Name | Summary |
|---|---|
| **Any** | Any type of expense document |
| **Invoice** | Invoice |
| **Bill** | Bill (receipt) |
| **Other** | Other document |
## FakturoidBankAccountsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class form working with bank accounts

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync()](#selectasync) | Task<IEnumerable<[FakturoidBankAccount](#fakturoidbankaccount-class)>> | Gets asynchronously list of all bank accounts. |
### Methods

#### SelectAsync()

Gets asynchronously list of all bank accounts.



#### Returns

Task<IEnumerable<[FakturoidBankAccount](#fakturoidbankaccount-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidBankAccount** instances.

## FakturoidEntityProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Proxy class for working with any Fakturoid entity

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
## FakturoidEventsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with events

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(DateTimeOffset? since, int? subjectId)](#selectasyncdatetimeoffset--since-int--subjectid) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of all current events. |
| [SelectAsync(int page, DateTimeOffset? since, int? subjectId)](#selectasyncint-page-datetimeoffset--since-int--subjectid) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of current events, paged by 40. |
| [SelectPaidAsync(DateTimeOffset? since, int? subjectId)](#selectpaidasyncdatetimeoffset--since-int--subjectid) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of all current events about paid invoices. |
| [SelectPaidAsync(int page, DateTimeOffset? since, int? subjectId)](#selectpaidasyncint-page-datetimeoffset--since-int--subjectid) | Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>> | Gets asynchronously list of current events about paid invoices, paged by 40. |
### Methods

#### SelectAsync(DateTimeOffset? since, int? subjectId)

Gets asynchronously list of all current events.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectAsync(int page, DateTimeOffset? since, int? subjectId)

Gets asynchronously list of current events, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectPaidAsync(DateTimeOffset? since, int? subjectId)

Gets asynchronously list of all current events about paid invoices.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidEvent** instances.

#### SelectPaidAsync(int page, DateTimeOffset? since, int? subjectId)

Gets asynchronously list of current events about paid invoices, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when events are to be selected. |
| subjectId | int? | The ID of the subject to filter events by. |


#### Returns

Task<IEnumerable<[FakturoidEvent](#fakturoidevent-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidEvent** instances.

## FakturoidExpensePaymentsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with expense payments.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int expenseId, FakturoidExpensePayment payment)](#createasyncint-expenseid-fakturoidexpensepayment-payment) | Task<int> | Creates asynchronously a payment of the expense. |
| [DeleteAsync(int expenseId, int paymentId)](#deleteasyncint-expenseid-int-paymentid) | Task | Deletes asynchronously a payment of the expense. |
### Methods

#### CreateAsync(int expenseId, FakturoidExpensePayment payment)

Creates asynchronously a payment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| payment | [FakturoidExpensePayment](#fakturoidexpensepayment-class) | The new payment. If omitted, Fakturoid applies its defaults (the remaining amount to pay). |


#### Returns

Task<int>

ID of newly created payment.

#### DeleteAsync(int expenseId, int paymentId)

Deletes asynchronously a payment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| paymentId | int | The payment id. |


#### Returns

Task



## FakturoidExpensesProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with expenses.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidExpense entity)](#createasyncfakturoidexpense-entity) | Task<int> | Creates asynchronously the specified new expense. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously the expense with specified id. |
| [DownloadAttachmentAsync(int expenseId, int attachmentId)](#downloadattachmentasyncint-expenseid-int-attachmentid) | Task<byte[]> | Downloads asynchronously an attachment of the expense. |
| [LockAsync(int id)](#lockasyncint-id) | Task | Locks asynchronously the expense. |
| [SearchAsync(string query, IEnumerable<string> tags)](#searchasyncstring-query-ienumerablestring-tags) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Searches asynchronously all expenses by query and/or tags. |
| [SearchAsync(int page, string query, IEnumerable<string> tags)](#searchasyncint-page-string-query-ienumerablestring-tags) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Searches asynchronously expenses by query and/or tags with pagination. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-string-variablesymbol-expensestatuscondition-status-expensetypecondition-documenttype) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Gets asynchronously list of all expenses. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-string-variablesymbol-expensestatuscondition-status-expensetypecondition-documenttype) | Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>> | Gets asynchronously paged list of expenses. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidExpense](#fakturoidexpense-class)> | Selects asynchronously single expense with specified ID. |
| [UnlockAsync(int id)](#unlockasyncint-id) | Task | Unlocks asynchronously the expense. |
| [UpdateAsync(FakturoidExpense entity)](#updateasyncfakturoidexpense-entity) | Task<[FakturoidExpense](#fakturoidexpense-class)> | Updates asynchronously the specified expense. |
### Methods

#### CreateAsync(FakturoidExpense entity)

Creates asynchronously the specified new expense.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidExpense](#fakturoidexpense-class) | The new expense. |


#### Returns

Task<int>

ID of newly created expense.

#### DeleteAsync(int id)

Deletes asynchronously the expense with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |


#### Returns

Task



#### DownloadAttachmentAsync(int expenseId, int attachmentId)

Downloads asynchronously an attachment of the expense.

| Parameter | Type | Description |
|---|---|---|
| expenseId | int | The expense id. |
| attachmentId | int | The attachment id. |


#### Returns

Task<byte[]>

The file as a byte array, or <c>null</c> if the API answers with no content.

#### LockAsync(int id)

Locks asynchronously the expense.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |


#### Returns

Task



#### SearchAsync(string query, IEnumerable\<string\> tags)

Searches asynchronously all expenses by query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |
| tags | IEnumerable<string> | List only expenses having these tags. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

Collection of search results.

#### SearchAsync(int page, string query, IEnumerable\<string\> tags)

Searches asynchronously expenses by query and/or tags with pagination.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| query | string | Search string. |
| tags | IEnumerable<string> | List only expenses having these tags. |


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

Collection of search results.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType)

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


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidExpense** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, string variableSymbol, ExpenseStatusCondition status, ExpenseTypeCondition documentType)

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


#### Returns

Task<IEnumerable<[FakturoidExpense](#fakturoidexpense-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidExpense** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single expense with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |


#### Returns

Task<[FakturoidExpense](#fakturoidexpense-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidExpense** class.

#### UnlockAsync(int id)

Unlocks asynchronously the expense.

| Parameter | Type | Description |
|---|---|---|
| id | int | The expense id. |


#### Returns

Task



#### UpdateAsync(FakturoidExpense entity)

Updates asynchronously the specified expense.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidExpense](#fakturoidexpense-class) | The expense to update. |


#### Returns

Task<[FakturoidExpense](#fakturoidexpense-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidExpense** class with modified entity.

## FakturoidGeneratorsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with invoice generators (templates).

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidGenerator entity)](#createasyncfakturoidgenerator-entity) | Task<int> | Creates asynchronously the specified new generator template. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously the generator template with specified id. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)](#selectasyncdatetimeoffset--since-datetimeoffset--updatedsince-int--subjectid) | Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>> | Gets asynchronously list of all generator templates. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--updatedsince-int--subjectid) | Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>> | Gets asynchronously paged list of generator templates. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidGenerator](#fakturoidgenerator-class)> | Selects asynchronously single generator template with specified ID. |
| [UpdateAsync(FakturoidGenerator entity)](#updateasyncfakturoidgenerator-entity) | Task<[FakturoidGenerator](#fakturoidgenerator-class)> | Updates asynchronously the specified generator template. Only the members that are not null are sent. |
### Methods

#### CreateAsync(FakturoidGenerator entity)

Creates asynchronously the specified new generator template.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidGenerator](#fakturoidgenerator-class) | The new generator template. |


#### Returns

Task<int>

ID of newly created generator template.

#### DeleteAsync(int id)

Deletes asynchronously the generator template with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The generator template id. |


#### Returns

Task

A task that completes when the deletion is done.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)

Gets asynchronously list of all generator templates.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |


#### Returns

Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidGenerator** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)

Gets asynchronously paged list of generator templates.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |


#### Returns

Task<IEnumerable<[FakturoidGenerator](#fakturoidgenerator-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidGenerator** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single generator template with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The generator template id. |


#### Returns

Task<[FakturoidGenerator](#fakturoidgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidGenerator** class.

#### UpdateAsync(FakturoidGenerator entity)

Updates asynchronously the specified generator template. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidGenerator](#fakturoidgenerator-class) | The generator template to update; its \<c\>Id\</c\> selects the record. |


#### Returns

Task<[FakturoidGenerator](#fakturoidgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidGenerator** class with modified entity.

## FakturoidInboxFilesProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inbox files.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidInboxFile file)](#createasyncfakturoidinboxfile-file) | Task<int> | Creates asynchronously the specified new inbox file. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously the inbox file with specified id. |
| [DownloadAsync(int id)](#downloadasyncint-id) | Task<byte[]> | Downloads asynchronously the inbox file. |
| [SelectAsync()](#selectasync) | Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>> | Gets asynchronously list of all inbox files. |
| [SelectAsync(int page)](#selectasyncint-page) | Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>> | Gets asynchronously paged list of inbox files. |
| [SendToOcrAsync(int id)](#sendtoocrasyncint-id) | Task | Sends asynchronously the inbox file to OCR. |
### Methods

#### CreateAsync(FakturoidInboxFile file)

Creates asynchronously the specified new inbox file.

| Parameter | Type | Description |
|---|---|---|
| file | [FakturoidInboxFile](#fakturoidinboxfile-class) | The new inbox file. **Altairis.Fakturoid.Client.Models.FakturoidInboxFile.Attachment** is required. |


#### Returns

Task<int>

ID of newly created inbox file.

#### DeleteAsync(int id)

Deletes asynchronously the inbox file with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |


#### Returns

Task



#### DownloadAsync(int id)

Downloads asynchronously the inbox file.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |


#### Returns

Task<byte[]>

The file as a byte array, or <c>null</c> if the API answers with no content.

#### SelectAsync()

Gets asynchronously list of all inbox files.



#### Returns

Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInboxFile** instances.

#### SelectAsync(int page)

Gets asynchronously paged list of inbox files.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |


#### Returns

Task<IEnumerable<[FakturoidInboxFile](#fakturoidinboxfile-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInboxFile** instances.

#### SendToOcrAsync(int id)

Sends asynchronously the inbox file to OCR.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inbox file id. |


#### Returns

Task



## FakturoidInventoryItemsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inventory items.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ArchiveAsync(int id)](#archiveasyncint-id) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Archives asynchronously the inventory item. |
| [CreateAsync(FakturoidInventoryItem entity)](#createasyncfakturoidinventoryitem-entity) | Task<int> | Creates asynchronously the specified new inventory item. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously the inventory item with specified id. |
| [SearchAsync(string query)](#searchasyncstring-query) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Searches asynchronously all inventory items. |
| [SearchAsync(int page, string query)](#searchasyncint-page-string-query) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Searches asynchronously all inventory items with pagination. |
| [SelectArchivedAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)](#selectarchivedasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously list of all archived inventory items. |
| [SelectArchivedAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)](#selectarchivedasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously paged list of archived inventory items. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously list of all inventory items. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-string-articlenumber-string-sku) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously paged list of inventory items. |
| [SelectLowQuantityAsync()](#selectlowquantityasync) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously all inventory items whose quantity is below the minimum quantity. |
| [SelectLowQuantityAsync(int page)](#selectlowquantityasyncint-page) | Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>> | Gets asynchronously one page of inventory items whose quantity is below the minimum quantity. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Selects asynchronously single inventory item with specified ID. |
| [UnarchiveAsync(int id)](#unarchiveasyncint-id) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Unarchives asynchronously the inventory item. |
| [UpdateAsync(FakturoidInventoryItem entity)](#updateasyncfakturoidinventoryitem-entity) | Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)> | Updates asynchronously the specified inventory item. Only the members that are not null are sent. |
### Methods

#### ArchiveAsync(int id)

Archives asynchronously the inventory item.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

#### CreateAsync(FakturoidInventoryItem entity)

Creates asynchronously the specified new inventory item.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInventoryItem](#fakturoidinventoryitem-class) | The new inventory item. |


#### Returns

Task<int>

ID of newly created inventory item.

#### DeleteAsync(int id)

Deletes asynchronously the inventory item with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |


#### Returns

Task

A task that completes when the deletion is done.

#### SearchAsync(string query)

Searches asynchronously all inventory items.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

Collection of search results.

#### SearchAsync(int page, string query)

Searches asynchronously all inventory items with pagination.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| query | string | Search string. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

Collection of search results.

#### SelectArchivedAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)

Gets asynchronously list of all archived inventory items.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectArchivedAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)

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


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)

Gets asynchronously list of all inventory items.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only items created since certain date. |
| until | DateTimeOffset? | List only items created until certain date. |
| updatedSince | DateTimeOffset? | List only items updated since certain date. |
| updatedUntil | DateTimeOffset? | List only items updated until certain date. |
| articleNumber | string | List only items with this article number. |
| sku | string | List only items with this SKU. |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, string articleNumber, string sku)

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


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectLowQuantityAsync()

Gets asynchronously all inventory items whose quantity is below the minimum quantity.



#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectLowQuantityAsync(int page)

Gets asynchronously one page of inventory items whose quantity is below the minimum quantity.

| Parameter | Type | Description |
|---|---|---|
| page | int | Page number (1-based). |


#### Returns

Task<IEnumerable<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single inventory item with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** class.

#### UnarchiveAsync(int id)

Unarchives asynchronously the inventory item.

| Parameter | Type | Description |
|---|---|---|
| id | int | The inventory item id. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

#### UpdateAsync(FakturoidInventoryItem entity)

Updates asynchronously the specified inventory item. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInventoryItem](#fakturoidinventoryitem-class) | The inventory item to update; its \<c\>Id\</c\> selects the record. |


#### Returns

Task<[FakturoidInventoryItem](#fakturoidinventoryitem-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryItem** class with modified entity.

## FakturoidInventoryMovesProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with inventory moves.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int inventoryItemId, FakturoidInventoryMove move)](#createasyncint-inventoryitemid-fakturoidinventorymove-move) | Task<int> | Creates asynchronously the specified new inventory move. |
| [DeleteAsync(int inventoryItemId, int id)](#deleteasyncint-inventoryitemid-int-id) | Task | Deletes asynchronously the inventory move. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--inventoryitemid) | Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>> | Gets asynchronously list of all inventory moves. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--inventoryitemid) | Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>> | Gets asynchronously paged list of inventory moves. |
| [SelectSingleAsync(int inventoryItemId, int id)](#selectsingleasyncint-inventoryitemid-int-id) | Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)> | Selects asynchronously single inventory move. |
| [UpdateAsync(int inventoryItemId, FakturoidInventoryMove move)](#updateasyncint-inventoryitemid-fakturoidinventorymove-move) | Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)> | Updates asynchronously the specified inventory move. The direction of an existing move cannot be changed. |
### Methods

#### CreateAsync(int inventoryItemId, FakturoidInventoryMove move)

Creates asynchronously the specified new inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| move | [FakturoidInventoryMove](#fakturoidinventorymove-class) | The new inventory move. |


#### Returns

Task<int>

ID of newly created inventory move.

#### DeleteAsync(int inventoryItemId, int id)

Deletes asynchronously the inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| id | int | The inventory move id. |


#### Returns

Task

A task that completes when the deletion is done.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId)

Gets asynchronously list of all inventory moves.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only moves created since certain date. |
| until | DateTimeOffset? | List only moves created until certain date. |
| updatedSince | DateTimeOffset? | List only moves updated since certain date. |
| updatedUntil | DateTimeOffset? | List only moves updated until certain date. |
| inventoryItemId | int? | List only moves of the inventory item with this ID. |


#### Returns

Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryMove** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? inventoryItemId)

Gets asynchronously paged list of inventory moves.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only moves created since certain date. |
| until | DateTimeOffset? | List only moves created until certain date. |
| updatedSince | DateTimeOffset? | List only moves updated since certain date. |
| updatedUntil | DateTimeOffset? | List only moves updated until certain date. |
| inventoryItemId | int? | List only moves of the inventory item with this ID. |


#### Returns

Task<IEnumerable<[FakturoidInventoryMove](#fakturoidinventorymove-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidInventoryMove** instances.

#### SelectSingleAsync(int inventoryItemId, int id)

Selects asynchronously single inventory move.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| id | int | The inventory move id. |


#### Returns

Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryMove** class.

#### UpdateAsync(int inventoryItemId, FakturoidInventoryMove move)

Updates asynchronously the specified inventory move. The direction of an existing move cannot be changed.

| Parameter | Type | Description |
|---|---|---|
| inventoryItemId | int | The inventory item id. |
| move | [FakturoidInventoryMove](#fakturoidinventorymove-class) | The inventory move to update; its \<c\>Id\</c\> selects the record. |


#### Returns

Task<[FakturoidInventoryMove](#fakturoidinventorymove-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInventoryMove** class with modified entity.

## FakturoidInvoiceMessageProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for sending messages related to invoices

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SendAsync(int invoiceId, FakturoidInvoiceMessage message)](#sendasyncint-invoiceid-fakturoidinvoicemessage-message) | Task | Sends message to the invoice's subject |
### Methods

#### SendAsync(int invoiceId, FakturoidInvoiceMessage message)

Sends message to the invoice's subject

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| message | [FakturoidInvoiceMessage](#fakturoidinvoicemessage-class) | Optional message,  [](https://www.fakturoid.cz/api/v3/invoice-messages) |


#### Returns

Task

A task that represents the asynchronous operation.

## FakturoidInvoicePaymentsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for invoice payments

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(int invoiceId, FakturoidInvoicePayment payment)](#createasyncint-invoiceid-fakturoidinvoicepayment-payment) | Task<int> | Create payment for the invoice |
| [CreateTaxDocumentAsync(int invoiceId, int paymentId)](#createtaxdocumentasyncint-invoiceid-int-paymentid) | Task<[FakturoidInvoicePayment](#fakturoidinvoicepayment-class)> | Issues a tax document for a payment on a proforma; returns the payment with tax_document_id. Also used for EET partial payments. |
| [DeleteAsync(int invoiceId, int paymentId)](#deleteasyncint-invoiceid-int-paymentid) | Task | Delete payment for the invoice |
### Methods

#### CreateAsync(int invoiceId, FakturoidInvoicePayment payment)

Create payment for the invoice

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| payment | [FakturoidInvoicePayment](#fakturoidinvoicepayment-class) | [](https://www.fakturoid.cz/api/v3/invoice-payments) |


#### Returns

Task<int>

ID of newly created payment.

#### CreateTaxDocumentAsync(int invoiceId, int paymentId)

Issues a tax document for a payment on a proforma; returns the payment with tax_document_id. Also used for EET partial payments.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| paymentId | int | Identification of the payment |


#### Returns

Task<[FakturoidInvoicePayment](#fakturoidinvoicepayment-class)>

The payment, with its tax document ID.

#### DeleteAsync(int invoiceId, int paymentId)

Delete payment for the invoice

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | Identification of the invoice |
| paymentId | int | Identification of the payment |


#### Returns

Task

A task that represents the asynchronous operation.

## FakturoidInvoicesProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with invoices.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [Cancel(int invoiceId)](#cancelint-invoiceid) | Task | Cancels the specified invoice asynchronously. |
| [CreateAsync(FakturoidInvoice entity)](#createasyncfakturoidinvoice-entity) | Task<int> | Creates asynchronously the specified new invoice. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously invoice with specified id. |
| [DownloadAttachment(int invoiceId, int attachmentId)](#downloadattachmentint-invoiceid-int-attachmentid) | Task<byte[]> | Downloads the attachment for the specified invoice asynchronously. |
| [DownloadPdfAsync(int id)](#downloadpdfasyncint-id) | Task<byte[]> | Downloads the PDF representation of the specified invoice asynchronously. |
| [LockAsync(int invoiceId)](#lockasyncint-invoiceid) | Task | Locks the specified invoice asynchronously. |
| [MarkAsSent(int invoiceId)](#markassentint-invoiceid) | Task | Marks the specified invoice as sent asynchronously. |
| [MarkAsUncollectibleAsync(int invoiceId)](#markasuncollectibleasyncint-invoiceid) | Task | Marks the specified invoice as uncollectible asynchronously. |
| [SearchAsync(string query, IEnumerable<string> tags)](#searchasyncstring-query-ienumerablestring-tags) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Searches asynchronously for invoices based on the specified query and/or tags. |
| [SearchAsync(int page, string query, IEnumerable<string> tags)](#searchasyncint-page-string-query-ienumerablestring-tags) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Searches asynchronously for invoices based on the specified query and/or tags. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType)](#selectasyncdatetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-invoicestatuscondition-status-invoicetypecondition-documenttype) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Selects asynchronously a list of invoices based on the specified conditions. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--until-datetimeoffset--updatedsince-datetimeoffset--updateduntil-int--subjectid-string-customid-string-number-invoicestatuscondition-status-invoicetypecondition-documenttype) | Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>> | Selects asynchronously a paged list of invoices based on the specified conditions. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidInvoice](#fakturoidinvoice-class)> | Selects asynchronously single invoice with specified ID. |
| [UndoCancelAsync(int invoiceId)](#undocancelasyncint-invoiceid) | Task | Reverts the cancellation of the specified invoice asynchronously. |
| [UndoUncollectibleAsync(int invoiceId)](#undouncollectibleasyncint-invoiceid) | Task | Reverts the uncollectible status of the specified invoice asynchronously. |
| [UnlockAsync(int invoiceId)](#unlockasyncint-invoiceid) | Task | Unlocks the specified invoice asynchronously. |
| [UpdateAsync(FakturoidInvoice entity)](#updateasyncfakturoidinvoice-entity) | Task<[FakturoidInvoice](#fakturoidinvoice-class)> | Updates asynchronously the specified invoice. |
### Methods

#### Cancel(int invoiceId)

Cancels the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to cancel. |


#### Returns

Task



#### CreateAsync(FakturoidInvoice entity)

Creates asynchronously the specified new invoice.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInvoice](#fakturoidinvoice-class) | The new invoice. |


#### Returns

Task<int>

ID of newly created invoice.

#### DeleteAsync(int id)

Deletes asynchronously invoice with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The contact id. |


#### Returns

Task



#### DownloadAttachment(int invoiceId, int attachmentId)

Downloads the attachment for the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice. |
| attachmentId | int | The ID of the attachment. |


#### Returns

Task<byte[]>

A task that represents the asynchronous operation. The task result contains the file bytes, or null when the file cannot be downloaded (204 No Content).

#### DownloadPdfAsync(int id)

Downloads the PDF representation of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| id | int | The ID of the invoice to download. |


#### Returns

Task<byte[]>

A task that represents the asynchronous operation. The task result contains the PDF file as a byte array or <c>null</c>, if file is not ready yet. If file is not ready, try again in a second or two.

#### LockAsync(int invoiceId)

Locks the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to lock. |


#### Returns

Task



#### MarkAsSent(int invoiceId)

Marks the specified invoice as sent asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to mark as sent. |


#### Returns

Task



#### MarkAsUncollectibleAsync(int invoiceId)

Marks the specified invoice as uncollectible asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to mark as uncollectible. |


#### Returns

Task



#### SearchAsync(string query, IEnumerable\<string\> tags)

Searches asynchronously for invoices based on the specified query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| query | string | The search query string. |
| tags | IEnumerable<string> | Tags the invoices must have. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** instances that match the search.

#### SearchAsync(int page, string query, IEnumerable\<string\> tags)

Searches asynchronously for invoices based on the specified query and/or tags.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| query | string | The search query string. |
| tags | IEnumerable<string> | Tags the invoices must have. |


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** instances that match the search.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType)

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


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? until, DateTimeOffset? updatedSince, DateTimeOffset? updatedUntil, int? subjectId, string customId, string number, InvoiceStatusCondition status, InvoiceTypeCondition documentType)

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


#### Returns

Task<IEnumerable<[FakturoidInvoice](#fakturoidinvoice-class)>>

A task that represents the asynchronous operation. The task result contains a list of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single invoice with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The invoice id. |


#### Returns

Task<[FakturoidInvoice](#fakturoidinvoice-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** class.

#### UndoCancelAsync(int invoiceId)

Reverts the cancellation of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to undo cancellation. |


#### Returns

Task



#### UndoUncollectibleAsync(int invoiceId)

Reverts the uncollectible status of the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to undo uncollectible status. |


#### Returns

Task



#### UnlockAsync(int invoiceId)

Unlocks the specified invoice asynchronously.

| Parameter | Type | Description |
|---|---|---|
| invoiceId | int | The ID of the invoice to unlock. |


#### Returns

Task



#### UpdateAsync(FakturoidInvoice entity)

Updates asynchronously the specified invoice.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidInvoice](#fakturoidinvoice-class) | The invoice to update. |


#### Returns

Task<[FakturoidInvoice](#fakturoidinvoice-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidInvoice** class with modified entity.

## FakturoidNumberFormatsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with number formats

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync()](#selectasync) | Task<IEnumerable<[FakturoidNumberFormat](#fakturoidnumberformat-class)>> | Gets asynchronously list of all number formats. |
### Methods

#### SelectAsync()

Gets asynchronously list of all number formats.



#### Returns

Task<IEnumerable<[FakturoidNumberFormat](#fakturoidnumberformat-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidNumberFormat** instances.

## FakturoidRecurringGeneratorsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with recurring invoice generators.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [ActivateAsync(int id, DateTime? nextOccurrenceOn)](#activateasyncint-id-datetime--nextoccurrenceon) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Activates asynchronously the paused recurring generator. |
| [CreateAsync(FakturoidRecurringGenerator entity)](#createasyncfakturoidrecurringgenerator-entity) | Task<int> | Creates asynchronously the specified new recurring generator. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously the recurring generator with specified id. |
| [PauseAsync(int id)](#pauseasyncint-id) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Pauses asynchronously the recurring generator. Pausing an already paused or finished generator results in HTTP 422. |
| [SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)](#selectasyncdatetimeoffset--since-datetimeoffset--updatedsince-int--subjectid) | Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>> | Gets asynchronously list of all recurring generators. |
| [SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)](#selectasyncint-page-datetimeoffset--since-datetimeoffset--updatedsince-int--subjectid) | Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>> | Gets asynchronously paged list of recurring generators. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Selects asynchronously single recurring generator with specified ID. |
| [UpdateAsync(FakturoidRecurringGenerator entity)](#updateasyncfakturoidrecurringgenerator-entity) | Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)> | Updates asynchronously the specified recurring generator. Only the members that are not null are sent. |
### Methods

#### ActivateAsync(int id, DateTime? nextOccurrenceOn)

Activates asynchronously the paused recurring generator.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |
| nextOccurrenceOn | DateTime? | Date of the next invoice. When null, the generator chooses it. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

#### CreateAsync(FakturoidRecurringGenerator entity)

Creates asynchronously the specified new recurring generator.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class) | The new recurring generator. |


#### Returns

Task<int>

ID of newly created recurring generator.

#### DeleteAsync(int id)

Deletes asynchronously the recurring generator with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |


#### Returns

Task

A task that completes when the deletion is done.

#### PauseAsync(int id)

Pauses asynchronously the recurring generator. Pausing an already paused or finished generator results in HTTP 422.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

#### SelectAsync(DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)

Gets asynchronously list of all recurring generators.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |


#### Returns

Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** instances.

#### SelectAsync(int page, DateTimeOffset? since, DateTimeOffset? updatedSince, int? subjectId)

Gets asynchronously paged list of recurring generators.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number (1-based). |
| since | DateTimeOffset? | List only records created since certain date. |
| updatedSince | DateTimeOffset? | List only records updated since certain date. |
| subjectId | int? | List only records of the subject with this ID. |


#### Returns

Task<IEnumerable<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single recurring generator with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The recurring generator id. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** class.

#### UpdateAsync(FakturoidRecurringGenerator entity)

Updates asynchronously the specified recurring generator. Only the members that are not null are sent.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class) | The recurring generator to update; its \<c\>Id\</c\> selects the record. |


#### Returns

Task<[FakturoidRecurringGenerator](#fakturoidrecurringgenerator-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidRecurringGenerator** class with modified entity.

## FakturoidSubjectsProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with subjects/contacts.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidSubject entity)](#createasyncfakturoidsubject-entity) | Task<int> | Creates asynchronously the specified new subject. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously with specified id. |
| [SearchAsync(string query)](#searchasyncstring-query) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note. |
| [SearchAsync(int page, string query)](#searchasyncint-page-string-query) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note with pagination. |
| [SelectAsync(DateTime? createdSince, DateTimeOffset? updatedSince, string customId)](#selectasyncdatetime--createdsince-datetimeoffset--updatedsince-string-customid) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Gets asynchronously list of all subjects. |
| [SelectAsync(int page, DateTime? createdSince, DateTimeOffset? updatedSince, string customId)](#selectasyncint-page-datetime--createdsince-datetimeoffset--updatedsince-string-customid) | Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>> | Gets asynchronously paged list of subjects |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidSubject](#fakturoidsubject-class)> | Selects asynchronously single subject with specified ID. |
| [UpdateAsync(FakturoidSubject entity)](#updateasyncfakturoidsubject-entity) | Task<[FakturoidSubject](#fakturoidsubject-class)> | Updates asynchronously the specified subject. |
### Methods

#### CreateAsync(FakturoidSubject entity)

Creates asynchronously the specified new subject.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidSubject](#fakturoidsubject-class) | The new subject. |


#### Returns

Task<int>

ID of newly created subject.

#### DeleteAsync(int id)

Deletes asynchronously with specified id.

| Parameter | Type | Description |
|---|---|---|
| id | int | The contact id. |


#### Returns

Task



#### SearchAsync(string query)

Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note.

| Parameter | Type | Description |
|---|---|---|
| query | string | Search string. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

Collection of search results.

#### SearchAsync(int page, string query)

Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note with pagination.

| Parameter | Type | Description |
|---|---|---|
| query | int | Search string. |
| page | string | The page number. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

Collection of search results.

#### SelectAsync(DateTime? createdSince, DateTimeOffset? updatedSince, string customId)

Gets asynchronously list of all subjects.

| Parameter | Type | Description |
|---|---|---|
| customId | DateTime? | The custom identifier used for filtering. |
| createdSince | DateTimeOffset? | List only subjects created since certain date. |
| updatedSince | string | List only subjects updated since certain date. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidSubject** instances.

#### SelectAsync(int page, DateTime? createdSince, DateTimeOffset? updatedSince, string customId)

Gets asynchronously paged list of subjects

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| createdSince | DateTime? | List only subjects created since certain date. |
| updatedSince | DateTimeOffset? | List only subjects updated since certain date. |
| customId | string | The custom identifier used for filtering. |


#### Returns

Task<IEnumerable<[FakturoidSubject](#fakturoidsubject-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidSubject** instances.

#### SelectSingleAsync(int id)

Selects asynchronously single subject with specified ID.

| Parameter | Type | Description |
|---|---|---|
| id | int | The subject id. |


#### Returns

Task<[FakturoidSubject](#fakturoidsubject-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidSubject** class.

#### UpdateAsync(FakturoidSubject entity)

Updates asynchronously the specified subject.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidSubject](#fakturoidsubject-class) | The subject to update. |


#### Returns

Task<[FakturoidSubject](#fakturoidsubject-class)>

Instance of **Altairis.Fakturoid.Client.Models.FakturoidSubject** class with modified entity.

## FakturoidTodosProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with todo tasks.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync(DateTimeOffset? since)](#selectasyncdatetimeoffset--since) | Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>> | Gets asynchronously list of all current todos. |
| [SelectAsync(int page, DateTimeOffset? since)](#selectasyncint-page-datetimeoffset--since) | Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>> | Gets asynchronously paged list of current todos |
| [ToggleCompletion(int id)](#togglecompletionint-id) | Task<[FakturoidTodo](#fakturoidtodo-class)> | Toggles the completion status of a todo task asynchronously. |
### Methods

#### SelectAsync(DateTimeOffset? since)

Gets asynchronously list of all current todos.

| Parameter | Type | Description |
|---|---|---|
| since | DateTimeOffset? | The date since when todos are to be selected. |


#### Returns

Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidTodo** instances.

#### SelectAsync(int page, DateTimeOffset? since)

Gets asynchronously paged list of current todos

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |
| since | DateTimeOffset? | The date since when todos are to be selected. |


#### Returns

Task<IEnumerable<[FakturoidTodo](#fakturoidtodo-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidTodo** instances.

#### ToggleCompletion(int id)

Toggles the completion status of a todo task asynchronously.

| Parameter | Type | Description |
|---|---|---|
| id | int | The ID of the todo task to toggle. |


#### Returns

Task<[FakturoidTodo](#fakturoidtodo-class)>

The updated **Altairis.Fakturoid.Client.Models.FakturoidTodo** instance.

## FakturoidUsersProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with users.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [SelectAsync()](#selectasync) | Task<IEnumerable<[FakturoidUser](#fakturoiduser-class)>> | Gets asynchronously list of all users of the account. |
| [SelectCurrentAsync()](#selectcurrentasync) | Task<[FakturoidUser](#fakturoiduser-class)> | Gets asynchronously the current user, across accounts. |
### Methods

#### SelectAsync()

Gets asynchronously list of all users of the account.



#### Returns

Task<IEnumerable<[FakturoidUser](#fakturoiduser-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidUser** instances.

#### SelectCurrentAsync()

Gets asynchronously the current user, across accounts.



#### Returns

Task<[FakturoidUser](#fakturoiduser-class)>

The current **Altairis.Fakturoid.Client.Models.FakturoidUser**.

## FakturoidWebhooksProxy Class

Namespace: Altairis.Fakturoid.Client.Proxies

Base class: [FakturoidEntityProxy](#fakturoidentityproxy-class)

Proxy class for working with webhooks.

### Properties

| Name | Type | Summary |
|---|---|---|
| **Context** | [FakturoidContext](#fakturoidcontext-class) | Gets the related context. |
### Methods

| Name | Returns | Summary |
|---|---|---|
| [CreateAsync(FakturoidWebhook entity)](#createasyncfakturoidwebhook-entity) | Task<int> | Creates asynchronously new webhook. |
| [DeleteAsync(int id)](#deleteasyncint-id) | Task | Deletes asynchronously webhook. |
| [SelectAsync()](#selectasync) | Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>> | Gets asynchronously list of all webhooks. |
| [SelectAsync(int page)](#selectasyncint-page) | Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>> | Gets asynchronously paged list of webhooks, paged by 40. |
| [SelectFailedDeliveriesAsync(Guid failedDeliveriesUuid)](#selectfaileddeliveriesasyncguid-faileddeliveriesuuid) | Task<IEnumerable<[FakturoidWebhookFailedDelivery](#fakturoidwebhookfaileddelivery-class)>> | Gets asynchronously list of failed deliveries of a webhook. |
| [SelectSingleAsync(int id)](#selectsingleasyncint-id) | Task<[FakturoidWebhook](#fakturoidwebhook-class)> | Gets asynchronously single webhook. |
| [UpdateAsync(FakturoidWebhook entity)](#updateasyncfakturoidwebhook-entity) | Task<[FakturoidWebhook](#fakturoidwebhook-class)> | Updates asynchronously existing webhook. |
### Methods

#### CreateAsync(FakturoidWebhook entity)

Creates asynchronously new webhook.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidWebhook](#fakturoidwebhook-class) | The webhook to create. |


#### Returns

Task<int>

The ID of the new webhook.

#### DeleteAsync(int id)

Deletes asynchronously webhook.

| Parameter | Type | Description |
|---|---|---|
| id | int | The webhook ID. |


#### Returns

Task



#### SelectAsync()

Gets asynchronously list of all webhooks.



#### Returns

Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidWebhook** instances.

#### SelectAsync(int page)

Gets asynchronously paged list of webhooks, paged by 40.

| Parameter | Type | Description |
|---|---|---|
| page | int | The page number. |


#### Returns

Task<IEnumerable<[FakturoidWebhook](#fakturoidwebhook-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidWebhook** instances.

#### SelectFailedDeliveriesAsync(Guid failedDeliveriesUuid)

Gets asynchronously list of failed deliveries of a webhook.

| Parameter | Type | Description |
|---|---|---|
| failedDeliveriesUuid | Guid | The **Altairis.Fakturoid.Client.Models.FakturoidWebhook.FailedDeliveriesUuid** of the webhook. |


#### Returns

Task<IEnumerable<[FakturoidWebhookFailedDelivery](#fakturoidwebhookfaileddelivery-class)>>

List of **Altairis.Fakturoid.Client.Models.FakturoidWebhookFailedDelivery** instances.

#### SelectSingleAsync(int id)

Gets asynchronously single webhook.

| Parameter | Type | Description |
|---|---|---|
| id | int | The webhook ID. |


#### Returns

Task<[FakturoidWebhook](#fakturoidwebhook-class)>

The **Altairis.Fakturoid.Client.Models.FakturoidWebhook** instance.

#### UpdateAsync(FakturoidWebhook entity)

Updates asynchronously existing webhook.

| Parameter | Type | Description |
|---|---|---|
| entity | [FakturoidWebhook](#fakturoidwebhook-class) | The webhook to update. Its **Altairis.Fakturoid.Client.Models.FakturoidWebhook.Id** selects the webhook. |


#### Returns

Task<[FakturoidWebhook](#fakturoidwebhook-class)>

The updated **Altairis.Fakturoid.Client.Models.FakturoidWebhook** instance.

## InvoiceStatusCondition Enum

Namespace: Altairis.Fakturoid.Client.Proxies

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

Namespace: Altairis.Fakturoid.Client.Proxies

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
