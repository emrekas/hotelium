# Apaleo & Real-World Data Opportunities for Hotelium

Research notes for creative, offline-first game integrations. All candidate sources are read-only, free, and contain no personal data; nothing here involves live writes to third-party systems.

---

## 1. Apaleo PMS concepts as game differentiators

**Verified sources**
- Apaleo developer docs (rates, time slices, scopes): https://apaleo.dev/guides/business-cases/revenue-management/inventory-rates.html , http://apaleo.dev/guides/business-cases/revenue-management/get-rates.html
- Rate Plan API (Swagger): https://api.apaleo.com/swagger/index.html?urls.primaryName=Rate+Plan+V1
- Help Center explainers: https://apaleo.zendesk.com/hc/en-us/articles/28502272525212-Understanding-Rate-Plans-in-Apaleo , https://apaleo.zendesk.com/hc/en-us/articles/29432836084764-Understand-Time-Slice-Definitions
- Upsell setup guide (services as add-ons): http://apaleo.dev/guides/business-cases/upsell/setup.html
- Scopes/permissions guidance: https://apaleo.dev/guides/api/scopes.html

**Usable concepts (from public docs, no data needed)**
- **Unit groups**: room-type categories (e.g., Classic room, Suite). Each rate plan sells exactly one unit group → clean model for Hotelium's "room tier" system.
- **Time slices**: built-in templates "OverNight" and "DayUse" (plus custom ones like morning/afternoon meeting slots) with check-in/check-out times. Enables day-use and half-day bookings in game, not just overnight stays.
- **Rate plans as offer bundles**: rate plan = room type + price + inclusions (services) + cancellation/no-show policy + city tax + distribution rules + pricing rule (manual vs. derived from a base rate plan) + market segment.
- **Services**: first-class bookable extras (breakfast, early check-in, late check-out, cleaning packages), priceable per rate plan, "Included" (bundled) vs. "Additional" (separate line item).
- **Dynamic rate restrictions**: per-day rates with `from`/`to` windows, `minLengthOfStay`, `closed`, `closedOnArrival/Departure` — realistic occupancy levers.
- **Offers with availability**: offer search returns `availableUnits`, gross/net amounts, cancellation and no-show fees, city tax — a realistic booking-quotes mechanic.

**Concrete Hotelium ideas**
1. **Rate-plan builder screen**: players compose offers (unit group + time slice + included services + min-stay + cancellation policy) exactly like the Apaleo model, with "Included" vs. "Additional" service pricing modes.
2. **Day-use revenue stream**: DayUse time slices let players monetize lobbies/spas by the hour — a differentiator vs. typical tycoon games that only simulate nights.
3. **Restriction engine**: per-date `minLengthOfStay` / closed-arrival controls create a "yield manager" minigame (close cheap dates during a festival weekend).
4. **Upsell ladder**: early check-in / late check-out / cleaning packages as services bookable on arrival/departure dates, mirroring the upsell business case.
5. **City tax & market segments**: report-style dashboards (mirroring Apaleo reports) separating revenue by market segment and day-use.

**Integration shape**: use the docs' concepts only (no Apaleo account/data required). If ever integrated, Apaleo emphasizes narrow `.read` scopes and fine-grained permissions — consistent with Hotelium's read-only, offline-first stance.

---

## 2. Open weather & climate data (Open-Meteo)

**Verified sources**
- Main site & features: https://open-meteo.com/ , https://open-meteo.com/en/features
- Docs index: https://open-meteo.com/en/docs
- Historical Weather API (ERA5 since 1940): https://open-meteo.com/en/docs/historical-weather-api
- Climate API (1950–2050, climate models): https://open-meteo.com/en/docs/climate-api
- Seasonal Forecast API (ECMWF SEAS5/EC46): https://open-meteo.com/en/docs/seasonal-forecast-api
- Licence page (CC BY 4.0): https://open-meteo.com/en/licence
- Pricing tiers: https://open-meteo.com/en/pricing
- Source code (AGPLv3): https://github.com/open-meteo/open-meteo

**Key facts**
- Free, no API key, no sign-up; JSON HTTP GET; CORS supported; no cookies/tracking.
- Data licensed **CC BY 4.0** (attribution required, commercial use allowed); server code AGPLv3 and self-hostable.
- Free tier limits: ~10k calls/day, ~5k/hourly, ~600/minutely; commercial use needs a paid plan — **for Hotelium, bake a small offline snapshot dataset at ship time and refresh optionally**, avoiding per-player calls entirely.
- ERA5 reanalysis: hourly data from **1940**, gap-free, 0.1–0.25° resolution — perfect for realistic multi-decade climate baselines per city.
- Seasonal Forecast API: SEAS5 (9-month) and EC46 (6-week) ensemble forecasts — a "next season is warmer/wetter" advisory mechanic.

**Concrete Hotelium ideas**
1. **City climate profiles**: precompute per-city monthly normals (temperature, precipitation, sunshine duration) from ERA5 → drives seasonal demand curves and marketing ("Mediterranean summer peak vs. alpine winter peak").
2. **Live weather visuals**: sky state, rain on windows, snow, heat waves affecting guest mood and outdoor-facility usage (pool, terrace, beer garden).
3. **Heatwave/cold-snap events**: temperature anomalies trigger demand shifts (e.g., AC becomes a must-have amenity; ski demand spikes after a cold snap).
4. **Seasonal advisory**: import SEAS5-style seasonal outlooks as an in-game "climate outlook" that smart players use to pre-price next quarter's rooms.
5. **Long-horizon scoring**: use 80 years of weather history to award "climate-fit" bonuses for hotels matching a city's real climate strengths.

**Privacy/legal**: coordinates are public, not personal data; attribution ("Weather data by Open-Meteo.com") required under CC BY 4.0 — satisfied via splash screen/credits.

---

## 3. Public holidays & city event demand spikes

**Verified sources**
- Nager.Date API (200+ countries, MIT, no rate limit): https://date.nager.at/api , https://github.com/nager/Nager.Date , offline NuGet/Docker variants
- OpenHolidays API (public + school holidays, ODbL-licensed data): https://www.openholidaysapi.org/en , https://openholidaysapi.org/swagger/index.html , FAQ/licence: https://www.openholidaysapi.org/en/faq
- Ticketmaster Discovery API v2 (free key, ~5,000 calls/day; events/venues/attractions/classifications): https://developer.ticketmaster.com/products-and-docs/apis/discovery-api/v2/
- Event/concert API landscape overview: https://maviapi.com/blog/event-and-concert-data-apis
- Holiday API comparison: https://turnshift.app/blog/public-holiday-api-comparison

**Key facts**
- **Nager.Date**: MIT-licensed, CORS-enabled, no rate limits; supports offline use via NuGet package or self-hosted Docker — ideal for offline-first shipping. Public holidays only (no event types beyond holiday classification).
- **OpenHolidays**: ODbL data (free incl. commercial), public **and school** holidays for ~36+ countries, with subdivisions and statistics endpoints.
- **Ticketmaster Discovery**: free developer key, filter events by city/country/radius/date/classification (genres: music, sports, theatre…) — but requires internet and a key; treat as optional online enrichment, not a hard dependency.
- Public city-agenda APIs (OpenAgenda, Helsinki Open Data, etc.) exist per-city for free concerts/markets/fairs — good inspiration sources for event archetypes.

**Concrete Hotelium ideas**
1. **Holiday demand calendar**: precompute a bundled holiday dataset (Nager.Date data, shipped offline) → predictable demand spikes on public holidays; school holidays (OpenHolidays) drive family-guest mix and kid-facility demand.
2. **Long-weekend mechanics**: detect bridges/long weekends (holidays adjacent to weekends) → "long weekend premium pricing" scenario.
3. **Event-archetype simulator**: instead of live Ticketmaster data, ship fictionalized event archetypes ("Trade Fair Week", "Stadium Concert", "City Festival") with magnitudes/duration inspired by real city agendas; optionally sync a small live event feed for online players as a bonus mode.
4. **City personality from agendas**: categorize cities by dominant event types (conference city, festival city, ski town) → different guest profiles (business vs. leisure vs. families).
5. **Offline-first compliance**: all shipped datasets are static snapshots refreshed by the developer, never per-player calls; zero PII, zero writes.

---

## 4. Legal / GDPR / attribution considerations

**Verified sources**
- W3C "Responsible Use of Spatial Data": https://www.w3.org/TR/responsible-use-spatial
- OSM attribution guidelines (games/simulations): https://osmfoundation.org/wiki/Licence/Attribution_Guidelines
- OSM copyright & ODbL: http://www.osm.org/copyright
- WIPO magazine "When video games meet IP law": https://www.wipo.int/en/web/wipo-magazine/articles/when-video-games-meet-ip-law-41991
- IBA on real-life 3D objects in games: https://www.ibanet.org/ip-july-2021-3d-object-video-games-ip
- Belgian DPA "Recommendations and best practices for data protection in video games": https://www.gegevensbeschermingsautoriteit.be/publications/recommendations-and-best-practices-for-data-protection-in-video-games-in-het-engels.pdf
- Practical guidance on depicting real cities/neighborhoods: https://sekin.in/what-legal-rights-do-cities-and-residents-have-when-games-depict-real-neighborhoods

**Takeaways for Hotelium**
- **Real places as inspiration are generally safe**: a street/city/skyline is a fact, not a copyrighted asset; risk comes from copying protected expression (photos, maps, artwork), using official marks/seals, implying sponsorship, or defamatory statements about real people/institutions.
- **Invent, don't copy**: design original building/facility art rather than reproducing real hotels' trade dress, logos, or photographs. Avoid real hotel brand names in-game; use fictional names inspired by general architecture.
- **Attribution obligations**:
  - Open-Meteo data: CC BY 4.0 — credit "Weather data by Open-Meteo.com" (splash screen or credits is acceptable for games).
  - OSM data (if used for maps): ODbL — credit OpenStreetMap and state data is ODbL-licensed; splash screen/credits acceptable for games.
  - Nager.Date: MIT — attribution low-cost, include in credits regardless.
  - OpenHolidays data: ODbL — credit required; share-alike applies to the database itself.
- **GDPR posture**: Hotelium's design (offline-first, no accounts or PII by default, read-only data, no live third-party writes) is strongly aligned; the Belgian DPA guidance applies mainly to player personal-data processing, which Hotelium avoids by design. Any optional online features (e.g., live event feeds) should use only public, non-personal data.
- **Spatial data responsibility**: provide a clear in-product statement about any location-data use (W3C guidance) — e.g., a credits/legal screen listing data sources and their licenses.

**Checklist for shipping**
1. Credits screen listing: Open-Meteo (CC BY 4.0), OSM (ODbL, if maps used), Nager.Date (MIT), OpenHolidays (ODbL, if used).
2. Fictional hotel/city naming; no real logos, seals, or brand marks.
3. Original artwork for any property-inspired assets; no copied photographs or databases.
4. Static, developer-refreshed data snapshots only — no per-player live calls, no PII, no writes.
5. Optional disclaimer: "Inspired by real-world locations and climate patterns; not affiliated with or endorsed by any real hotel, city, or brand."

---

## Summary table

| Source | Free? | Offline-capable? | License | Hotelium use |
|---|---|---|---|---|
| Apaleo public docs/concepts | Yes (docs) | Yes (concepts only) | n/a (no data used) | Rate plans, time slices, services, restrictions as mechanics |
| Open-Meteo | Yes (10k calls/day free tier) | Yes (ship snapshots) | CC BY 4.0 data / AGPLv3 code | Climate profiles, seasonal demand, visuals |
| Nager.Date | Yes | Yes (NuGet/Docker) | MIT | Holiday demand calendar |
| OpenHolidays | Yes | Yes | ODbL | Public + school holidays |
| Ticketmaster Discovery | Free key (5k/day) | No (online only) | Terms of use | Optional online event enrichment |