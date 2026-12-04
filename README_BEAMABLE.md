# Beamable CLI

---

## Requirements     

Make sure you have the following installed:

- Docker [(Download)](https://docs.docker.com/desktop/setup/install/windows-install/)

---

## Setup

```powershell
dotnet tool install --global Beamable.Tools
dotnet beam init (if fresh)
dotnet beam login
dotnet beam config
dotnet tool update beamable.tools -g
```

---

## Creating a microservice

```powershell
dotnet beam project new service <ServiceName>

# Example:
dotnet beam project new service MigrateMicroService
```

---

## Building & deploying

```powershell
dotnet build
dotnet clean
dotnet restore
dotnet build
dotnet beam deploy release --comment "<description of the change>"
```

---

## Setting up content

For a fresh realm, create the local `global` manifest and pull the realm's existing global content:

```powershell
dotnet beam content new-manifest global
dotnet beam content sync --manifest-ids global --sync-created --sync-modified --sync-conflicts --sync-deleted
```

If `dotnet beam content list-manifests` already shows `global` under `localManifests`, skip `new-manifest`.

Publish the local `global` manifest to the realm's public content manifest:

```powershell
dotnet beam content publish --manifest-ids global
```

Verify the result:

```powershell
dotnet beam content list-manifests
dotnet beam content status --show-up-to-date
```

The live public manifest can also be checked at:

```text
https://api.beamable.com/basic/content/manifest/public?cid=<CID>&pid=<PID>
```

## Commerce Configuration
Upload the contents of catalog.json into Commerce Configuration.