# SPT.NoInsurance

Client mod for **SPT 5.0** that skips the insurance screen when you queue for a raid as a PMC.

Port of [vibrantrida/no-insurance](https://gitlab.com/vibrantrida/no-insurance) (0BSD), updated for SPT 5.0's IL2CPP client.

## Install

Drop `NoInsurance.dll` into `<SPT>/BepInEx/plugins/NoInsurance/`.

## What changed in the SPT 5.0 port

- The insurance step now lives on `MatchmakerOperation.ShowMatchmakerInsuranceScreen`.
- The port prefixes that method and jumps straight to `ShowMatchmakerAcceptScreen`, which is the insurance screen's Next handler. `RaidMode` is left untouched, so group/Fika logic is unaffected.
- Insure from the stash as usual; this only removes the pre-raid insurance screen.

## Build

Requires the .NET 10 SDK and an SPT 5.0 install.

```sh
dotnet build -c Release -p:GameDir="D:\SPT_5.0"
# add -p:DeployToGame=true to copy the DLL into BepInEx/plugins/NoInsurance
```

## License

[0BSD](LICENSE.md), same as the original.
