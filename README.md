# Elite PMC Loot Fix

Server mod for SPT 5.0.1 · v1.0.0 · MIT

Restores the original medical supplies, stimulants and grenades for Impossible USEC and BEAR PMCs. The server lists this mod as **Doro Elite PMC Consumables**.

The mod reads weights from each faction’s tactical vest and pocket presets. It skips categories with existing whitelists or missing entries. Item counts, lower difficulties and random backpack loot are unchanged. Individual drops are not guaranteed.

## Build

Install the .NET 10 SDK. Replace the example path with the directory containing SPTarkov.Server.Core.dll.

```sh
dotnet build DoroElite.csproj -c Release -p:SptRuntime="/path/to/SPT_Runtime"
```

## Install

Stop the server. Copy `bin/Release/net10.0/DoroElite.dll` to `SPT_Runtime/user/mods/DoroElite/` and restart. Look for six `[DoroElite]` lines in the server console. To uninstall, stop the server and remove the mod folder.

Only the mod source is distributed here. SPT assemblies are required locally.
