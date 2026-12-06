namespace Graspea.Fakturoid.Client;

/// <summary>
/// Thrown to the call that led a token request when <see cref="FakturoidContextOptions.OnRefreshTokenRotated"/> threw.
/// The access token of that answer was stored and other calls use it; this call sent no API request and is not retried. The returned refresh token is lost unless
/// the function stored it. <see cref="Exception.InnerException"/> is the exception of the function and holds whatever the function put there: do not put the token into it.
/// The message of this exception holds no token; log it rather than <see cref="Exception.ToString"/>, which includes the inner exception.
/// </summary>
public class FakturoidRefreshTokenHandoverException : FakturoidException {

    internal FakturoidRefreshTokenHandoverException(Exception innerException)
        : base("The function that receives a rotated refresh token failed. The access token of the answer is in use; the returned refresh token may be lost.", innerException) { }

}
