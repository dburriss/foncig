# Examples

- `typed/`: loads `appsettings.yaml` into a typed record; `TYPED_` environment variables override it.
- `bykey/`: the same file, but values are fetched by key (`Config.get`, `Config.readOr`); `BYKEY_` variables override it.
- `dotnet/`, `fable/node/`, `fable/python/`: one fuller program (`shared/Example.fs`) on each target.

```bash
dotnet run --project examples/typed
TYPED_Db__Port=6543 dotnet run --project examples/typed
BYKEY_Db__Host=db.example.com dotnet run --project examples/bykey
```

## Layered example on each target

The same program (`shared/Example.fs`) on each target: layered YAML (`config/`), environment variables and
command-line arguments, then the typed settings and `explain` for a few keys. Run from the repository root.

```bash
export FNEX_ENVIRONMENT=Production FNEX__Db__Port=9999

# .NET
dotnet run --project examples/dotnet -- --Db:Host=cli -d

# Node / Bun (Fable JS)
dotnet tool restore
dotnet fable examples/fable/node --lang js -o examples/fable/node/out-js
bun examples/fable/node/out-js/Program.js --Db:Host=cli -d      # or: node examples/fable/node/out-js/Program.js ...

# Python (Fable Python, Python 3.12+)
dotnet fable examples/fable/python --lang python -o examples/fable/python/out-python
python3 -m venv .venv && .venv/bin/pip install fable-library==5.21.0
.venv/bin/python examples/fable/python/out-python/program.py --Db:Host=cli -d
```

Layers, lowest first: the `defaults` record, `appsettings.yaml`, `appsettings.Production.yaml`
(because `FNEX_ENVIRONMENT=Production`), `~/.fnex/config.*`, `FNEX__*` variables, the command line.
`Tags` is replaced (not merged by index) by the production file: the default list policy is `Replace`.
