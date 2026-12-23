#nullable enable
#pragma warning disable CS0612
using global::System.Text.Json.Serialization;
using global::OpenQA.Selenium.BiDi;

namespace Selenium.WebDriver.BiDi.Cdp.WebAuthn;

/// <summary>
/// This domain allows configuring virtual authenticators to test the WebAuthn
/// API.
/// </summary>
[global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
public interface IWebAuthn
{
    /// <summary>
    /// Enable the WebAuthn domain and start intercepting credential storage and
    /// retrieval with a virtual authenticator.
    /// </summary>
    /// <param name="enableUI">
    /// Whether to enable the WebAuthn user interface. Enabling the UI is
    /// recommended for debugging and demo purposes, as it is closer to the real
    /// experience. Disabling the UI is recommended for automated testing.
    /// Supported at the embedder's discretion if UI is available.
    /// Defaults to false.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EnableResult"/>.
    /// </returns>
    Task<EnableResult> EnableAsync(bool? enableUI = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disable the WebAuthn domain.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="DisableResult"/>.
    /// </returns>
    Task<DisableResult> DisableAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates and adds a virtual authenticator.
    /// </summary>
    /// <param name="options">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="AddVirtualAuthenticatorResult"/>.
    /// </returns>
    Task<AddVirtualAuthenticatorResult> AddVirtualAuthenticatorAsync(VirtualAuthenticatorOptions options, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets parameters isBogusSignature, isBadUV, isBadUP to false if they are not present.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="isBogusSignature">
    /// If isBogusSignature is set, overrides the signature in the authenticator response to be zero.
    /// Defaults to false.
    /// </param>
    /// <param name="isBadUV">
    /// If isBadUV is set, overrides the UV bit in the flags in the authenticator response to
    /// be zero. Defaults to false.
    /// </param>
    /// <param name="isBadUP">
    /// If isBadUP is set, overrides the UP bit in the flags in the authenticator response to
    /// be zero. Defaults to false.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetResponseOverrideBitsResult"/>.
    /// </returns>
    Task<SetResponseOverrideBitsResult> SetResponseOverrideBitsAsync(AuthenticatorId authenticatorId, bool? isBogusSignature = null, bool? isBadUV = null, bool? isBadUP = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the given authenticator.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="RemoveVirtualAuthenticatorResult"/>.
    /// </returns>
    Task<RemoveVirtualAuthenticatorResult> RemoveVirtualAuthenticatorAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds the credential to the specified authenticator.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="credential">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="AddCredentialResult"/>.
    /// </returns>
    Task<AddCredentialResult> AddCredentialAsync(AuthenticatorId authenticatorId, Credential credential, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a single credential stored in the given virtual authenticator that
    /// matches the credential ID.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="credentialId">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetCredentialResult"/>.
    /// </returns>
    Task<GetCredentialResult> GetCredentialAsync(AuthenticatorId authenticatorId, string credentialId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all the credentials stored in the given virtual authenticator.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetCredentialsResult"/>.
    /// </returns>
    Task<GetCredentialsResult> GetCredentialsAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a credential from the authenticator.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="credentialId">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="RemoveCredentialResult"/>.
    /// </returns>
    Task<RemoveCredentialResult> RemoveCredentialAsync(AuthenticatorId authenticatorId, string credentialId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all the credentials from the specified device.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ClearCredentialsResult"/>.
    /// </returns>
    Task<ClearCredentialsResult> ClearCredentialsAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets whether User Verification succeeds or fails for an authenticator.
    /// The default is true.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="isUserVerified">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetUserVerifiedResult"/>.
    /// </returns>
    Task<SetUserVerifiedResult> SetUserVerifiedAsync(AuthenticatorId authenticatorId, bool isUserVerified, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets whether tests of user presence will succeed immediately (if true) or fail to resolve (if false) for an authenticator.
    /// The default is true.
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="enabled">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetAutomaticPresenceSimulationResult"/>.
    /// </returns>
    Task<SetAutomaticPresenceSimulationResult> SetAutomaticPresenceSimulationAsync(AuthenticatorId authenticatorId, bool enabled, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Allows setting credential properties.
    /// https://w3c.github.io/webauthn/#sctn-automation-set-credential-properties
    /// </summary>
    /// <param name="authenticatorId">
    /// </param>
    /// <param name="credentialId">
    /// </param>
    /// <param name="backupEligibility">
    /// </param>
    /// <param name="backupState">
    /// </param>
    /// <param name="activeCmtgKeyIndex">
    /// </param>
    /// <param name="generateCmtgKeyOnNextOperation">
    /// </param>
    /// <param name="signCount">
    /// Must be equal to or greater than -1.
    /// If -1, the signature counter is removed from the credential, and every
    /// assertion operation will report a value of 0.
    /// See https://w3c.github.io/webauthn/#signature-counter
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetCredentialPropertiesResult"/>.
    /// </returns>
    Task<SetCredentialPropertiesResult> SetCredentialPropertiesAsync(AuthenticatorId authenticatorId, string credentialId, bool? backupEligibility = null, bool? backupState = null, long? activeCmtgKeyIndex = null, bool? generateCmtgKeyOnNextOperation = null, double? signCount = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Triggered when a credential is added to an authenticator.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="CredentialAddedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>AuthenticatorId</b></description></item>
    /// <item><description><b>Credential</b></description></item>
    /// </list>
    /// </remarks>
    IEventSource<CredentialAddedEventArgs> CredentialAdded { get; }

    /// <summary>
    /// Triggered when a credential is deleted, e.g. through
    /// PublicKeyCredential.signalUnknownCredential().
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="CredentialDeletedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>AuthenticatorId</b></description></item>
    /// <item><description><b>CredentialId</b></description></item>
    /// </list>
    /// </remarks>
    IEventSource<CredentialDeletedEventArgs> CredentialDeleted { get; }

    /// <summary>
    /// Triggered when a credential is updated, e.g. through
    /// PublicKeyCredential.signalCurrentUserDetails().
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="CredentialUpdatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>AuthenticatorId</b></description></item>
    /// <item><description><b>Credential</b></description></item>
    /// </list>
    /// </remarks>
    IEventSource<CredentialUpdatedEventArgs> CredentialUpdated { get; }

    /// <summary>
    /// Triggered when a credential is used in a webauthn assertion.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="CredentialAssertedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>AuthenticatorId</b></description></item>
    /// <item><description><b>Credential</b></description></item>
    /// </list>
    /// </remarks>
    IEventSource<CredentialAssertedEventArgs> CredentialAsserted { get; }

}

[global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
internal sealed class WebAuthnDomain(CdpModule cdp) : global::Selenium.WebDriver.BiDi.Cdp.Domain(cdp), IWebAuthn
{
    private static readonly WebAuthnJsonSerializerContext JsonContext = WebAuthnJsonSerializerContext.Default;

    public async Task<EnableResult> EnableAsync(bool? enableUI = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EnableCommandParameters(EnableUI: enableUI);
        return await ExecuteCommandAsync("WebAuthn.enable", @params, JsonContext.EnableCommandParameters, JsonContext.EnableResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<DisableResult> DisableAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new DisableCommandParameters();
        return await ExecuteCommandAsync("WebAuthn.disable", @params, JsonContext.DisableCommandParameters, JsonContext.DisableResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<AddVirtualAuthenticatorResult> AddVirtualAuthenticatorAsync(VirtualAuthenticatorOptions options, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new AddVirtualAuthenticatorCommandParameters(Options: options);
        return await ExecuteCommandAsync("WebAuthn.addVirtualAuthenticator", @params, JsonContext.AddVirtualAuthenticatorCommandParameters, JsonContext.AddVirtualAuthenticatorResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetResponseOverrideBitsResult> SetResponseOverrideBitsAsync(AuthenticatorId authenticatorId, bool? isBogusSignature = null, bool? isBadUV = null, bool? isBadUP = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetResponseOverrideBitsCommandParameters(AuthenticatorId: authenticatorId, IsBogusSignature: isBogusSignature, IsBadUV: isBadUV, IsBadUP: isBadUP);
        return await ExecuteCommandAsync("WebAuthn.setResponseOverrideBits", @params, JsonContext.SetResponseOverrideBitsCommandParameters, JsonContext.SetResponseOverrideBitsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<RemoveVirtualAuthenticatorResult> RemoveVirtualAuthenticatorAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new RemoveVirtualAuthenticatorCommandParameters(AuthenticatorId: authenticatorId);
        return await ExecuteCommandAsync("WebAuthn.removeVirtualAuthenticator", @params, JsonContext.RemoveVirtualAuthenticatorCommandParameters, JsonContext.RemoveVirtualAuthenticatorResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<AddCredentialResult> AddCredentialAsync(AuthenticatorId authenticatorId, Credential credential, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new AddCredentialCommandParameters(AuthenticatorId: authenticatorId, Credential: credential);
        return await ExecuteCommandAsync("WebAuthn.addCredential", @params, JsonContext.AddCredentialCommandParameters, JsonContext.AddCredentialResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<GetCredentialResult> GetCredentialAsync(AuthenticatorId authenticatorId, string credentialId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetCredentialCommandParameters(AuthenticatorId: authenticatorId, CredentialId: credentialId);
        return await ExecuteCommandAsync("WebAuthn.getCredential", @params, JsonContext.GetCredentialCommandParameters, JsonContext.GetCredentialResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<GetCredentialsResult> GetCredentialsAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetCredentialsCommandParameters(AuthenticatorId: authenticatorId);
        return await ExecuteCommandAsync("WebAuthn.getCredentials", @params, JsonContext.GetCredentialsCommandParameters, JsonContext.GetCredentialsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<RemoveCredentialResult> RemoveCredentialAsync(AuthenticatorId authenticatorId, string credentialId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new RemoveCredentialCommandParameters(AuthenticatorId: authenticatorId, CredentialId: credentialId);
        return await ExecuteCommandAsync("WebAuthn.removeCredential", @params, JsonContext.RemoveCredentialCommandParameters, JsonContext.RemoveCredentialResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<ClearCredentialsResult> ClearCredentialsAsync(AuthenticatorId authenticatorId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new ClearCredentialsCommandParameters(AuthenticatorId: authenticatorId);
        return await ExecuteCommandAsync("WebAuthn.clearCredentials", @params, JsonContext.ClearCredentialsCommandParameters, JsonContext.ClearCredentialsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetUserVerifiedResult> SetUserVerifiedAsync(AuthenticatorId authenticatorId, bool isUserVerified, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetUserVerifiedCommandParameters(AuthenticatorId: authenticatorId, IsUserVerified: isUserVerified);
        return await ExecuteCommandAsync("WebAuthn.setUserVerified", @params, JsonContext.SetUserVerifiedCommandParameters, JsonContext.SetUserVerifiedResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetAutomaticPresenceSimulationResult> SetAutomaticPresenceSimulationAsync(AuthenticatorId authenticatorId, bool enabled, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetAutomaticPresenceSimulationCommandParameters(AuthenticatorId: authenticatorId, Enabled: enabled);
        return await ExecuteCommandAsync("WebAuthn.setAutomaticPresenceSimulation", @params, JsonContext.SetAutomaticPresenceSimulationCommandParameters, JsonContext.SetAutomaticPresenceSimulationResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetCredentialPropertiesResult> SetCredentialPropertiesAsync(AuthenticatorId authenticatorId, string credentialId, bool? backupEligibility = null, bool? backupState = null, long? activeCmtgKeyIndex = null, bool? generateCmtgKeyOnNextOperation = null, double? signCount = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetCredentialPropertiesCommandParameters(AuthenticatorId: authenticatorId, CredentialId: credentialId, BackupEligibility: backupEligibility, BackupState: backupState, ActiveCmtgKeyIndex: activeCmtgKeyIndex, GenerateCmtgKeyOnNextOperation: generateCmtgKeyOnNextOperation, SignCount: signCount);
        return await ExecuteCommandAsync("WebAuthn.setCredentialProperties", @params, JsonContext.SetCredentialPropertiesCommandParameters, JsonContext.SetCredentialPropertiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    public IEventSource<CredentialAddedEventArgs> CredentialAdded => CreateCdpEventSource(WebAuthnDomainEvent.CredentialAdded);
    public IEventSource<CredentialDeletedEventArgs> CredentialDeleted => CreateCdpEventSource(WebAuthnDomainEvent.CredentialDeleted);
    public IEventSource<CredentialUpdatedEventArgs> CredentialUpdated => CreateCdpEventSource(WebAuthnDomainEvent.CredentialUpdated);
    public IEventSource<CredentialAssertedEventArgs> CredentialAsserted => CreateCdpEventSource(WebAuthnDomainEvent.CredentialAsserted);
}

internal sealed record EnableCommandParameters(bool? EnableUI) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.EnableAsync"/> command.
/// </summary>
public sealed record EnableResult() : EmptyResult;


internal sealed record DisableCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.DisableAsync"/> command.
/// </summary>
public sealed record DisableResult() : EmptyResult;


internal sealed record AddVirtualAuthenticatorCommandParameters(VirtualAuthenticatorOptions Options) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.AddVirtualAuthenticatorAsync"/> command.
/// </summary>
/// <param name="AuthenticatorId">
/// </param>
public sealed record AddVirtualAuthenticatorResult(AuthenticatorId AuthenticatorId) : EmptyResult;


internal sealed record SetResponseOverrideBitsCommandParameters(AuthenticatorId AuthenticatorId, bool? IsBogusSignature, bool? IsBadUV, bool? IsBadUP) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.SetResponseOverrideBitsAsync"/> command.
/// </summary>
public sealed record SetResponseOverrideBitsResult() : EmptyResult;


internal sealed record RemoveVirtualAuthenticatorCommandParameters(AuthenticatorId AuthenticatorId) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.RemoveVirtualAuthenticatorAsync"/> command.
/// </summary>
public sealed record RemoveVirtualAuthenticatorResult() : EmptyResult;


internal sealed record AddCredentialCommandParameters(AuthenticatorId AuthenticatorId, Credential Credential) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.AddCredentialAsync"/> command.
/// </summary>
public sealed record AddCredentialResult() : EmptyResult;


internal sealed record GetCredentialCommandParameters(AuthenticatorId AuthenticatorId, string CredentialId) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.GetCredentialAsync"/> command.
/// </summary>
/// <param name="Credential">
/// </param>
public sealed record GetCredentialResult(Credential Credential) : EmptyResult;


internal sealed record GetCredentialsCommandParameters(AuthenticatorId AuthenticatorId) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.GetCredentialsAsync"/> command.
/// </summary>
/// <param name="Credentials">
/// </param>
public sealed record GetCredentialsResult(ImmutableArray<Credential> Credentials) : EmptyResult;


internal sealed record RemoveCredentialCommandParameters(AuthenticatorId AuthenticatorId, string CredentialId) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.RemoveCredentialAsync"/> command.
/// </summary>
public sealed record RemoveCredentialResult() : EmptyResult;


internal sealed record ClearCredentialsCommandParameters(AuthenticatorId AuthenticatorId) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.ClearCredentialsAsync"/> command.
/// </summary>
public sealed record ClearCredentialsResult() : EmptyResult;


internal sealed record SetUserVerifiedCommandParameters(AuthenticatorId AuthenticatorId, bool IsUserVerified) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.SetUserVerifiedAsync"/> command.
/// </summary>
public sealed record SetUserVerifiedResult() : EmptyResult;


internal sealed record SetAutomaticPresenceSimulationCommandParameters(AuthenticatorId AuthenticatorId, bool Enabled) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.SetAutomaticPresenceSimulationAsync"/> command.
/// </summary>
public sealed record SetAutomaticPresenceSimulationResult() : EmptyResult;


internal sealed record SetCredentialPropertiesCommandParameters(AuthenticatorId AuthenticatorId, string CredentialId, bool? BackupEligibility, bool? BackupState, long? ActiveCmtgKeyIndex, bool? GenerateCmtgKeyOnNextOperation, double? SignCount) : Parameters;

/// <summary>
/// Result of the <see cref="IWebAuthn.SetCredentialPropertiesAsync"/> command.
/// </summary>
public sealed record SetCredentialPropertiesResult() : EmptyResult;


/// <summary>
/// Triggered when a credential is added to an authenticator.
/// </summary>
/// <param name="AuthenticatorId">
/// </param>
/// <param name="Credential">
/// </param>
public sealed record CredentialAddedEventArgs(AuthenticatorId AuthenticatorId, Credential Credential) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Triggered when a credential is deleted, e.g. through
/// PublicKeyCredential.signalUnknownCredential().
/// </summary>
/// <param name="AuthenticatorId">
/// </param>
/// <param name="CredentialId">
/// </param>
public sealed record CredentialDeletedEventArgs(AuthenticatorId AuthenticatorId, string CredentialId) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Triggered when a credential is updated, e.g. through
/// PublicKeyCredential.signalCurrentUserDetails().
/// </summary>
/// <param name="AuthenticatorId">
/// </param>
/// <param name="Credential">
/// </param>
public sealed record CredentialUpdatedEventArgs(AuthenticatorId AuthenticatorId, Credential Credential) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Triggered when a credential is used in a webauthn assertion.
/// </summary>
/// <param name="AuthenticatorId">
/// </param>
/// <param name="Credential">
/// </param>
public sealed record CredentialAssertedEventArgs(AuthenticatorId AuthenticatorId, Credential Credential) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.StringRemoteIdConverter<AuthenticatorId>))]
public record AuthenticatorId : IStringRemoteId
{
    string IStringRemoteId.Id { get; init; } = null!;
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<AuthenticatorProtocol>))]
public enum AuthenticatorProtocol
{
    /// <summary>
    /// Corresponds to the <c>"u2f"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("u2f")]
    U2f,
    /// <summary>
    /// Corresponds to the <c>"ctap2"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ctap2")]
    Ctap2,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<Ctap2Version>))]
public enum Ctap2Version
{
    /// <summary>
    /// Corresponds to the <c>"ctap2_0"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ctap2_0")]
    Ctap20,
    /// <summary>
    /// Corresponds to the <c>"ctap2_1"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ctap2_1")]
    Ctap21,
    /// <summary>
    /// Corresponds to the <c>"ctap2_2"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ctap2_2")]
    Ctap22,
}

/// <summary>
/// LINT.IfChange(AuthenticatorTransport)
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<AuthenticatorTransport>))]
public enum AuthenticatorTransport
{
    /// <summary>
    /// Corresponds to the <c>"usb"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("usb")]
    Usb,
    /// <summary>
    /// Corresponds to the <c>"nfc"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("nfc")]
    Nfc,
    /// <summary>
    /// Corresponds to the <c>"ble"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ble")]
    Ble,
    /// <summary>
    /// Corresponds to the <c>"cable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cable")]
    Cable,
    /// <summary>
    /// Corresponds to the <c>"hybrid"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("hybrid")]
    Hybrid,
    /// <summary>
    /// Corresponds to the <c>"smart-card"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("smart-card")]
    SmartCard,
    /// <summary>
    /// Corresponds to the <c>"internal"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("internal")]
    Internal,
}

/// <summary>
/// </summary>
/// <param name="Protocol">
/// </param>
/// <param name="Transport">
/// </param>
public sealed record VirtualAuthenticatorOptions(AuthenticatorProtocol Protocol, AuthenticatorTransport Transport)
{
    /// <summary>
    /// Defaults to ctap2_0. Ignored if |protocol| == u2f.
    /// </summary>
    public Ctap2Version? Ctap2Version { get; init; }

    /// <summary>
    /// Defaults to false.
    /// </summary>
    public bool? HasResidentKey { get; init; }

    /// <summary>
    /// Defaults to false.
    /// </summary>
    public bool? HasUserVerification { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the largeBlob extension.
    /// https://w3c.github.io/webauthn#largeBlob
    /// Defaults to false.
    /// </summary>
    public bool? HasLargeBlob { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the credBlob extension.
    /// https://fidoalliance.org/specs/fido-v2.1-rd-20201208/fido-client-to-authenticator-protocol-v2.1-rd-20201208.html#sctn-credBlob-extension
    /// Defaults to false.
    /// </summary>
    public bool? HasCredBlob { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the minPinLength extension.
    /// https://fidoalliance.org/specs/fido-v2.1-ps-20210615/fido-client-to-authenticator-protocol-v2.1-ps-20210615.html#sctn-minpinlength-extension
    /// Defaults to false.
    /// </summary>
    public bool? HasMinPinLength { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the prf extension.
    /// https://w3c.github.io/webauthn/#prf-extension
    /// Defaults to false.
    /// </summary>
    public bool? HasPrf { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the hmac-secret extension.
    /// https://fidoalliance.org/specs/fido-v2.1-ps-20210615/fido-client-to-authenticator-protocol-v2.1-ps-20210615.html#sctn-hmac-secret-extension
    /// Defaults to false.
    /// </summary>
    public bool? HasHmacSecret { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the hmac-secret-mc extension.
    /// https://fidoalliance.org/specs/fido-v2.2-rd-20241003/fido-client-to-authenticator-protocol-v2.2-rd-20241003.html#sctn-hmac-secret-make-cred-extension
    /// Defaults to false.
    /// </summary>
    public bool? HasHmacSecretMc { get; init; }

    /// <summary>
    /// If set to true, the authenticator will support the cmtgKey (Credential
    /// Manager Trust Group Key) extension.
    /// https://github.com/w3c/webauthn/pull/2377
    /// Defaults to false.
    /// </summary>
    public bool? HasCmtgKey { get; init; }

    /// <summary>
    /// If set to true, tests of user presence will succeed immediately.
    /// Otherwise, they will not be resolved. Defaults to true.
    /// </summary>
    public bool? AutomaticPresenceSimulation { get; init; }

    /// <summary>
    /// Sets whether User Verification succeeds or fails for an authenticator.
    /// Defaults to false.
    /// </summary>
    public bool? IsUserVerified { get; init; }

    /// <summary>
    /// Credentials created by this authenticator will have the backup
    /// eligibility (BE) flag set to this value. Defaults to false.
    /// https://w3c.github.io/webauthn/#sctn-credential-backup
    /// </summary>
    public bool? DefaultBackupEligibility { get; init; }

    /// <summary>
    /// Credentials created by this authenticator will have the backup state
    /// (BS) flag set to this value. Defaults to false.
    /// https://w3c.github.io/webauthn/#sctn-credential-backup
    /// </summary>
    public bool? DefaultBackupState { get; init; }

    /// <summary>
    /// Maximum number of resident credentials stored per (RP ID, user ID) pair.
    /// Must be at least 1. Defaults to 1.
    /// https://github.com/w3c/webauthn/pull/2475
    /// </summary>
    public long? MaximumCredentialCountPerRpAndUser { get; init; }
}

/// <summary>
/// </summary>
/// <param name="CredentialId">
/// </param>
/// <param name="IsResidentCredential">
/// </param>
/// <param name="PrivateKey">
/// The ECDSA P-256 private key in PKCS#8 format. (Encoded as a base64 string when passed over JSON)
/// </param>
/// <param name="SignCount">
/// Signature counter. Must be equal to or greater than -1.
/// If -1, the credential won't have an associated signature counter, and
/// every assertion operation will report a value of 0.
/// See https://w3c.github.io/webauthn/#signature-counter
/// </param>
public sealed record Credential(string CredentialId, bool IsResidentCredential, string PrivateKey, double SignCount)
{
    /// <summary>
    /// Relying Party ID the credential is scoped to. Must be set when adding a
    /// credential.
    /// </summary>
    public string? RpId { get; init; }

    /// <summary>
    /// An opaque byte sequence with a maximum size of 64 bytes mapping the
    /// credential to a specific user. (Encoded as a base64 string when passed over JSON)
    /// </summary>
    public string? UserHandle { get; init; }

    /// <summary>
    /// The large blob associated with the credential.
    /// See https://w3c.github.io/webauthn/#sctn-large-blob-extension (Encoded as a base64 string when passed over JSON)
    /// </summary>
    public string? LargeBlob { get; init; }

    /// <summary>
    /// Assertions returned by this credential will have the backup eligibility
    /// (BE) flag set to this value. Defaults to the authenticator's
    /// defaultBackupEligibility value.
    /// </summary>
    public bool? BackupEligibility { get; init; }

    /// <summary>
    /// Assertions returned by this credential will have the backup state (BS)
    /// flag set to this value. Defaults to the authenticator's
    /// defaultBackupState value.
    /// </summary>
    public bool? BackupState { get; init; }

    /// <summary>
    /// The credential's user.name property. Equivalent to empty if not set.
    /// https://w3c.github.io/webauthn/#dom-publickeycredentialentity-name
    /// </summary>
    public string? UserName { get; init; }

    /// <summary>
    /// The credential's user.displayName property. Equivalent to empty if
    /// not set.
    /// https://w3c.github.io/webauthn/#dom-publickeycredentialuserentity-displayname
    /// </summary>
    public string? UserDisplayName { get; init; }

    /// <summary>
    /// The CMTG keys associated with the credential.
    /// </summary>
    public ImmutableArray<string>? CmtgKeys { get; init; }

    /// <summary>
    /// The 0-based index of the active key in cmtgKeys.
    /// </summary>
    public long? ActiveCmtgKeyIndex { get; init; }

    /// <summary>
    /// If true, the authenticator will generate a new CMTG key on the next operation.
    /// </summary>
    public bool? GenerateCmtgKeyOnNextOperation { get; init; }
}

[JsonSerializable(typeof(EnableCommandParameters), TypeInfoPropertyName = "EnableCommandParameters")]
[JsonSerializable(typeof(EnableResult), TypeInfoPropertyName = "EnableResult")]
[JsonSerializable(typeof(DisableCommandParameters), TypeInfoPropertyName = "DisableCommandParameters")]
[JsonSerializable(typeof(DisableResult), TypeInfoPropertyName = "DisableResult")]
[JsonSerializable(typeof(AddVirtualAuthenticatorCommandParameters), TypeInfoPropertyName = "AddVirtualAuthenticatorCommandParameters")]
[JsonSerializable(typeof(AddVirtualAuthenticatorResult), TypeInfoPropertyName = "AddVirtualAuthenticatorResult")]
[JsonSerializable(typeof(SetResponseOverrideBitsCommandParameters), TypeInfoPropertyName = "SetResponseOverrideBitsCommandParameters")]
[JsonSerializable(typeof(SetResponseOverrideBitsResult), TypeInfoPropertyName = "SetResponseOverrideBitsResult")]
[JsonSerializable(typeof(RemoveVirtualAuthenticatorCommandParameters), TypeInfoPropertyName = "RemoveVirtualAuthenticatorCommandParameters")]
[JsonSerializable(typeof(RemoveVirtualAuthenticatorResult), TypeInfoPropertyName = "RemoveVirtualAuthenticatorResult")]
[JsonSerializable(typeof(AddCredentialCommandParameters), TypeInfoPropertyName = "AddCredentialCommandParameters")]
[JsonSerializable(typeof(AddCredentialResult), TypeInfoPropertyName = "AddCredentialResult")]
[JsonSerializable(typeof(GetCredentialCommandParameters), TypeInfoPropertyName = "GetCredentialCommandParameters")]
[JsonSerializable(typeof(GetCredentialResult), TypeInfoPropertyName = "GetCredentialResult")]
[JsonSerializable(typeof(GetCredentialsCommandParameters), TypeInfoPropertyName = "GetCredentialsCommandParameters")]
[JsonSerializable(typeof(GetCredentialsResult), TypeInfoPropertyName = "GetCredentialsResult")]
[JsonSerializable(typeof(RemoveCredentialCommandParameters), TypeInfoPropertyName = "RemoveCredentialCommandParameters")]
[JsonSerializable(typeof(RemoveCredentialResult), TypeInfoPropertyName = "RemoveCredentialResult")]
[JsonSerializable(typeof(ClearCredentialsCommandParameters), TypeInfoPropertyName = "ClearCredentialsCommandParameters")]
[JsonSerializable(typeof(ClearCredentialsResult), TypeInfoPropertyName = "ClearCredentialsResult")]
[JsonSerializable(typeof(SetUserVerifiedCommandParameters), TypeInfoPropertyName = "SetUserVerifiedCommandParameters")]
[JsonSerializable(typeof(SetUserVerifiedResult), TypeInfoPropertyName = "SetUserVerifiedResult")]
[JsonSerializable(typeof(SetAutomaticPresenceSimulationCommandParameters), TypeInfoPropertyName = "SetAutomaticPresenceSimulationCommandParameters")]
[JsonSerializable(typeof(SetAutomaticPresenceSimulationResult), TypeInfoPropertyName = "SetAutomaticPresenceSimulationResult")]
[JsonSerializable(typeof(SetCredentialPropertiesCommandParameters), TypeInfoPropertyName = "SetCredentialPropertiesCommandParameters")]
[JsonSerializable(typeof(SetCredentialPropertiesResult), TypeInfoPropertyName = "SetCredentialPropertiesResult")]
[JsonSerializable(typeof(CdpEventArgs<CredentialAddedEventArgs>), TypeInfoPropertyName = "CredentialAddedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<CredentialDeletedEventArgs>), TypeInfoPropertyName = "CredentialDeletedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<CredentialUpdatedEventArgs>), TypeInfoPropertyName = "CredentialUpdatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<CredentialAssertedEventArgs>), TypeInfoPropertyName = "CredentialAssertedCdpEventArgs")]
[JsonSerializable(typeof(AuthenticatorId), TypeInfoPropertyName = "WebAuthnAuthenticatorId")]
[JsonSerializable(typeof(AuthenticatorProtocol), TypeInfoPropertyName = "WebAuthnAuthenticatorProtocol")]
[JsonSerializable(typeof(Ctap2Version), TypeInfoPropertyName = "WebAuthnCtap2Version")]
[JsonSerializable(typeof(AuthenticatorTransport), TypeInfoPropertyName = "WebAuthnAuthenticatorTransport")]
[JsonSerializable(typeof(VirtualAuthenticatorOptions), TypeInfoPropertyName = "WebAuthnVirtualAuthenticatorOptions")]
[JsonSerializable(typeof(Credential), TypeInfoPropertyName = "WebAuthnCredential")]
[JsonSerializable(typeof(ImmutableArray<Credential>), TypeInfoPropertyName = "ImmutableArrayWebAuthnCredential")]
[JsonSourceGenerationOptions(
PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
partial class WebAuthnJsonSerializerContext : JsonSerializerContext;

/// <summary>
/// Provides static event descriptors for the <see cref="IWebAuthn"/>.
/// </summary>
public static class WebAuthnDomainEvent
{
    /// <summary>
    /// Triggered when a credential is added to an authenticator.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<CredentialAddedEventArgs>> CredentialAdded =>
        _credentialAdded ?? global::System.Threading.Interlocked.CompareExchange(ref _credentialAdded, EventDescriptor<CdpEventArgs<CredentialAddedEventArgs>>.Create(
            "goog:cdp.WebAuthn.credentialAdded",
            WebAuthnJsonSerializerContext.Default.CredentialAddedCdpEventArgs), null) ?? _credentialAdded;
    private static EventDescriptor<CdpEventArgs<CredentialAddedEventArgs>>? _credentialAdded;

    /// <summary>
    /// Triggered when a credential is deleted, e.g. through
    /// PublicKeyCredential.signalUnknownCredential().
    /// </summary>
    public static EventDescriptor<CdpEventArgs<CredentialDeletedEventArgs>> CredentialDeleted =>
        _credentialDeleted ?? global::System.Threading.Interlocked.CompareExchange(ref _credentialDeleted, EventDescriptor<CdpEventArgs<CredentialDeletedEventArgs>>.Create(
            "goog:cdp.WebAuthn.credentialDeleted",
            WebAuthnJsonSerializerContext.Default.CredentialDeletedCdpEventArgs), null) ?? _credentialDeleted;
    private static EventDescriptor<CdpEventArgs<CredentialDeletedEventArgs>>? _credentialDeleted;

    /// <summary>
    /// Triggered when a credential is updated, e.g. through
    /// PublicKeyCredential.signalCurrentUserDetails().
    /// </summary>
    public static EventDescriptor<CdpEventArgs<CredentialUpdatedEventArgs>> CredentialUpdated =>
        _credentialUpdated ?? global::System.Threading.Interlocked.CompareExchange(ref _credentialUpdated, EventDescriptor<CdpEventArgs<CredentialUpdatedEventArgs>>.Create(
            "goog:cdp.WebAuthn.credentialUpdated",
            WebAuthnJsonSerializerContext.Default.CredentialUpdatedCdpEventArgs), null) ?? _credentialUpdated;
    private static EventDescriptor<CdpEventArgs<CredentialUpdatedEventArgs>>? _credentialUpdated;

    /// <summary>
    /// Triggered when a credential is used in a webauthn assertion.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<CredentialAssertedEventArgs>> CredentialAsserted =>
        _credentialAsserted ?? global::System.Threading.Interlocked.CompareExchange(ref _credentialAsserted, EventDescriptor<CdpEventArgs<CredentialAssertedEventArgs>>.Create(
            "goog:cdp.WebAuthn.credentialAsserted",
            WebAuthnJsonSerializerContext.Default.CredentialAssertedCdpEventArgs), null) ?? _credentialAsserted;
    private static EventDescriptor<CdpEventArgs<CredentialAssertedEventArgs>>? _credentialAsserted;

}
