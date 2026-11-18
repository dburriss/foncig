/// Values fetched by key, no decoder or record: load `appsettings.yaml`, let environment variables override it.
///
/// Run from the repository root:
///   dotnet run --project examples/bykey
///   BYKEY_Db__Host=db.example.com BYKEY_Db__Port=6543 dotnet run --project examples/bykey
module Program

open Foncig

[<EntryPoint>]
let main _ =
    let options =
        { Defaults.options "bykey" with
            Directory = Some(Host.pathJoin [ Host.cwd (); "examples"; "bykey" ]) }

    match ConfigBuilder.build (Defaults.builder options) with
    | Error errors ->
        for e in errors do
            printfn "error: %s" (ConfigError.describe e)

        1
    | Ok cfg ->
        // Strings: `get` with a fallback, `tryGet` for an option, `require` for a Result.
        printfn "Db:Host  = %s" (Config.get cfg "Db:Host" "unset")
        printfn "Db:User  = %A" (Config.tryGet cfg "Db:User")

        // Typed reads: Result<'a, ConfigError>, so a bad value is an error, not an exception.
        match Config.readOr Readers.int 5432 cfg "Db:Port", Config.readOr Readers.bool false cfg "Debug" with
        | Ok port, Ok debug ->
            printfn "Db:Port  = %d" port
            printfn "Debug    = %b" debug
            0
        | a, b ->
            for r in [ a |> Result.map ignore; b |> Result.map ignore ] do
                match r with
                | Error e -> printfn "error: %s" (ConfigError.describe e)
                | Ok() -> ()

            1
