# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte

Testet ska visa att administratörsfunktionen är skyddad och att ett anrop utan API-nyckel nekas. Det motsvarar T11 från lektion 1.

## Förutsättningar

CityBike.Api startas i en testserver i samma process med `WebApplicationFactory`. Ingen extern server eller databas behövs för testet.

## Anrop

Testet skickar ett GET-anrop till `/api/admin/customers` utan huvudet `X-Api-Key`.

## Förväntat resultat

API:t ska svara med statuskoden 401 Unauthorized och inte lämna ut kundlistan.

## Hur det körs

Testet körs med kommandot `dotnet test tests\CityBike.Api.Tests`. Resultatet ska visa fem godkända tester och inga misslyckade.
