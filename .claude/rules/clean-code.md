# Clean code rules

Apply these to all code you write or modify. Keep diffs focused: do not refactor unrelated code unless asked, but mention it.

**Naming**
- Names reveal intent and are pronounceable and searchable: `GetProductsByCategory`, not `GetData` or `proc2`.
- Classes and properties are nouns, methods are verbs, booleans read as questions (`isActive`, `hasStock`).
- One word per concept across the codebase (do not mix `Get`/`Fetch`/`Retrieve`). Follow existing spelling (`*Reposetory`) when extending existing types, but do not copy typos into new names.
- Avoid abbreviations, single-letter names (except tiny loop indexes) and encodings like Hungarian notation.

**Functions**
- Small, do one thing, one level of abstraction per function.
- Prefer 0-2 parameters; group 3+ into a DTO/object. No boolean flag parameters that switch behaviour.
- Command-query separation: a method either changes state or returns data, not both.
- No hidden side effects. No duplicated logic (DRY): extract and reuse.
- Prefer early returns / guard clauses over deep nesting.

**Comments and formatting**
- Express intent in code first. Comment only the "why" (non-obvious decisions, constraints), never the "what".
- Delete commented-out code and unused usings/variables (git keeps history).
- Related code stays together; keep a consistent style with the surrounding file.

**Error handling**
- Use exceptions or proper result types, never magic return values or silent `catch`.
- Do not return `null` where an empty collection or explicit result works; use nullable annotations honestly (`Nullable` is enabled).
- Validate at boundaries (controllers/DTOs), then trust internal data.
- Never log secrets or passwords.

**Design (SOLID and friends)**
- Single responsibility: controllers handle HTTP, services hold business rules, repositories handle data access only.
- Depend on interfaces and inject through the constructor; no `new` of services inside classes.
- Open for extension, closed for modification: add new behaviour via new types rather than editing branching logic.
- Law of Demeter: avoid long chains (`a.B.C.D`).
- Prefer simple solutions (KISS) and do not build for hypothetical needs (YAGNI).
- Replace magic numbers and strings with named constants or configuration.
- Use `async`/`await` end to end; do not block with `.Result` or `.Wait()`.
- Boy Scout rule: leave touched code a little cleaner than you found it.

**Tests**
- When tests exist, they are readable, independent, fast and test one behaviour each.
