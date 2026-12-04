# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

CypresNET_2 is a VB.NET Windows Forms desktop app (`net10.0-windows`) for managing master data (comitentes, proveedores, países, rubros/subrubros, tipos de proyecto) stored in a remote MySQL database (`laprida_cypres`). Code, identifiers, comments, UI text, and commit messages are in Spanish. Keep new code in Spanish to match.

## Commands

```
dotnet build CypresNET_2.vbproj
dotnet run --project CypresNET_2.vbproj
```

There are no tests and no linter, so a clean build is the only automated check. There is no local or test database: running the app reads and writes the shared remote one.

The solution file is `CypresNET_2.slnx` (new XML solution format). Forms are normally edited with the Visual Studio WinForms designer. Don't hand-edit `*.Designer.vb` or `.resx` unless needed, and keep control declarations and the `InitializeComponent` code consistent if you do.

## Architecture

The app uses a simple layered pattern. Adding a new entity usually means touching each layer:

- **`Modelos/`**: plain POCO classes holding entity properties (e.g. `Comitente`, `Proveedor`). Naming is inconsistent: some classes are named after the entity (`Comitente`) and others after the file (`modPaises`). The id property also varies: `Id`, `Id_tipo` (`modProyectoTipo`), `id_subrubro` (`Subrubros`).
- **`Repositorios/`**: one `XxxRepositorio` class per table, containing raw ADO.NET against `MySql.Data.MySqlClient`. List methods return either `List(Of Model)` or `DataTable` (the latter for combo/list binding). `Guardar*` methods insert when `Id = 0` and update otherwise. Inserts generate the new id inside a transaction with `SELECT IFNULL(MAX(id_x),0)+1 ... FOR UPDATE`; the tables do not use auto-increment. `Guardar*` writes the new id back onto the object passed in, which is how the dialogs return it. Catalog repositories also have `ExisteXxx(descripcion, idExcluir)` for the duplicate check that forms run before saving. Tables are prefixed `s_` (`s_comitentes`, `s_paises`, `s_proveedor`, `s_proyecto_tipo`, ...).
- **`Modulos/`** (plus `Forms/mRubros.vb`): VB `Module`s with shared helpers that fill ComboBox or ListBox controls from a repository. For example, `PaisesLlenarCombo(combo, incluirTodos)` sets `DisplayMember="descripcion"` and `ValueMember="id_x"`, and can insert a `"..."` placeholder row with id 0, which means "all".
- **`Forms/`**: the UI. `frm_Main` (the startup form, set in `My Project/Application.myapp`) is a button menu that opens each admin form.
- **Root-level modules**: `m_Conexion.Cadena` is the single connection string used by every repository. It is read from `appsettings.json` (git-ignored, copied next to the `.exe` on build); create it from `appsettings.example.json`. `ApplicationEvents.vb` checks it at startup. `m_Grillas` holds grid helpers (`EliminarFilaGrid`, `InsertarFilaGrid`, and DataGridView cell helpers).

### Admin-form pattern (`frmXxxAdm` / `frmXxxAdmin`)

`frmComitentesAdm` + `frmComitente` is the complete reference implementation. `frmProveedoresAdmin` so far only lists rows and toggles columns: it has no filters, no double-click, and no detail dialog, although `ProveedorRepositorio.GuardarProveedor` already exists.

List screens use a **Syncfusion `GridControl` created in code**, not in the designer:

- `InicializarGrid()` adds the grid to `Me.Controls`, sets `ColCount`, `ColWidths`, and the header texts in row 0.
- Column 1 holds the hidden ID (width 0). Grid indices are 1-based, and row 0 is the header.
- `CargarGrid(lista)` fills the rows from a `List(Of Model)` and alternates row colors via `PintarFila`.
- The text box filters the cached list in memory. The país combo reloads from the repository.
- Double-click opens a detail/edit dialog (e.g. `frmComitente`, which exposes `IdComitente` in and `ComitenteEditado` out). On `DialogResult.OK`, the row is updated or repositioned in place to keep alphabetical order, instead of reloading the whole grid.
- `frmColumnas(grid, fixedColumns)` is a reusable popup for showing and hiding grid columns, matched by header text.

Simple catalog screens (`frmPaises`, `frmRubros`, `frmProyectoTipo`) are opened with `ShowDialog()`. The main admin screens are opened with `Show()`.

The Syncfusion license is registered in `frm_Main_Load`. Any Syncfusion control must be created after that call.

## Gotchas

- The DB credentials live only in the git-ignored `appsettings.json`. Never commit them; reference `m_Conexion.Cadena`. The Syncfusion license key is still hardcoded in `frm_Main.vb`.
- Adding a field means updating the model, both `Obtener*` readers, the INSERT, the UPDATE, and the form. Missing one of them loses data silently.
- Column names differ between tables. The country foreign key is `id_pais` in `s_comitentes` but `pais` in `s_proveedor`. Check the existing SQL instead of guessing.
- `SubrubroRepositorio.ObtenerSubrubroPorId` returns a `Rubros` whose `Id` is the parent `id_rubro`, not the subrubro's id.
- Both `MySql.Data` and `MySqlConnector` are referenced, but the code uses `MySql.Data.MySqlClient`.
- Some repository queries still build SQL by string concatenation (e.g. `ObtenerComitentes`). Use parameters (`@x`) in new code.
- `frmProveedoresAdm.*` at the repo root is a leftover stub. The real form is `Forms/frmProveedoresAdmin.vb`.
- Several team branches exist (`carlos`, `santos`, `detalles`, `proveedores`, `proyectos`, `licitaciones`, etc.) and are merged into `main`.
