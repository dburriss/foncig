/// Typed settings: load `appsettings.yaml`, let environment variables override it.
///
/// Run from the repository root:
///   dotnet run --project examples/typed
///   TYPED_Db__Host=db.example.com TYPED_Db__Port=6543 dotnet run --project examples/typed
module Program

open Foncig

type Settings = { Host: string; Port: int; Debug: bool }

let decoder: Decoder<Settings> =
    config {
        let! host = Decode.required "Db:Host"
        and! port = Decode.optional "Db:Port" 5432
        and! debug = Decode.optional "Debug" false
        return { Host = host; Port = port; Debug = debug }
    }

[<EntryPoint>]
let main _ =
    // File: examples/typed/appsettings.yaml. Environment: TYPED_ prefix, `__` separates levels.
    let options =
        { Defaults.options "typed" with
            Directory = Some(Host.pathJoin [ Host.cwd (); "examples"; "typed" ]) }

    let result =
        ConfigBuilder.build (Defaults.builder options)
        |> Result.bind (Decode.run decoder)

    match result with
    | Ok s ->
        printfn "Host=%s Port=%d Debug=%b" s.Host s.Port s.Debug
        0
    | Error errors ->
        for e in errors do
            printfn "error: %s" (ConfigError.describe e)

        1
