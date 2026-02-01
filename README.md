# Area52 - Accommodations

Dit project is een onderdeel van het groepsproject **Area52** waar ik het afgelopen semester aan gewerkt heb. Deze repository bevat mijn bijdrage: accommodations.

## Over accommodations
De Accommodations branch is verantwoordelijk voor het maken van reserveringen met accommodaties. Naast deze reserveringen kunnen ook de accommodaties ingezien en toegevoegd worden. Het project is gebouwd op basis van Clean Architecture, OOP en SOLID. 
Hiermee stonden schaalbaarheid en onderhoudbaarheid centraal.

## Mijn bijdrage
- Deze branch is volledig door mij ontwikkeld.

## Belangrijkste onderdelen:
In deze module heb ik de volgende technieken en patronen toegepast:

- Dependency Injection: De applicatie maakt gebruik van dependency injection via Program.cs.
- Factory Pattern: Implementatie van een `ReservationFactory` en `AccommodationFactory` voor de afhandeling van het creëren van deze objecten. Daarnaast `ConnectionFactory` voor het aanmaken en doorsturen van de connectie informatie van de database in de repository laag.
- Configuration Management: Gevoelige informatie (zoals connection strings) wordt veilig afgehandeld via `appsettings.json`, in plaats van hardcoded in de broncode. In de live versie van het groepsproduct is de appsettings opgedeeld in Production en Development.
- Builder Pattern: Unit tests maken gebruik van een builder (bijvorbeel de `BungalowReservationBuilder`) voor verbeterde leesbaarheid en het makkelijk aanmaken en aanpassen van objecten.

## Tech Stack
- Backend: C# | .NET 8 (Razor Pages)
- Database: MySQL
- Versiebeheer: Git

## Documentatie
Indien gewenst kan ik altijd mijn uitgebreide en zeer goed beoordeelde design document aanleveren voor meer diepgang.
