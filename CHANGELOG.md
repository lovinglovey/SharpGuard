# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-12-29

### Added

- `Result` / `Result<TValue>` — a lightweight result type for expected failure paths,
  with `Map`, `Bind`, `Tap`, `ValueOr`, `TryGetValue` and `TryGetError`.
- `Error` — a structured error carrying a stable machine-readable code, a human-readable
  message and optional structured metadata.
- `ValidationError` — aggregates multiple validation failures behind a single error.
- `Guard` — guard clauses for argument validation (`NotNull`, `NotNullOrWhiteSpace`,
  `NotLessThan`, `GreaterThan`, `InRange`, `NotEmpty`, `IsDefined`).
- `Unit` — a single-value type for expressing success without a meaningful payload.
