# Code Style

These rules are part of the deliverable. The reviewer should be able to read the code without a comment explaining it.

## Non-negotiables

- **No comments in C#.** No `//`, no `/* */`, no XML doc comments. If a line needs a comment, the name is wrong or the method is doing too much. Generated EF Core migration files are exempt; do not hand-edit them.
- **No comments in JavaScript, CSS, or HTML.** Use names and structure instead.
- **Small classes.** One responsibility per class. If a class needs "and" to describe it, split it.
- **Small methods.** Guard clauses first, then the happy path. Extract parsing, mapping, and formatting into named methods.
- **Names carry the intent.** `remainingBtc`, `totalEur`, `isFullyFilled`, `snapshotAcquiredAtUtc` — not `r`, `total`, `flag`, `data`.
- **No abbreviations** except domain-standard ones (`Btc`, `Eur`, `Bid`, `Ask`, `Api`, `Db`, `Hub`).
- **No regions, no `#pragma warning disable`, no dead code, no commented-out code.**
- **No service locator.** Constructor injection only.
- **No `double` or `float` for money or BTC.** `decimal` everywhere in the domain.
- **No silent catches.** Either handle the failure with a named outcome or let the caller decide.

## Backend shape

- File-scoped namespaces.
- Nullable reference types enabled; no `!` unless the invariant is enforced in the same method.
- Records for immutable data, classes for behaviour.
- Async methods end with `Async` and accept a `CancellationToken`.
- One public type per file; nested private types only when tiny.
- Endpoint files contain route registration and response mapping calls only. Response records and their mappers live in `Contracts/`; business logic lives in services.
- Parsing is separate from HTTP. Persistence is separate from parsing. Quote calculation is pure.
- Target file length: under ~150 lines. If a file grows past that, extract a collaborator.

## C# naming

| Item | Convention | Example |
|---|---|---|
| Project / assembly | PascalCase | `BsgOrderBook.Web` |
| Namespace | PascalCase, matches folder | `BsgOrderBook.Web.Services` |
| File name | PascalCase, matches type | `OrderBookSnapshot.cs` |
| Class / record / struct | PascalCase | `OrderBookCache` |
| Interface | `I` + PascalCase | `IBitstampClient` |
| Enum / enum value | PascalCase | `FeedStatus.Live` |
| Method / property / event | PascalCase | `GetRawOrderBookAsync` |
| Async method | PascalCase + `Async` | `IngestAsync` |
| Private instance field | `_camelCase` | `_current` |
| Private static field | `s_camelCase` | `s_defaultOptions` |
| Constant | PascalCase | `DefaultPublishIntervalSeconds` |
| Parameter / local | camelCase | `requestedBtc` |
| Type parameter | `T` / `TResult` | `TResult` |
| Boolean | `Is` / `Has` / `Can` | `IsFullyFilled` |
| Acronyms 3+ letters | PascalCase | `Btc`, `Eur`, `Http`, `Json`, `Api` |
| Test method | Method_Scenario_Expected | `Calculate_SpansMultipleAskLevels_ReturnsWeightedTotal` |

Files are PascalCase in C#, unlike the kebab-case React files.

## Frontend shape

- Vite + React + TypeScript. No router, no state library, no component library.
- Tailwind CSS 4 through `@tailwindcss/vite`. Utilities live in TSX; no hand-written CSS.
- **Every source file is kebab-case:** `depth-chart.tsx`, `quote-panel.tsx`, `use-order-book-feed.ts`, `order-book.ts`.
- Exported React components and hooks stay PascalCase/camelCase: `DepthChart`, `useOrderBookFeed`.
- One component or hook per file. Named exports. Props types named `<Component>Props`.
- Code is sliced by page section under `src/features/<section>/`. Tests sit next to the source they cover. Shared code lives under `src/shared/`; features do not import each other.
- Components render; hooks fetch and own state; `shared/lib/` is pure functions and the typed fetch wrapper. No fetching inside presentational components.
- `app.tsx` owns the latest snapshot and wires features together. No other shared mutable state.
- No `any`. Use `unknown` plus a small type guard when a response crosses the API boundary.
- Every `useEffect` that subscribes or fetches returns a cleanup function.
- Every fetch has an `AbortController` or an explicit reason not to.
- No `dangerouslySetInnerHTML` for exchange-provided values.
- Use stable keys in lists (`snapshot.id`, not array index).
- Functions under ~40 lines; components under ~120 lines. Extract `QuoteSummary`, `FeedStatus`, `StatusPill`.
- No `useMemo`/`useCallback` by default. Add them only when a measured render problem exists.
- Formatting lives in `shared/lib/format.ts`; depth series math lives in `features/market-depth/depth-series.ts`. Both are unit tested with Vitest.
- Imports ordered: React, libraries, local modules, `index.css`. No path aliases unless the Vite config defines them.
- **ESLint and Prettier are mandatory.** `npm run lint` must exit 0 with zero warnings (`eslint . --max-warnings 0`). `npm run format:check` must pass.
- No `eslint-disable` comments. Fix the code or the rule.
- Small components: one reason to render. If a component grows past ~120 lines, split it.

## Styling shape

- Tailwind utilities only. `src/index.css` contains `@import 'tailwindcss';` and nothing else.
- No `tailwind.config.js`; Tailwind 4 is configured in the Vite plugin.
- Use the default palette: `slate`, `emerald`, `red`, `amber`, `sky`.
- Responsive prefixes (`sm:`, `md:`, `lg:`) instead of media-query CSS.
- No `!important`, no inline styles, no CSS modules, no styled-components.
- Use `h-[520px]` only for the chart container; prefer Tailwind spacing utilities elsewhere.
- Keep class strings readable: extract repeated combinations into small components, not a CSS file.

## Formatting

- **C#:** `dotnet format` with the root `.editorconfig`. CI/final check runs `dotnet format --verify-no-changes`.
- **TypeScript/TSX/CSS/JSON:** Prettier. `npm run format:check` must pass.
- `.editorconfig` owns C# whitespace, file-scoped namespaces, System using order, and final newlines.
- Prettier owns frontend quotes, semicolons, trailing commas, indentation (four spaces), and line width.
- Never mix formatters. Do not hand-format around the tools.
- Formatting is not a separate feature commit after the first setup; format as you go.

## Tests

- Names describe behaviour:
  - `Calculate_SpansMultipleAskLevels_ReturnsWeightedTotal`
  - `Parse_UnsortedLevels_SortsBidsDescendingAndAsksAscending`
  - `RecordAsync_StoresRawPayloadAndAcquisitionTime`
  - `buildDepthSeries_LimitsEachSideAndAccumulatesAmounts`
- One assertion theme per test. `Theory` for input tables.
- No network, no real clock, no real filesystem in unit tests.
- Test data builders live in the test project, not in production code.
- Frontend tests use Vitest for pure logic. React Testing Library only if a component test earns its keep.

## Commit hygiene

- No generated code, no build output, no `node_modules/`, no `wwwroot/`, no database files.
- No formatting-only commits unless they are the entire task.
- No reformatting unrelated files in a feature commit.
- `dotnet format --verify-no-changes`, `npm run lint`, and `npm run format:check` should pass before the final commit.
