# Use text-embedding-3-small with 1536 dimensions

Embeddings for games and searches come from Azure OpenAI `text-embedding-3-small` at its default 1536 dimensions. It is the standard configuration of the model and stays valid if the catalog grows; changing the model or the dimensions later means embedding every game again and redefining the container's vector configuration.

## Considered Options

- `text-embedding-3-small` reduced to 500 dimensions: would fit the Cosmos DB `flat` index (505 dimensions at most), which gives exact results, at a possible loss of search quality.
- `text-embedding-3-large`: bigger vectors and a more expensive model, hard to justify for a catalog of this size.
