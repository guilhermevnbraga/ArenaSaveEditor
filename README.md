# ArenaSaveEditor

[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D6)](https://github.com/)

A free, open-source save editor for **The Elder Scrolls: Arena** (1994), built with
.NET 8 and WPF. ArenaSaveEditor reads and writes `SAVEENGN.NN` files directly,
letting you tweak items without touching a hex editor.

> **Fan project.** Not affiliated with or endorsed by Bethesda Softworks / ZeniMax
> Media. *The Elder Scrolls: Arena* is a trademark of its respective owner.

## Status

🚧 Early development. The first milestone — editing items dropped on the ground —
is implemented and working. Character stats, inventory, and gold editing are
planned next (see [Roadmap](#roadmap)).

## Features

- **Open a `SAVEENGN.NN` save** and list every item record found on the ground.
- **Edit weapon type, material, current/max condition, and inspect value & file
  offset** through a normal UI — no manual byte editing required.
- **Safe by design:**
  - An automatic timestamped `.bak` backup is created before every write.
  - Saves are written strictly in-place; the file size never changes.
  - Edits are validated as you type (e.g. current condition can never exceed
    the maximum).

## Getting started

### Prerequisites

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer)

### Build & run

```bash
git clone https://github.com/guilhermevnbraga/ArenaSaveEditor.git
cd ArenaSaveEditor
dotnet run
```

Or open `ArenaSaveEditor.slnx` in Visual Studio 2022+ and press <kbd>F5</kbd>.

### Usage

1. Click **Abrir Save (SAVEENGN.NN)** and select your save file.
2. Select an item from the **Itens no Chão** list to edit it.
3. Click **Salvar Alterações** to write your changes back. A `.bak` copy of the
   original file is created automatically alongside it first.

## Project structure

```
ArenaSaveEditor/
├── Models/        # Binary structures and enums mapped to the save file format
├── ViewModels/     # Presentation/state logic (MVVM, CommunityToolkit.Mvvm)
├── Views/          # WPF XAML views
├── Services/       # File I/O, backups, and native dialogs
└── Converters/      # WPF value converters used by the views
```

The architecture follows a strict MVVM separation: the `Models` layer never
touches the UI, `ViewModels` never touch the file system or `System.Windows`
APIs directly (those live in `Services`), and `Views` carry no logic beyond
`InitializeComponent()`.

## Roadmap

- [x] Ground item array editor (`0x2F3F+`)
- [ ] Character attributes / level / experience
- [ ] Gold
- [ ] Inventory (volatile block)
- [ ] Spellbook

## Contributing

Issues and pull requests are welcome. If you've reverse-engineered a new save
offset or item type, opening an issue with your findings is just as valuable
as code.

## Acknowledgments

- [OpenTESArena](https://github.com/afritz1/OpenTESArena) — open-source
  reimplementation of the Arena engine, a great reference for data structures.
- [UESP](https://en.uesp.net/wiki/Arena:Arena) — weapon, armor, and material
  reference data for *The Elder Scrolls: Arena*.

## License

Released under the [MIT License](LICENSE).
