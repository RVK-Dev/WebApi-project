---
name: rest-endpoint
description: Use whenever the user asks to create, add, or change an API endpoint in this project. Ensures the endpoint follows REST conventions (resource URLs, correct HTTP verbs, status codes) and the project's layered structure.
---

# REST endpoint skill

Apply this every time you create or modify an endpoint in this repository.

## URL design

- Use plural nouns for resources, never verbs: `GET api/products`, not `api/getProducts`.
- Controller name defines the resource (`[Route("api/[controller]")]`, class `ProductsController` -> `api/products`).
- Identify a single resource by id in the path: `api/products/{id}`.
- Sub-resources use nesting: `api/orders/{orderId}/items`.
- Filtering, sorting, and paging go in the query string (`?minPrice=10&categoryIds=1&categoryIds=2`), never in the path.
- Exception: actions that do not map to CRUD (for example `POST api/users/login`) may use a verb sub-path, but only when no resource-style alternative fits.

## HTTP verbs and status codes

| Operation | Verb | Success | Common errors |
|---|---|---|---|
| List / search | `GET api/resources` | `200 OK` with a (possibly empty) list | `400` for bad query params |
| Get one | `GET api/resources/{id}` | `200 OK` | `404 Not Found` |
| Create | `POST api/resources` | `201 Created` via `CreatedAtAction(nameof(Get), new { id }, dto)` | `400`, `409` for conflicts |
| Full update | `PUT api/resources/{id}` | `204 No Content` (or `200` with the updated body) | `400`, `404` |
| Partial update | `PATCH api/resources/{id}` | `204` or `200` | `400`, `404` |
| Delete | `DELETE api/resources/{id}` | `204 No Content` | `404` |

Rules:
- A list endpoint returns `200` with an empty list when nothing matches. Do not return `404` for an empty collection.
- `GET` and `DELETE` have no request body. `GET` must never change data.
- `PUT` and `DELETE` are idempotent.
- Return `ActionResult<T>` (not a bare `T`) so error statuses can be returned. `[ApiController]` already returns `400` for invalid model binding.
- Never return an entity directly; return a `*ResDTO`.

## Project structure to follow

1. Add or extend the DTOs in `DTO/` (`*ReqDTO` for input, `*ResDTO` for output; they are records).
2. Add the AutoMapper mapping to `WebApi/Mapper.cs`.
3. Add the method to the repository interface and class in `Repository/` (naming follows the existing `*Reposetory` spelling).
4. Add the method to the service interface and class in `Service/` (entities in, entities out).
5. Add the controller action in `WebApi/Controllers/`. Controllers talk only to services, never to repositories or `StoreExContext`.
6. If you add a new service or repository, register it in `WebApi/Program.cs` with `AddTransient`.
7. Use `async`/`await` and `Task<ActionResult<...>>` throughout.

## Controller template

```csharp
// GET api/<Controller>/5
[HttpGet("{id}")]
public async Task<ActionResult<XResDTO>> Get(int id)
{
    X x = await xService.GetById(id);
    if (x == null)
        return NotFound();
    return Ok(mapper.Map<X, XResDTO>(x));
}

// POST api/<Controller>
[HttpPost]
public async Task<ActionResult<XResDTO>> Post([FromBody] XReqDTO req)
{
    X x = mapper.Map<XReqDTO, X>(req);
    await xService.Post(x);
    XResDTO res = mapper.Map<X, XResDTO>(x);
    return CreatedAtAction(nameof(Get), new { id = res.Id }, res);
}

// PUT api/<Controller>/5
[HttpPut("{id}")]
public async Task<ActionResult> Put(int id, [FromBody] XReqDTO req)
{
    X x = mapper.Map<XReqDTO, X>(req);
    bool found = await xService.Put(id, x);
    return found ? NoContent() : NotFound();
}

// DELETE api/<Controller>/5
[HttpDelete("{id}")]
public async Task<ActionResult> Delete(int id)
{
    bool found = await xService.Delete(id);
    return found ? NoContent() : NotFound();
}
```

## Checklist before finishing

- URL uses a plural noun and no verb (or the exception above is justified).
- Verb and status code match the table.
- Response is a DTO, not an entity.
- `CreatedAtAction` points at the matching `Get` action.
- No sensitive data (passwords) is written to logs.
- Mention to the user any existing endpoint you noticed that breaks these rules, but do not change it unless asked.
