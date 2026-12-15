# Reflektioner

- Spännande att datakällan inte var perfekt!

## Tekniska val
- Valde SQLite pga lightweight och har ingen lokal databas uppsatt.
- EF som ORM pga lika simpel i stora enterprise applikationer som små mikrotjänster.
- Valde microsoft retry nuget paket pga abstraktion, DI och Polly som motor.

## Antaganden
- Använde FirstOrDefault på email eller telefon som inte har någon preferred true
- Alex Lind saknar kontaktuppgifter men personal-details innehöll address, hur ska man gå till väga då.
- Blandad användning av SurName och LastName

## Modul för test
- Integrationsservicen och customerservicen är hjärtat till hela denna mikrotjänsten, solklart val att testa stöd för dublett-anrop, dålig respons och hur systemet beter sig vid en död integrationskälla.

## Förbättringar
- Abstraktion, spelar ingen roll vilken källa för kunddata som används.
- Byt ut till en mer robust databas, t.ex SQL Server
- Hårdare validering på respons från datakälla, lita inte blint på denna.
- Relationstabeller med adresser, epostadresser och telefonnummer. Vilken använda?
- Redis/memory cache för stora kundbaser.
- En refresh timestamp på en kund för att hämta färsk data.

## Inför intervjun
- Inkomplett kunddata, vad gör ni ifall 1/3 anrop misslyckas?
- Hade ni valt contact-details eller address i personal-details som källa?
- Vad hade ni gjort annorlunda ifall ni byggde tjänsten?