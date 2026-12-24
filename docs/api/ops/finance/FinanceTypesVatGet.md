# GET /finance/v1/types/vat
FinanceTypesVatGet | service: finance | tag: Types | kind: read
Summary: Returns a list of all VAT types.
Returns a list of all VAT types and percents for a country. Supported:
- Andorra (AD)
- Albania (AL)
- Argentina (AR)
- Austria (AT)
- Aruba (AW)
- Australia (AU)
- Azerbaijan (AZ)
- Bahamas (BS)
- Belgium (BE)
- Bulgaria (BG)
- Cape Verde (CV)
- Costa Rica (CR)
- Croatia (HR)
- Cyprus (CY)
- Czech Republic (CZ)
- Denmark (DK)
- Estonia (EE)
- Finland (FI)
- France (FR) - without the super-reduced 2.1% VAT
- French Polynesia (PF)
- Germany (DE)
- Greece (GR)
- Hungary (HU)
- Indonesia (ID)
- Ireland (IE)
- Italy (IT)
- Iceland (IS)
- Japan (JP)
- Liechtenstein (LI)
- Luxembourg (LU)
- Madagascar (MG)
- Malaysia (MY)
- Malta (MT)
- Mexico (MX)
- Monaco (MC)
- Morocco (MA)
- Netherlands (NL)
- New Zealand (NZ)
- Norway (NO) - without the VAT for raw fish supplies
- Poland (PL)
- Portugal (PT)
- Reunion (RE)
- Saudi Arabia (SA)
- Serbia (RS)
- Slovakia (SK)
- Slovenia (SI)
- South Africa (ZA)
- Spain (ES)
- Sweden (SE)
- Switzerland (CH)
- Taiwan (TW)
- United Kingdom (GB)
- United Arab Emirates (AE)
Auth: none declared | fine-grained permission: core.types.read

## Parameters
- isoCountryCode (query, string, req) - The 2-letter ISO country code
- atDate (query, string(date), opt) - If specified, returns the VAT types that are effective for this specific date. If nothing specified, returns the VAT types that are effective for the current date in UTC timezone.

## Responses
200 Success. -> [VatListModel](../../schemas/finance/VatListModel.md)
- vatTypes (array<[VatItemModel](../../schemas/finance/VatItemModel.md)>, null)
  - type (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
  - percent (number(double), req) - The currently valid percent to calculate the VAT
204 No VAT setup for the specified country.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [VatListModel](../../schemas/finance/VatListModel.md)
