# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Codezerg.AutoRepo is a C# class library providing a generic repository pattern for LINQ2DB with automatic SQLite schema migration. Entities define the schema — tables are created, columns are added, and types are altered automatically at runtime.

## Build Commands

```bash
dotnet build src/Codezerg.AutoRepo/Codezerg.AutoRepo.csproj
dotnet pack src/Codezerg.AutoRepo/Codezerg.AutoRepo.csproj
```

No solution file exists; reference the .csproj directly. No test project exists yet.

## Architecture

The library has two main subsystems:

**Repository layer** — `Repository<T>` implements `IRepository<T>` providing CRUD operations over LINQ2DB. On first use, it auto-initializes the database schema for entity `T` via the migration system. `EntityMapping<T>` generates LINQ2DB `MappingSchema` from entity classes using reflection (supports `[Table]`, `[Column]`, `[PrimaryKey]`, `[Identity]` attributes). `IdentityProperty<T>` is a static helper that caches the identity property per entity type and exposes `Exists`, `Set`, and `Get` for auto-increment handling during inserts.

**Migration layer** (`Migration/`) — `SchemaManager<T>` orchestrates migration: creates tables if missing, adds new columns, alters column types. `SchemaInspector` reads existing schema via SQLite `PRAGMA table_info`. `SchemaMigrator` executes DDL (`CREATE TABLE`, `ALTER TABLE`). All migration state uses static double-checked locking keyed by connection string for thread safety.

The library is currently **SQLite-specific** (PRAGMA-based schema inspection, SQLite DDL conventions).

## Conventions

- .NET Standard 2.0 (LangVersion latest), nullable reference types enabled, implicit usings enabled
- File-scoped namespaces throughout
- XML doc comments on all public API surfaces
- Single dependency: `linq2db` v5.4.1
