# Git conventions

This repo follows [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/).

## Commit messages

```text
<type>[optional scope][!]: <description>

[optional body]

[optional footer(s)]
```

- `feat`: a new feature.
- `fix`: a bug fix.
- Other common types: `build`, `chore`, `ci`, `docs`, `style`, `refactor`, `perf`, `test`.
- Mark a breaking change with `!` before the colon, or with a `BREAKING CHANGE:` footer.

Example: `feat(auth): add login page`

## Branch names

Branches use the same types as commits:

```text
<type>/<short-description>
```

Write the description in lowercase, with words separated by hyphens.

Example: `feat/login-page`
