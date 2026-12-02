# Cartridge Index

A catalog of games that can be searched by meaning, not only by title.

## Language

**Game**:
An entry in the catalog, described by a title and a description. Both define its meaning for search.
_Avoid_: Product, item, cartridge

**Search**:
A request in free text that returns the games closest to it in meaning, up to a number that the request may choose, within a maximum.
_Avoid_: Query, lookup

**Similarity Score**:
How close in meaning a game is to the text of a search.
_Avoid_: Relevance, rank

**Daily Limit**:
The maximum number of embedding calls allowed in one UTC day, whether they come from a search or from a game being created or changed. Failed calls count.
_Avoid_: Quota, rate limit

**Usage Record**:
The account of one embedding call: when it happened, what caused it, what it cost and whether it succeeded. For a search, the cost also covers finding the games.
_Avoid_: Request log, audit entry
