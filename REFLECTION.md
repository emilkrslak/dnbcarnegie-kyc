# Reflektioner

## Tekniska val
- Valde SQLite pga lightweight och har ingen lokal databas uppsatt.
- EF som ORM pga lika simpel i stora enterprise applikationer som små mikrotjänster.
- Microsoft.Http.Resiliance pga microsoft, abstraktion, DI och Polly som motor. Kunde kört med Polly direkt men då tappar jag tidigare nämnt

## Antaganden
- Använde FirstOrDefault på email eller telefon som inte har någon preferred true
- Alex Lind saknar kontaktuppgifter helt och hållet.
- Missade diffen mellan SurName och LastName

## Modul för test
- Integrationsservicen är hjärtat till hela denna mikrotjänsten, solklart val att testa stöd för retry, dålig respons och hur systemet beter sig vid en död integrationskälla.

## Förbättringar
- Abstraktion, spelar ingen roll vilken källa för kunddata som används.
- Byt ut till en riktig databas, t.ex SQL Server
- Hårdare validering på respons från datakälla, lita inte blint på denna.
- Relationstabeller med adresser, epostadresser och telefonnummer. Vilken använda?
- Redis/memory cache på stora kunddatabaser för återkommande anrop av kund.
- En refresh timestamp på en kund för att hämta färsk data.

- Spännande att man inte kan förvänta sig att datan ser likadan ut i anropen