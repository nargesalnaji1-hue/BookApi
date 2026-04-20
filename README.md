# BookApi




BookAPI  
BookAPI är ett .NET Web API som hanterar böcker och författare med full CRUD‑funktionalitet och använder Entity Framework Core tillsammans med en SQLite‑databas som skapas automatiskt när projektet körs. Projektet är uppbyggt med controllers, modeller, DTOs, migrations och en AppDbContext som hanterar datalagringen, och strukturen är gjord för att visa hur ett Web API fungerar i praktiken genom att separera logik, datalager och endpoints på ett tydligt sätt.

 Funktionalitet  
API:t erbjuder möjligheten att hämta, skapa, uppdatera och ta bort både böcker och författare, där BooksController och AuthorsController innehåller alla endpoints som följer REST‑principer. Funktionerna är implementerade med tydliga HTTP‑metoder och JSON‑baserade request‑ och response‑modeller för att göra API:t lätt att förstå och testa i en typisk utvecklingsmiljö.

 Körning och seedning  
Projektet startas genom att öppna lösningen i VS Code eller GitHub Codespaces och köra kommandot “dotnet run” i projektets katalog, vilket bygger projektet och startar API:t på http://localhost:5236. När API:t körs första gången skapas SQLite‑databasen automatiskt baserat på migrations, och eventuell seed‑data läses in via AppDbContext när applikationen startar, vilket gör att API:t kan användas direkt utan manuell initiering. Databasinställningarna finns i appsettings.json och kan vid behov justeras utan att ändra projektets övergripande struktur.

 API‑Endpoints  
API:t innehåller endpoints för att hämta alla böcker, hämta en bok via ID, skapa en ny bok, uppdatera en bok och ta bort en bok, samt motsvarande endpoints för författare. Alla endpoints är strukturerade enligt /api/books och /api/authors och använder tydliga parametrar och JSON‑body för att hantera data på ett konsekvent och förutsägbart sätt, vilket gör det enkelt att förstå hur API:t är uppbyggt.

 Testning av API  
API:t kan testas med valfritt API‑verktyg som Postman eller liknande genom att skicka HTTP‑requests mot http://localhost:5236, till exempel GET mot /api/books eller /api/authors. I projektet kan det även finnas färdiga request‑exempel eller collections som underlättar testning av de olika endpoints som ingår, vilket gör det smidigt att verifiera att CRUD‑funktionaliteten fungerar som avsett.

 Tekniker  
Projektet använder .NET Web API, Entity Framework Core och SQLite för datalagring, och är strukturerat för att ge en praktisk och tydlig demonstration av hur ett modernt Web API sätts upp, struktureras, körs och testas i en verklig utvecklingsmiljö.





 