# ICT Order and Inventory

Semesterprojekt på 3. semester, Gruppe 1 (Christian og Jakob).

Et bestillingssystem til ICT. Medlemmer bestiller varer på en hjemmeside, og admin styrer varer og lager i et PC-program.

## Kør projektet

1. Start databasen: `docker compose up -d` i mappen `docker`
2. Kør scripts i mappen `database` i SSMS i nummerorden (00, 01, 02). Har du en gammel `ICTOrderDb`, så slet den først
3. Sæt connection string i `src/ICT.Api` med `dotnet user-secrets`
4. `dotnet build` og `dotnet test`
5. Start `ICT.Api` og `ICT.Web` med `dotnet run --launch-profile http` og åbn http://localhost:5280. PC-programmet er `ICT.Desktop`

## Testbrugere

| E-mail | Adgangskode | Rolle |
|---|---|---|
| anne@ict.dk | Anne1234 | Medlem |
| bo@ict.dk | Bo1234 | Medlem |
| admin@ict.dk | Admin1234 | Administrator |

## Arbejdsgang

Backloggen ligger som issues, og vi bruger en branch pr. user story, fx `feature/1-se-varer`. Vi merger til main med pull requests.
