namespace Graspea.Fakturoid.Client;

/// <summary>
/// A refresh token, returned in the answer to a refresh_token grant, that differs from the one sent: the argument of <see cref="FakturoidContextOptions.OnRefreshTokenRotated"/>.
/// Both values are secrets: <see cref="ToString"/> returns neither; do not log or serialize the object.
/// </summary>
public sealed class FakturoidRefreshTokenRotation {

    internal FakturoidRefreshTokenRotation(string previousRefreshToken, string refreshToken) {
        this.PreviousRefreshToken = previousRefreshToken;
        this.RefreshToken = refreshToken;
    }

    /// <summary>
    /// Gets the refresh token that was sent: find the stored connection with it, and replace the stored value only while it still is this one.
    /// </summary>
    public string PreviousRefreshToken { get; }

    /// <summary>
    /// Gets the refresh token the answer carried.
    /// </summary>
    public string RefreshToken { get; }

    /// <summary>
    /// Returns the type name, never a token.
    /// </summary>
    /// <returns>The type name.</returns>
    public override string ToString() => nameof(FakturoidRefreshTokenRotation);

}
