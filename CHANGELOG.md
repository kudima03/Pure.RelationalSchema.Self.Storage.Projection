# Changelog

All notable changes to Pure.RelationalSchema.Self.Storage.Projection are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.7.0.0] — 2026-12-21

### Changed

- **Breaking:** `SchemaProjection` writes the column order. A row of `tables_to_columns` and of `indexes_to_columns` carries the `position` (from 0) of the column in its table or index, and the two foreign key link tables are replaced by one `foreign_keys_to_columns` table with one row per column pair (`position`, `referencing_column_uuid`, `referenced_column_uuid`), as defined by Pure.RelationalSchema.Self.Schema 0.1.0-preview.7.0.0. Data written by 0.1.0-preview.6.x does not fit Self.Schema 0.1.0-preview.7.0.0 and is not converted: create the storage again from the new self-schema and re-project the schemas.
- **Breaking:** foreign keys that differ only in the order of their column pairs (`child(x, y) -> parent(a, b)` and `child(y, x) -> parent(b, a)`) are now two foreign keys, as `ForeignKeyHash` of Pure.RelationalSchema.HashCodes 4.0.0 hashes the columns in order. Before, the projection merged them and kept the order of the first one.
- **Breaking:** enumerating `SchemaProjection` throws `ArgumentException` before it yields anything when a foreign key has different numbers of referencing and referenced columns. Before, the extra columns of the longer list were silently dropped.
- **Breaking:** `Equals` of `SchemaProjection` and `SchemaEntityProjection` throws `NotSupportedException`, as `GetHashCode` and `ToString` already do. The rows and cells the projection produces now throw from `Equals`, `GetHashCode` and `ToString` too.
- `SchemaProjection` uses `IndexHash` and `ForeignKeyHash` directly; the local `OrderedIndexHash` and `PairedForeignKeyHash` are removed. The hashes were only used to deduplicate rows in memory; no stored value depends on them.
- The link rows of a table's columns are emitted once per stored table, as for indexes and foreign keys, so two tables with the same hash no longer give a duplicate (`table_uuid`, `position`) pair.
- Updated `Pure.Collections.Generic` to 0.1.0-preview.4.0.0, `Pure.Primitives` to 4.1.0, `Pure.Primitives.String.Operations` to 2.0.0, `Pure.RelationalSchema.HashCodes` to 4.0.0, `Pure.RelationalSchema.Self.Schema` to 0.1.0-preview.7.0.0, `Pure.RelationalSchema.Storage` to 0.1.0-preview.9.0.0 and `Pure.RelationalSchema.Storage.HashCodes` to 0.1.0-preview.3.0.0.

### Fixed

- The README links its dependencies to the versions the package uses.

## [0.1.0-preview.6.4.1] — 2026-12-12

### Fixed

- `SchemaProjection` no longer merges indexes that differ only in column order, or foreign keys that pair the same columns differently. Each is now a separate row with its own link rows (#184).
- `SchemaProjection` no longer emits duplicate link rows for a foreign key that is listed more than once in a schema (#184).
- The README license badge now links to the existing `LICENSE` file (#185).

## [0.1.0-preview.6.4.0] — 2026-11-11

### Added

- .NET 11 (`net11.0`) target framework support.

### Changed

- Updated `Pure.Collections.Generic` from 0.1.0-preview.3.0.0 to 0.1.0-preview.3.1.0.
- Updated `Pure.Primitives` from 3.7.0 to 3.8.0.
- Updated `Pure.Primitives.String.Operations` from 1.7.0 to 1.8.0.
- Updated `Pure.RelationalSchema.HashCodes` from 3.3.0 to 3.4.0.
- Updated `Pure.RelationalSchema.Self.Schema` from 0.1.0-preview.6.1.0 to 0.1.0-preview.6.2.0.
- Updated `Pure.RelationalSchema.Storage` from 0.1.0-preview.8.0.0 to 0.1.0-preview.8.1.0.
- Updated `Pure.RelationalSchema.Storage.HashCodes` from 0.1.0-preview.2.2.0 to 0.1.0-preview.2.3.0.

## [0.1.0-preview.6.3.1] — 2026-11-05

### Fixed

- `SchemaProjection` no longer emits duplicate `indexes_to_columns` rows when several tables share a structurally identical index (#172).

## [0.1.0-preview.6.3.0] — 2026-10-23

### Changed

- Updated `Pure.Primitives.String.Operations` from 1.6.0 to 1.7.0.
- Updated `Pure.RelationalSchema.Self.Schema` from 0.1.0-preview.6.0.2 to 0.1.0-preview.6.1.0.

## [0.1.0-preview.6.2.0] — 2026-10-22

### Changed

- Updated `Pure.Primitives.String.Operations` from 1.5.1 to 1.6.0.

## [0.1.0-preview.6.1.0] — 2026-10-22

### Changed

- Updated `Pure.Primitives` from 3.6.5 to 3.7.0.
- The package now includes `README.md`.
- Assembly and file versions are now stamped from the release tag.

## [0.1.0-preview.6.0.5] — 2026-08-06

- Maintenance release: dependency and build updates.

## [0.1.0-preview.6.0.4] — 2026-08-04

- Maintenance release: dependency and build updates.

## [0.1.0-preview.6.0.2] — 2026-06-25

- Maintenance release: dependency and build updates.

## [0.1.0-preview.6.0.1] — 2026-06-07

- Maintenance release: dependency and build updates.

## [0.1.0-preview.6.0.0] — 2026-05-28

- Maintenance release: dependency and build updates.

## [0.1.0-preview.5.0.2] — 2026-05-20

- Maintenance release: dependency and build updates.

## [0.1.0-preview.5.0.1] — 2026-03-16

- Maintenance release: dependency and build updates.

## [0.1.0-preview.5.0.0] — 2026-03-16

### Added

- Multi-targeting: the package now also targets `net8.0` and `net10.0`, in
  addition to `net9.0`.
- `SchemaEntityProjection` gained two new public constructors —
  `SchemaEntityProjection(IString name)` and
  `SchemaEntityProjection(IString name, IEnumerable<IColumn> columns)` — for
  building a schema row directly from a name, alongside the existing
  `SchemaEntityProjection(ISchema schema)`.

### Fixed

- Projected rows for columns, column types, indexes, foreign keys, and tables
  now include a UUID primary-key cell, matching the identity cell already
  produced for the schema row.

## [0.1.0-preview.4.0.0] — 2025-11-15

### Removed

- **Breaking:** `CellSwitch<TSelector>` is now internal (previously public).
- **Breaking:** the public constructor
  `SchemaEntityProjection(ISchema entity, IEnumerable<IColumn> columns)` was
  removed; only `SchemaEntityProjection(ISchema entity)` remains public.

## [0.1.0-preview.3.1.0] — 2025-11-10

### Added

- `SchemaEntityProjection` is now public (previously internal), so schema
  rows can be constructed and consumed directly.

## [0.1.0-preview.3.0.0] — 2025-11-04

- Maintenance release: dependency and build updates.

## [0.1.0-preview.2.0.0] — 2025-11-03

- Maintenance release: dependency and build updates.

## [0.1.0-preview.1.0.1] — 2025-11-03

- Maintenance release: dependency and build updates.

## [0.1.0-preview.1.0.0] — 2025-10-30

### Added

- `SchemaProjection` now also emits `IndexesToColumnsTable` and
  `SchemasToForeignKeysTable` groupings, completing coverage of the schema's
  join tables (13 table groupings in total).

## [0.1.0-preview.0.1.0] — 2025-10-21

### Added

- Initial release. `SchemaProjection(ISchema)` projects a relational schema
  into `IEnumerable<IGrouping<ITable, IRow>>`, covering columns, column
  types, tables, indexes, foreign keys, schemas, and their join tables, so
  the schema can be inserted into storage defined by
  `Pure.RelationalSchema.Self.Schema`.
