# PenguinConverters.Syntra.ActiveDirectory.UserAccountControl enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/UserAccountControl.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/UserAccountControl.cs#L8)

Flags that define the behavior and state of an Active Directory user account. Corresponds to the `userAccountControl` attribute in AD.

```csharp
public enum UserAccountControl
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | No flags set. |
| <a id="script"></a>`Script` | `1` | The logon script will be executed. |
| <a id="accountdisabled"></a>`AccountDisabled` | `2` | The user account is disabled. |
| <a id="homedirectoryrequired"></a>`HomeDirectoryRequired` | `8` | The home directory is required. |
| <a id="lockout"></a>`Lockout` | `16` | The account is currently locked out. |
| <a id="passwordnotrequired"></a>`PasswordNotRequired` | `32` | No password is required for the account. |
| <a id="passwordcannotchange"></a>`PasswordCannotChange` | `64` | The user cannot change the password. |
| <a id="encryptedtextpasswordallowed"></a>`EncryptedTextPasswordAllowed` | `128` | The user can send an encrypted text password. |
| <a id="tempduplicateaccount"></a>`TempDuplicateAccount` | `256` | An account for users whose primary account is in another domain. Also known as a local user account. |
| <a id="normalaccount"></a>`NormalAccount` | `512` | A default account type representing a typical user. |
| <a id="interdomaintrustaccount"></a>`InterdomainTrustAccount` | `2048` | A trust account for a domain that trusts other domains. |
| <a id="workstationtrustaccount"></a>`WorkstationTrustAccount` | `4096` | A computer account for a workstation or server in the domain. |
| <a id="servertrustaccount"></a>`ServerTrustAccount` | `8192` | A computer account for a backup domain controller. |
| <a id="passwordneverexpires"></a>`PasswordNeverExpires` | `65536` | The password for this account never expires. |
| <a id="mnslogonaccount"></a>`MnsLogonAccount` | `131072` | An MNS (Majority Node Set) logon account type. |
| <a id="smartcardrequired"></a>`SmartcardRequired` | `262144` | Forces the user to log on using a smart card. |
| <a id="trustedfordelegation"></a>`TrustedForDelegation` | `524288` | The service account is trusted for Kerberos delegation. |
| <a id="notdelegated"></a>`NotDelegated` | `1048576` | The security context of the user is not delegated. |
| <a id="usedeskeyonly"></a>`UseDesKeyOnly` | `2097152` | Requires DES-only Kerberos encryption types. |
| <a id="dontrequirepreauth"></a>`DontRequirePreauth` | `4194304` | Kerberos pre-authentication is not required. |
| <a id="passwordexpired"></a>`PasswordExpired` | `8388608` | The user password has expired. |
| <a id="trustedtoauthenticatefordelegation"></a>`TrustedToAuthenticateForDelegation` | `16777216` | The account is enabled for delegation with protocol transition. |
| <a id="partialsecretsaccount"></a>`PartialSecretsAccount` | `67108864` | The account is a read-only domain controller (RODC). |
