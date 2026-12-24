# booking/AllowedValueListModel
type: object | 1 op

## Fields
- allowedValues (array<string>, req) - List of allowed values
- count (integer(int64), req) - Total count of items

Example: {"allowedValues":["PassportNumber","DriverLicenseNumber"],"count":5}

Used by (response): [BookingTypesByTypeAllowed-valuesGet](../../ops/booking/BookingTypesByTypeAllowed-valuesGet.md)
