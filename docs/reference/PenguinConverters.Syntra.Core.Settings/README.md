# PenguinConverters.Syntra.Core.Settings namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [CertificateSettings](CertificateSettings.md "PenguinConverters.Syntra.Core.Settings.CertificateSettings") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Configuration settings for X.509 certificate-based authentication. |
| [Configuration](Configuration.md "PenguinConverters.Syntra.Core.Settings.Configuration") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Root configuration class for a Syntra synchronization job. |
| [ConnectorSection](ConnectorSection.md "PenguinConverters.Syntra.Core.Settings.ConnectorSection") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | One connector section of a job configuration document - `source` or `target` - kept as the author wrote it, so that every setting of the section reaches the connector. |
| [DeletionThresholds](DeletionThresholds.md "PenguinConverters.Syntra.Core.Settings.DeletionThresholds") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | The limits a deletion reconciliation is held to, configured as `Thresholds` on a target. |
| [DeltaState](DeltaState.md "PenguinConverters.Syntra.Core.Settings.DeltaState") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Decides whether the state a provider reports at the end of a run is stored, so that the next delta run continues from it. The state is configured as `saveDeltaStateOnErrors` on a target, beside `thresholds`. |
| [KeyraSettings](KeyraSettings.md "PenguinConverters.Syntra.Core.Settings.KeyraSettings") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Locates the Keyra vault key that discloses the [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) values carried by a configuration, and builds the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md) from it. |
| [SourceConfiguration](SourceConfiguration.md "PenguinConverters.Syntra.Core.Settings.SourceConfiguration") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Configuration for a source connector (provider). |
| [TargetConfiguration](TargetConfiguration.md "PenguinConverters.Syntra.Core.Settings.TargetConfiguration") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Configuration for a destination connector (consumer). |
