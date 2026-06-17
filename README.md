# SportEquipmentRental – System Rezerwacji i Wypożyczania Sprzętu Sportowego

## Opis projektu
SportEquipmentRental to aplikacja webowa umożliwiająca rezerwację i wypożyczanie sprzętu sportowego online. System pozwala użytkownikom przeglądać dostępny sprzęt, składać rezerwacje na wybrane terminy oraz śledzić historię swoich wypożyczeń. Administratorzy mogą zarządzać sprzętem i rezerwacjami z poziomu dedykowanego panelu. Aplikacja automatycznie weryfikuje dostępność sprzętu i zapobiega nakładaniu się rezerwacji w tym samym terminie.

## Technologie
- **ASP.NET Core 8.0 MVC** – framework backendowy
- **Entity Framework Core** – ORM do obsługi bazy danych
- **Microsoft SQL Server (LocalDB)** – relacyjna baza danych
- **ASP.NET Core Identity** – system autentykacji i autoryzacji (role: Admin, User)
- **Bootstrap 5.3** – responsywny framework CSS
- **Font Awesome 6.5** – ikony
- **HTML5 / CSS3 / JavaScript** – warstwa frontendowa
- **C#** – język programowania

## Wymagania do uruchomienia
- Visual Studio 2022
- SQL Server LocalDB

## Instrukcja uruchomienia krok po kroku

### Krok 1: Pobierz projekt
Sklonuj to repozytorium: `https://github.com/wmatyjasik/sport_reservation`.

### Krok 2: Otwórz projekt w Visual Studio
Kliknij dwukrotnie na plik `SportEquipmentRental.sln` lub otwórz go przez **File → Open → Project/Solution** w Visual Studio.

### Krok 3: Przywróć pakiety NuGet
Visual Studio powinien przywrócić pakiety automatycznie przy pierwszym uruchomieniu projektu.

### Krok 4: Utwórz bazę danych
Otwórz **Tools → NuGet Package Manager → Package Manager Console** i wykonaj: `Update-Database`
Komenda automatycznie utworzy bazę danych oraz wypełni ją przykładowymi danymi (6 rodzajów sprzętu sportowego) i kontem administratora.

### Krok 5: Uruchom aplikację
Kliknij zielony przycisk **Run** w Visual Studio.
Aplikacja otworzy się automatycznie w przeglądarce.

## Dane logowania

### Administrator
- **Email:** admin@sportrent.pl
- **Hasło:** Admin123!

### Zwykły użytkownik
Zarejestruj nowe konto przez przycisk **Zarejestruj** w nawigacji.
