# DELETE /rateplan/v1/cancellation-policies/{id}
RateplanCancellation-policiesByIdDelete | service: rateplan | tag: CancellationPolicy | kind: destructive
Summary: Delete a cancellation policy
Use this call to delete a cancellation policy.
Auth: oauth2, any of scopes: setup.manage, admin | fine-grained permission: core.cancellation_policies.delete

## Parameters
- id (path, string, req) - The id of the cancellation policy.

## Responses
204 Deletion of the cancellation policy was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanCancellation-policiesGet](RateplanCancellation-policiesGet.md), [RateplanCancellation-policiesPost](RateplanCancellation-policiesPost.md)
