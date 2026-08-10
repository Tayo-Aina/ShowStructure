# Show Folder Creator

A small C#/.NET 9 (WinForms) tool that creates the classic TV-show folder skeleton — one folder for the show with `Season 01`, `Season 02`, ... inside — so your downloaded shows stay organized.

## How to run

**Option A — batch file**

Double-click `RunShowCreator.bat`.

**Option B — .NET CLI**

```
dotnet run
```

> Requires the .NET 9 SDK (target framework `net9.0-windows`).

## Usage

1. Pick the base folder where the show folder should be created.
2. Type the show name.
3. Tell it how many seasons to create, using one of these formats:
   - a range: `5` → creates Seasons 01–05
   - exact seasons: `3,6,9` → creates Seasons 03, 06, 09
   - a single season: `5 only` → creates just Season 05

Folders are created as `Season NN` (zero-padded). Existing folders are left untouched.

## Project structure

```
Program.cs                      entry point + all logic
ShowFolderCreatorApp.csproj     project file (net9.0-windows, WinForms)
RunShowCreator.bat              launcher script
```

## Build

```
dotnet build
```
