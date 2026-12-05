# Technical decisions

## 001 - Use ASP.NET Core controllers

**Context.** The Cinema API starts with screening management and ticket
sales. Its long-term scope is still open, and more features may be added.

**Decision.** Use ASP.NET Core controllers. They give each group of related
endpoints a dedicated class as the API grows.

**Alternatives considered.** Minimal APIs with route groups could also
organize endpoints by feature. I chose controllers to demonstrate my
ability to build and organize a controller-based API, an approach commonly
used in larger ASP.NET Core applications.

## 002 - Use integer IDs for entities

**Context.** The Cinema API stores its entities in a single relational database.
Some IDs appear in URLs when retrieving, updating, or canceling a screening.

**Decision.** Use `int` for entity IDs. Numeric IDs keep URLs such as
`/screenings/42` easy to read and type when testing endpoints manually.
They also provide compact primary and foreign keys in the database.

**Alternatives considered.** GUIDs allow IDs to be generated independently
across systems. A single database can assign IDs for the current design.