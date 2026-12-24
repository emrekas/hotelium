# Standard error responses (generated)
Listed once; op files only name the codes. Non-standard responses are shown per op under `custom:`.

400 Bad request. (no body)
401 You are unauthorized. (no body)
403 Forbidden. (no body)
404 The Request-URI could not be found. (no body)
415 Unsupported media type. (no body)
422 Validation errors in the request body or query params. -> body: MessageItemCollection (`messages`: string[])
499 Client closed request. (no body)
500 An unexpected error occurred. (no body)
503 The server is currently unavailable. Please try later. (no body)

Idempotency-Key (header, optional, 60 ops): lets you retry safely; same key => same response; keys expire after 24h.
