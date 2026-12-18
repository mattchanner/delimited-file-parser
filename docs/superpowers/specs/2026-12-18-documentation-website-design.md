# DelimitedFileParser documentation website and README: design

Date: 2026-12-18. Status: awaiting approval.

## Intent

DelimitedFileParser 2.0 (PR #1) is a substantial rewrite, and its only documentation is a long README. Matt wants:

1. **A good README** that presents the library well on GitHub and NuGet (the README is packed into the NuGet package).
2. **A more detailed documentation website hosted on GitHub Pages**, in the same family as his other projects,
   [EasyPeasy](https://mattchanner.github.io/EasyPeasy/) and [Widgt](https://mattchanner.github.io/widgt/), and **fun and
   playful like EasyPeasy's**.

The local clones in the sibling folders `../easypeasy` and `../widgt` are the reference implementations. Where this
document says "as in EasyPeasy" or "as in Widgt", copy their approach and adapt it.

## Goals

- A landing page someone deciding on a CSV library enjoys and understands in under a minute: what it does, a hands-on
  demo, and how to install it.
- A guide that covers everything the current README does, in more depth, split into focused pages.
- An API reference generated from the XML doc comments, so it can't fall out of step with the code.
- Built and published automatically from `master` by GitHub Actions. Pull requests build the site without publishing.
- A README in the EasyPeasy/Widgt style that links into the site.

## Non-goals

- A live, in-browser parser (Blazor/WebAssembly or a JavaScript port). The demo shows results produced by the real
  library at build time instead.
- Versioned docs (1.x and 2.x side by side). The site documents 2.x; 1.x users get the migration page.
- A custom domain, analytics, or a blog/changelog page.

## Anti-goals (would make this a failure even if it works)

- A demo or guide example that shows behaviour the library doesn't actually have.
- Generic, templated look-alike of every other docs site; or a copy of EasyPeasy's look with the colours swapped.
- Playfulness that costs accessibility: the site must keep keyboard access, visible focus, WCAG AA contrast, and
  respect `prefers-reduced-motion`.
- A README so slimmed down that NuGet users (who never see the website) can't get started from it.

## Constraints

- **.NET 10**, SDK pinned by `global.json`, **warnings as errors**, CSharpier on pre-commit (Husky.Net). Anything new
  in C# must build clean and be formatted.
- **Tooling as in the siblings:** DocFX 2.82.0 as a local dotnet tool (`.config/dotnet-tools.json`), the `modern`
  template plus a custom `docs/template/public/main.css` and `main.js`.
- **No JavaScript build step** for the landing page: plain HTML, CSS and a small vanilla JS file, as in EasyPeasy.
- **Logo:** `logo/logo.svg` (web) is already in the repo. Palette from it: tile violet `#512BD4`, white, lilac
  `#A58BF5`.
- **Branching:** work on the `docs-website` branch, created from `modernize-parser`. The site documents the 2.0 API,
  which reaches `master` only when PR #1 merges. Open the PR after #1 is merged (or based on `modernize-parser` if #1
  is still open, retargeted after it merges).
- **GitHub Pages is not yet enabled** on the repository. Its Source must be set to "GitHub Actions" (Settings > Pages,
  or `gh api -X POST repos/mattchanner/delimited-file-parser/pages -f build_type=workflow`). Ask Matt before
  changing the setting.
- **Release timing (Matt's decision):** the site goes live at the same time as 2.0.0 is published to NuGet (today only
  1.0.0 is there). All copy describes 2.0 as the current release, with a plain `dotnet add package
  DelimitedFileParser` and no prerelease or "coming soon" wording. Matt merges the docs PR when he publishes the
  package; publishing to NuGet (API key, release workflow) is out of scope here.
- The site URL will be `https://mattchanner.github.io/delimited-file-parser/`, with docs under `/docs/`.

## Approaches considered

1. **DocFX guide and API reference plus a hand-built landing page, published by one workflow (chosen).** Matches
   EasyPeasy and Widgt, reuses their workflow and theming, and generates the API reference from XML comments.
2. **DocFX on its own**, using its generated home page. Less work, but no landing page or demo, and doesn't match the
   sibling projects.
3. **A JavaScript static site generator** (VitePress/Docusaurus). Attractive pages, but loses the generated API
   reference, which is the main thing a .NET library gets from DocFX.

Matt chose approach 1, and asked for the site to be fun and playful like EasyPeasy's.

## Design

### Repository layout

```
site/                       landing page (hand-written)
  index.html
  styles.css
  app.js                    demo, copy button, small animations
  assets/                   logo.svg copied in by the workflow; og.png (see "Left to the builder")
docs/                       DocFX
  docfx.json
  filterConfig.yml          excludes nothing yet; present for parity with the siblings
  index.md                  docs home: "start here / go further / reference" links, as in Widgt
  toc.yml                   Home (landing page), Guide, API reference
  guide/*.md + guide/toc.yml
  api/index.md (+ generated, git-ignored *.yml)
  template/public/main.css, main.js
  superpowers/              design docs; must be excluded from the DocFX build
samples/SiteDemo/           console app that produces the demo data (see "The demo")
.github/workflows/pages.yml
```

Add to `.gitignore`: `docs/_site/`, `docs/api/*.yml`, `docs/api/.manifest`, `/_site/` (as in the siblings).

### Look and feel (both the landing page and the DocFX theme)

The logo is a violet tile holding a little table, with lilac dots where the delimiters go. The playful theme leans on
that: **things get sliced at the dots and land as tidy rows**.

- **Palette:** named after the parts of a file, in CSS custom properties, as EasyPeasy names its colours after the pea:
  `--tile` `#512BD4` (brand, buttons, code panel tint), `--dot` `#A58BF5` (delimiter highlights), a light lavender page
  (`--paper`, e.g. `#F6F3FF`), an alternate section shade, a deep ink for text, a dark violet code panel (`--panel`),
  plus two signal colours for results: a green for rows that parsed and a coral/red for field errors. Every text and
  colour pair meets WCAG AA.
- **Type:** a characterful display face for headings, a highly legible body face, and a monospace face for code and
  CSV, loaded from Google Fonts with `display=swap` (as the siblings do). My call: **Bricolage Grotesque** (headings),
  **Atkinson Hyperlegible** (body), **JetBrains Mono** (code).
- **Motifs:** delimiters rendered as lilac dots or chips in CSV samples; the logo shown big and slightly tilted in the
  hero (as EasyPeasy's mascot is); result cards that "drop in" one after another (EasyPeasy's `drop-in` animation) and
  shake once when they hold an error. All motion is disabled under `prefers-reduced-motion`.
- **DocFX theme:** as Widgt's `main.css`, recoloured and re-fonted to the above: the same Bootstrap variable overrides
  for light and dark mode, headings in the display face, a code panel in `--panel` in both modes with a hand-set
  highlight.js palette that passes AA, a header rule in the brand colours, ruled tables. `main.js` adds the GitHub icon
  link.

### Landing page (`site/index.html`)

Sections, top to bottom (text sketch; copy is indicative):

```
[logo] DelimitedFileParser            Try it   Get started   Docs   API   GitHub
------------------------------------------------------------------------------------
 Rows in.                                         ┌──────────────┐
 Objects out.                                     │  (logo, big, │
 Map CSV and other delimited files onto your      │   tilted)    │
 C# classes with attributes. Every row comes      └──────────────┘
 back with its object and any errors, so one
 bad value never sinks the whole file.
 [ dotnet add package DelimitedFileParser  (Copy) ]
 [Get started]  Source on GitHub
 .NET 10 / MIT licensed / No dependencies
------------------------------------------------------------------------------------
 TRY IT: Feed it a file
 [Tidy] [O'Brien] [A bad number] [Short row] [Quotes and new lines] [European]
 ┌ animals.csv ───────────────┐    ┌ What your code gets ─────────────────┐
 │ Name • Genus • Weight      │    │ ✓ line 2  Animal { Name = "Cheetah", │
 │ Cheetah • Acinonyx • 50.0  │ →  │            Weight = 50.0 }           │
 │ Cow • Bos • lots           │    │ ✗ line 3  Weight: Decimal field      │
 └────────────────────────────┘    │   conversion failed, value was lots  │
   (the record class, collapsible) └──────────────────────────────────────┘
------------------------------------------------------------------------------------
 One bad value doesn't sink the file
 (short explanation + a ParsedRowResult with FieldErrors, styled like EasyPeasy's
  diagnostic panel; contrast with exceptions only for whole-file problems)
------------------------------------------------------------------------------------
 What else it does    (feature list, each linking to its guide page)
   Real CSV quoting · Validation you can extend · Your culture or theirs ·
   Async and streaming · Example files for your users · Reuse one parser everywhere
------------------------------------------------------------------------------------
 Get started   (three numbered steps with code: describe a row, build a parser, read rows)
------------------------------------------------------------------------------------
 footer: logo, MIT, links (Docs, API, GitHub, NuGet)
```

The page links to the docs with relative URLs (`docs/guide/...`) so it works under the `/delimited-file-parser/`
base path. Include `meta description`, Open Graph tags, `theme-color` and the SVG favicon, as in the siblings.

### The demo

- **Scenarios** (my call; the builder may refine the data, but each must show what its name promises):
  1. *Tidy*: a clean animals file, all rows succeed.
  2. *O'Brien*: unquoted apostrophes and inch marks read as written.
  3. *A bad number*: one row has a conversion error; the other rows still succeed.
  4. *Short row*: a row missing a required field.
  5. *Quotes and new lines*: quoted fields with delimiters, doubled quotes and a line break; line numbers stay right.
  6. *European*: `;` delimiter and `de-DE` decimals and dates via `[FieldDelimiter]` and `[Culture]`.
- Each scenario shows: the CSV (delimiters highlighted as dots, quoted regions tinted), the record class (collapsed by
  default, expandable), and the results: one card per row with line number, success or errors, and the mapped object.
- **Accuracy:** a console project, `samples/SiteDemo`, references the library, defines the scenarios (CSV text and
  record types) in C#, parses each with the real parser and writes `demo.json` (CSV text, record class source as a
  display string, and per row: line number, success, the object's property values, field errors). The page fetches
  `demo.json` and renders it.
  - The Pages workflow runs it: `dotnet run --project samples/SiteDemo -c Release -- _site/demo.json`.
  - For local preview, the same command writing to `site/demo.json`; `site/demo.json` is git-ignored.
  - `samples/SiteDemo` is added to the solution so CI builds it (warnings as errors, CSharpier).
- The record class source shown on the page must match the class used. Simplest: keep each scenario's record class
  source as a C# raw string in SiteDemo and also compile it (e.g. the scenario type holds both the `Type` and the
  display source, with a unit-style check in SiteDemo or the test project that the displayed property names match the
  type's). The builder may choose another way that guarantees the match.
- Without JavaScript, the section shows a static fallback (the *A bad number* scenario rendered into the HTML).
- Accessible: scenario buttons are a labelled group with `aria-pressed`; results region is `aria-live="polite"`.

### Guide (`docs/guide/`)

Split and expand the current README. Every code sample must compile against 2.0 and match real behaviour; where a page
shows output, take it from running the code. My call on how: the builder checks each page's samples in a throwaway
project (in the scratchpad, not committed) before finishing the page; keeping snippets compiled in CI is out of scope.

| Page | Covers |
| --- | --- |
| Getting started | install, describe a row, build a parser, read rows, handle errors; links onward |
| Mapping records | which properties are mapped, `[ColumnName]`, `[IgnoreField]`, `[RequiredField]`, header matching rules, duplicate columns, `[ColumnOrder]` |
| Types and conversions | supported types, nullable vs non-nullable and empty values, `[FieldConverter]` (Date, DateTime, Guid, display format), culture (`[Culture]`, `WithCulture`, default) |
| Validation | when validators run (non-empty values, before conversion), `[RequiredField]`, `[NumericValidator]`, `[RegexValidator]` (anchoring, `IgnorePatternWhitespace`), `[AllowedValues]`, writing a custom validator with `FieldValidationContext` |
| File format | delimiters (`[FieldDelimiter]`, `WithDelimiter`, TSV), quoting rules (RFC 4180, start-of-field, doubled quotes, multi-line, trimming), `[QuoteCharacter]`/`WithQuoteCharacter(null)`, line endings, blank and all-empty rows, encoding and BOMs |
| Reading files | `Parse`/`ParseAsync` overloads, laziness, `ParsedRowResult<T>` members, line numbers, whole-file exceptions and when they're thrown, stream ownership, reuse and thread safety, large files |
| Example files | `CreateExampleHeader`, `CreateExampleFileStream`, ordering, quoting of names |
| Recipes | validate an uploaded file in ASP.NET Core and return errors per line; collect all errors into a report; tab-separated files; files from Excel in another locale; stop at the first N errors |
| Migrating from 1.x | the upgrade notes from the README, expanded with before/after code (Rx subscription → `foreach`) |

`docs/index.md` follows Widgt's: a one-paragraph pitch, a short example, then "Start here / Go further / Reference"
link lists. `docs/api/index.md` introduces the namespaces (`Attributes`, `Builder`, `Parser`, `Validation`, and the root
namespace's exceptions).

### API reference

DocFX `metadata` over `src/DelimitedFileParser/DelimitedFileParser.csproj`, Release configuration, output to
`docs/api`. Only public API appears (the library's internals are `internal`). Build with `--warningsAsErrors` as in
Widgt, so broken cross-references fail the build.

### README

In the EasyPeasy/Widgt style, but complete enough to get started from NuGet:

- Centred logo, `# DelimitedFileParser`, a bold link to the website, badges (CI, NuGet version, docs).
- One-paragraph pitch, then the feature bullets.
- Installation; one complete example (record class with a few attributes, parse, handle errors).
- A short "Documentation" list linking to the main guide pages, the API reference and the migration guide (absolute
  URLs, since the README is also shown on NuGet).
- "Upgrading from 1.x": two or three lines plus a link to the migration page.
- Contributing (build, test, formatting, building the docs locally: `dotnet tool restore && dotnet docfx
  docs/docfx.json --serve`), Licence.
- The logo `<img>` uses an absolute raw GitHub URL so it renders on NuGet as well as GitHub.

The detailed material moves to the guide; nothing in today's README is lost, it just lives on the site.

### Publishing (`.github/workflows/pages.yml`)

As Widgt's workflow: triggers on pushes to `master` and pull requests touching `site/**`, `docs/**`, `logo/**`,
`src/**`, `samples/SiteDemo/**`, tool/SDK files or the workflow; plus `workflow_dispatch`. `HUSKY: 0` in the
environment. Build job: checkout, setup-dotnet from `global.json`, `dotnet tool restore`, DocFX build with warnings as
errors, run SiteDemo, assemble `_site` (site files, logo into `assets/`, DocFX output into `docs/`), upload the Pages
artifact. Deploy job only on `master`, with `pages: write` and `id-token: write`. Use the same action versions as
Widgt's workflow.

Add a "Docs" badge and the website link to the README, and set the repository's website field to the site URL
(`gh repo edit --homepage`) once it is live; ask Matt first, as with enabling Pages.

### Licence file

The package declares `MIT` (`PackageLicenseExpression`) and the README and site say "MIT licensed", but the repository
has no `LICENSE` file. Add the standard MIT text with `Copyright (c) <year> Matt Channer`, matching the siblings'
`LICENSE` (copy its wording; use the year from the repository's first commit).

## Left to the builder

- Exact copy, section headings and microcopy, within the tone above (friendly, plain, a little playful; no hype).
- Exact palette values beyond the three logo colours, provided they pass AA.
- Whether to produce `site/assets/og.png` (1200×630 social preview). Nice to have; skip if it needs new tooling.
- How the docs home and guide pages are ordered in `toc.yml`, as long as Getting started comes first and Migrating
  and Recipes come last.

## Decisions taken on Matt's behalf (please check)

- Fonts: Bricolage Grotesque, Atkinson Hyperlegible, JetBrains Mono.
- Hero line "Rows in. Objects out." and the "sliced at the dots" theme.
- The six demo scenarios, and generating the demo data with the real library at build time instead of a live parser.
- A Recipes page in the guide.
- Branching from `modernize-parser` and holding the PR until PR #1 merges.
- Adding an MIT `LICENSE` file in your name.
