# Performance Architecture

- Infinite scrolling and virtualized rendering in Vaults.
- Chunked multipart uploads with resumable transfer IDs.
- WebSocket/SSE transfer progress updates.
- Redis cache for dashboard summaries and permissions.
- Background processing for previews, thumbnails, OCR and antivirus scanning.
- CDN-ready signed preview/download URLs.
- Search indexing separated from relational metadata writes.
- SQL indexes on vault/folder listings, share resources, checksum and activity partitions.

