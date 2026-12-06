# Graspea.Fakturoid.Client.OpenTelemetry API documentation

## All types

|   |   |   |
|---|---|---|
| [FakturoidTelemetry Class](#fakturoidtelemetry-class) | [FakturoidTelemetryObserver Class](#fakturoidtelemetryobserver-class) | [FakturoidTelemetryOptions Class](#fakturoidtelemetryoptions-class) |
| [State Class](#state-class) |   |   |
## FakturoidTelemetry Class

Namespace: Altairis.Fakturoid.Client

Traces and metrics of Graspea.Fakturoid.Client through System.Diagnostics; collect them with <c>AddSource(SourceName)</c> and <c>AddMeter(MeterName)</c>.

### Methods

| Name | Returns | Summary |
|---|---|---|
| [UseOpenTelemetry(FakturoidContextOptions options, FakturoidTelemetryOptions telemetry)](#useopentelemetryfakturoidcontextoptions-options-fakturoidtelemetryoptions-telemetry) | FakturoidContextOptions | Observes the calls made with these options: one span per operation and per led token request, and the metrics. Call it before the context is created,<br>because the context copies the options. A second call replaces the observer this method set before. |
### Fields

| Name | Type | Summary |
|---|---|---|
| **SourceName** | string | The name of the **System.Diagnostics.ActivitySource** that the spans come from. |
| **MeterName** | string | The name of the **System.Diagnostics.Metrics.Meter** that the instruments belong to. |
### Methods

#### UseOpenTelemetry(FakturoidContextOptions options, FakturoidTelemetryOptions telemetry)

Observes the calls made with these options: one span per operation and per led token request, and the metrics. Call it before the context is created,
because the context copies the options. A second call replaces the observer this method set before.

| Parameter | Type | Description |
|---|---|---|
| options | FakturoidContextOptions | The options. |
| telemetry | [FakturoidTelemetryOptions](#fakturoidtelemetryoptions-class) | What may be recorded beyond the operational attributes; null records no account name. The values are copied. |


#### Returns

FakturoidContextOptions

The same options.

## FakturoidTelemetryObserver Class

Namespace: Altairis.Fakturoid.Client

Base class: FakturoidObserver

The observer that **Altairis.Fakturoid.Client.FakturoidTelemetry.UseOpenTelemetry(Altairis.Fakturoid.Client.FakturoidContextOptions,Altairis.Fakturoid.Client.FakturoidTelemetryOptions)** sets: it turns the operations of the core into spans and measurements.
The source, the meter and the instruments are statics of this type, so they exist from the first observer on and not before.
Nothing but the allow-listed attributes is recorded: no path, ID, query value, header, body, secret or exception message.

### Methods

| Name | Returns | Summary |
|---|---|---|
| [OperationEnded(FakturoidOperation operation, Object state)](#operationendedfakturoidoperation-operation-object-state) | void |  |
| [OperationStarting(FakturoidOperation operation)](#operationstartingfakturoidoperation-operation) | Object |  |
| [RetryScheduled(FakturoidOperation operation, Object state, FakturoidRetry retry)](#retryscheduledfakturoidoperation-operation-object-state-fakturoidretry-retry) | void |  |
| [TokenCacheFailed(FakturoidTokenCacheFailure failure)](#tokencachefailedfakturoidtokencachefailure-failure) | void |  |
| [TokenRequestEnded(FakturoidTokenRequest request, Object state)](#tokenrequestendedfakturoidtokenrequest-request-object-state) | void |  |
| [TokenRequestStarting(FakturoidTokenRequest request)](#tokenrequeststartingfakturoidtokenrequest-request) | Object |  |
### Methods

#### OperationEnded(FakturoidOperation operation, Object state)





#### OperationStarting(FakturoidOperation operation)





#### Returns

Object



#### RetryScheduled(FakturoidOperation operation, Object state, FakturoidRetry retry)





#### TokenCacheFailed(FakturoidTokenCacheFailure failure)





#### TokenRequestEnded(FakturoidTokenRequest request, Object state)





#### TokenRequestStarting(FakturoidTokenRequest request)





#### Returns

Object



## FakturoidTelemetryOptions Class

Namespace: Altairis.Fakturoid.Client

What the telemetry may record beyond the operational attributes. **Altairis.Fakturoid.Client.FakturoidTelemetry.UseOpenTelemetry(Altairis.Fakturoid.Client.FakturoidContextOptions,Altairis.Fakturoid.Client.FakturoidTelemetryOptions)** copies the values.

### Properties

| Name | Type | Summary |
|---|---|---|
| **RecordAccountName** | bool | Gets or sets whether operation spans carry the account name (the slug) as \<c\>fakturoid.account\</c\>. The default is false. Metrics never carry it. |
## State Class

Namespace: Altairis.Fakturoid.Client

What the observer keeps between the hooks of one operation or token request: the span, if one was started, and the time it began.

