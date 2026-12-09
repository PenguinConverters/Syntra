# PenguinConverters.Syntra.Host.Service namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Program](Program.md "PenguinConverters.Syntra.Host.Service.Program") | class | [svcsyntra](../assemblies/svcsyntra.md) | Entry point for the Syntra background service host. Supports running as a Windows Service or a Linux systemd daemon. |
| [Worker](Worker.md "PenguinConverters.Syntra.Host.Service.Worker") | class | [svcsyntra](../assemblies/svcsyntra.md) | Background service that loads synchronization configurations from the Configuration/ directory, schedules them via cron expressions, and runs them on timer-based intervals. Each run holds the data of its configuration exclusively, a locked data file or a leased blob, so two runs of the same configuration never overlap. |
