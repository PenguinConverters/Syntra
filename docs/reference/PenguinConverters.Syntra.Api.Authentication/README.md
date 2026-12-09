# PenguinConverters.Syntra.Api.Authentication namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [SqlLoginAuthenticationHandler](SqlLoginAuthenticationHandler.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationHandler") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Authenticates a caller with the user name and password of a SQL Server login, sent with HTTP Basic authentication. The database is the judge of the credentials: they are accepted when a session opened with them succeeds. The API keeps no list of users or passwords and no credential between requests. |
| [SqlLoginAuthenticationOptions](SqlLoginAuthenticationOptions.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationOptions") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Settings of the scheme that authenticates a caller with the user name and password of a SQL Server login, sent with HTTP Basic authentication. |
| [SqlLoginIdentity](SqlLoginIdentity.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginIdentity") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | A caller authenticated with the user name and password of a SQL Server login. The password is held for the request only, to open the session of the caller, and never by a claim. |
