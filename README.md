# MovieTools

A small Windows desktop helper for a personal movie collection that is tracked in an Excel workbook.
The workbook is the source of truth: every film and series has an id there, and MovieTools keeps the
**poster**, **quote** and **playlist** files of the collection in step with those ids.

Built with .NET 10 and WinForms. Personal project, shared as a portfolio piece.

![Posters page](docs/images/posters.png)

## What it does

The collection lives in plain folders next to the workbook:

| Collection | Folder      | File name         |
|------------|-------------|-------------------|
| Posters    | `Posters`   | `NNNN-<id>.jpg`   |
| Quotes     | `Quotes`    | `<id>.md`         |
| Playlists  | `Playlists` | `<id>.m3u8`       |

Ids come from the `🆔` column of the workbook tables `Table_Films` and `Table_Series` and look like
`f_Title_Year` (film) or `s_Title_Year` (series). The workbook itself is personal and is not part of this
repository; the app only reads ids from it.

### Posters

- Reorder and renumber posters through a table (Poster / Before / After / Note); the whole batch is
  validated first and applied all-or-nothing.
- Normalize: converts `.png`, `.jpeg`, `.bmp`, `.tif` to `.jpg`, resizes to the configured size
  (optionally keeping the proportion) and renumbers. Files that cannot be handled are reported
  instead of being touched.
- Status strip: number of posters, how many need resizing, how many need renumbering.

### Playlists

- List of playlists with the number of tracks in each, search, sort by header, open and delete
  (to the Recycle Bin, with a confirmation).
- Track editor: add, remove, move up and down, save. Missing tracks are shown in red; saving checks
  that the file was not changed outside the program.
- Create tab: queue ids that have no playlist yet and create all of them in one step.
- Changing the music folder in Settings offers to repoint existing playlists: only paths under the old
  folder are rewritten, comments and other lines stay untouched.

![Playlists, tracks](docs/images/playlists-tracks.png)

![Playlists, create](docs/images/playlists-create.png)

### Quotes

- List of quote files with the number of quotes in each (one table row with any text is one quote),
  search, sort, open, delete to the Recycle Bin.
- Create tab: add ids that have no quote file, or add all missing ones at once. New files start from a
  Markdown template with a `Localized | Original` table.

![Quotes page](docs/images/quotes.png)

### Unknown

Files that cannot be matched to an id. Pick an id from the list of ids that have no file of that kind
yet (and, for posters, a number); the plan is checked before anything moves: no overwriting, one file
per id, numbers shift only where you asked them to.

![Unknown page](docs/images/unknown.png)

### Repair

When an id is changed in the workbook (a typo fixed, an apostrophe removed), the files keep the old name.
Repair finds the pairs by similarity (same kind and year, edit distance up to 3, at least 80 % similar),
shows the proposed renames, and applies the checked ones. Near matches are highlighted. The last
repair can be undone.

![Repair page](docs/images/repair.png)

## Safety

The app moves and rewrites real files, so it is careful about it:

- Batches of renames and moves are all-or-nothing; if a step fails, the rollback tries to restore every
  file and reports what it could not.
- Files are written through a temporary file and then replaced.
- Deleting always goes to the Recycle Bin and asks first.
- Repair keeps an undo journal; changing the music folder can be repeated if something failed.
- Only one instance can run at a time; unexpected errors are shown in a dialog instead of a crash.

## Known limitations

- Saving a playlist from the track editor drops comment lines such as `#EXTINF`; the app is meant to
  edit playlists it created itself.
- Renumbering can roll back with an error if two posters of one film share a number. Files are never
  left half-renamed.
- EXIF rotation is not applied when resizing images.
- Transparent images get a white background when resized.

## Setup

Requirements: Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download) to build,
.NET 10 Desktop Runtime to run.

```
git clone https://github.com/UladzimirTuteyshy/MovieTools.git
cd MovieTools
dotnet build
dotnet run --project MovieTools.App
```

On the first start open **Settings** and set five paths: the Excel workbook, and the Posters, Playlists,
Music and Quotes folders. They are stored in `%AppData%\MovieTools\settings.json`.

### Single-file build

```
dotnet publish MovieTools.App -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o <output folder>
```

The result is one `MovieTools.App.exe` that needs the .NET 10 Desktop Runtime.

## Project structure

| Project            | Contents                                                                        |
|--------------------|---------------------------------------------------------------------------------|
| `MovieTools.Core`  | All logic, no UI: collections, posters, playlists, quotes, id repair, settings  |
| `MovieTools.App`   | WinForms pages and controls                                                     |
| `MovieTools.Tests` | NUnit tests that mirror the Core folders                                        |

Libraries: [ClosedXML](https://github.com/ClosedXML/ClosedXML) for reading the workbook,
[FontAwesome.Sharp](https://github.com/awesome-inc/FontAwesome.Sharp) for icons, NUnit for tests.

Run the tests:

```
dotnet test
```

The unit tests cover the Core logic. The WinForms pages are checked by hand.
