# inventory/ActionReasonModel[NotAllowedPropertyActionReason]
type: object | 2 ops

## Fields
- code (string, req) enum: DeleteNotAllowedForPropertyNotInStatusTest|ArchiveNotAllowedForPropertyNotInStatusLive|ArchiveNotAllowedForPropertyWhichIsAlreadyArchived|SetToLiveNotAllowedForPropertyNotInStatusTest|SetToLiveNotAllowedForPropertyInNonLiveAccount|ResetNotAllowedForPropertyNotInStatusTest
- message (string, req) [len 1..]

Nested in: [ActionModel[PropertyAction,NotAllowedPropertyActionReason]](ActionModel_PropertyAction_NotAllowedPropertyActionReason.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/ActionReasonModel[NotAllowedPropertyActionReason]`
