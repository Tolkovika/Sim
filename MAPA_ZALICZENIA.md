# Mapa Klasyfikatorów Projektu (Project Classifiers Map)

Ten dokument wskazuje konkretne miejsca w kodzie, które realizują WSZYSTKIE tematy z kursu (Lab 1-8 + Podstawy). Użyj go jako "ściągi" podczas prezentacji.

## 🟢 Podstawy i Wstęp
### 1. Hello World
**Gdzie pokazać:** `SimConsole/Program.cs`
*   **Kod:** `Console.WriteLine("SIMULATION!");`
*   **Wyjaśnienie:** Punkt wejścia do aplikacji konsolowej. To klasyczny "Hello World", od którego zaczyna się wykonanie programu.

### 2. Praca z kodem źródłowym (Struktura)
**Gdzie pokazać:** Eksplorator Rozwiązań (Solution Explorer)
*   **Struktura:** Projekt jest podzielony na logiczne części (biblioteki):
    *   `SimCore` & `Simulator` - Logika gry (biblioteki klas)
    *   `SimWeb` - Interfejs Webowy (aplikacja startowa)
    *   `TestSimulator` - Testy jednostkowe
*   **Wyjaśnienie:** Pokazuje to umiejętność organizacji kodu, dzielenia na pliki i zarządzania zależnościami w .NET.

---

## ✅ LAB-1B: Typy w C#
**Gdzie pokazać:** `Simulator/Point.cs`
*   **Kod:** `public readonly struct Point`
*   **Typy wartościowe:** `struct Point` to typ wartościowy (value type).
*   **Typy proste:** Użycie `int`, `string`, `char` w całym projekcie.
*   **Typy wyliczeniowe:** `public enum Direction` w `Simulator/Direction.cs`.

## ✅ LAB-2: Klasy i Enkapsulacja
**Gdzie pokazać:** `Simulator/Creature.cs`
*   **Klasa:** Definicja `public abstract class Creature`.
*   **Enkapsulacja (Ukrywanie danych):**
    *   **Pola prywatne:** `private string _name;`, `private int _level;`
    *   **Dostęp publiczny:** Właściwości (Properties) `public string Name` z logiką walidacji w `set`.
    *   **Konstruktory:** `public Creature(string name, int level)` inicjalizujący stan obiektu.

## ✅ LAB-3: Dziedziczenie i Polimorfizm
**Gdzie pokazać:** `Simulator/Orc.cs` oraz `Simulator/Animals.cs`
*   **Dziedziczenie (Inheritance):**
    *   `class Orc : Creature` (Ork jest Stworzeniem)
    *   `class Animals : IMappable` (Zwierzę jest "Mapowalne")
*   **Polimorfizm:**
    *   **Nadpisywanie (Override):** `public override string Info` w klasie `Orc`. Każda podklasa (Ork, Elf) implementuje to inaczej.
    *   **Abstrakcja:** Klasa bazowa `Creature` ma metody abstrakcyjne (`Greeting`, `Power`), które *muszą* być zaimplementowane w klasach pochodnych.
    *   **Late Binding:** Lista `List<IMappable>` przechowuje różne obiekty, a odpowiednia metoda jest wywoływana w czasie działania programu.

## ✅ LAB-4: Struktury, Wyjątki, Biblioteki, Testy
### Struktury
**Gdzie:** `Simulator/Point.cs`
*   Użycie `struct` zamiast `class` dla małych obiektów współrzędnych.

### Wyjątki (Exceptions)
**Gdzie:** `Simulator/Maps/SmallSquareMap.cs`
*   **Kod:** `throw new ArgumentOutOfRangeException(...)`
*   **Obsługa:** Blok `try-catch` w `SimWeb/Program.cs` (API), który łapie błędy przy tworzeniu postaci.

### Biblioteki (DLL)
**Gdzie:** Pliki `.csproj`
*   Projekt `SimWeb` odwołuje się do `SimCore` i `Simulator` (`<ProjectReference ...>`).

### Testy Jednostkowe (Unit Tests)
**Gdzie:** Folder `TestSimulator` (np. `PointTests.cs`)
*   **Kod:** `[Fact]` i `Assert.Equal(...)`.
*   **Wyjaśnienie:** Automatyczne sprawdzanie poprawności logiki (np. czy punkt przesuwa się w dobrą stronę).

## ✅ LAB-5: Typy Generyczne i Kolekcje
**Gdzie pokazać:** `Simulator/Maps/Map.cs`
*   **Kolekcje:** `private readonly Dictionary<Point, List<IMappable>> _fields;`
*   **Typy Generyczne:**
    *   `List<T>` - Lista, która może przechowywać dowolny typ (tu: `IMappable`).
    *   `Dictionary<K, V>` - Słownik mapujący Punkt na Listę Obiektów.
*   **LINQ:** Użycie metod rozszerzających `OfType<>`, `Where`, `Select`, `FirstOrDefault` w pliku `Simulator/Simulation.cs` (logika AI).

## ✅ LAB-6: Interfejsy
**Gdzie pokazać:** `Simulator/Maps/IMappable.cs`
*   **Definicja:** `public interface IMappable { ... }`
*   **Implementacja:** `public abstract class Creature : IMappable`
*   **Zastosowanie:** Dzięki interfejsowi mapa nie musi wiedzieć, czy na polu stoi Ork, Elf czy Królik. Interesuje ją tylko, że obiekt ma `Position` i `Symbol`. To pozwala na łatwe dodawanie nowych typów (np. `Cat`, `Princess`) bez zmieniania kodu Mapy.

## ✅ LAB-7: Razor Pages (ASP.NET Core)
**Gdzie pokazać:** `SimWeb/Pages/Simulation.cshtml`
*   **Strona Razor:** Połączenie HTML i C# (`@page`, `@model`).
*   **Code-Behind:** Plik `Simulation.cshtml.cs` dziedziczący po `PageModel`.
*   **Serwisy:** Klasa `GameService` zarejestrowana jako **Singleton** w `Program.cs` (`builder.Services.AddSingleton...`), co pozwala na zachowanie stanu gry między zapytaniami HTTP.

## ✅ LAB-8: Delegaty, Serializacja, API
### Delegaty (Delegates / Lambda)
**Gdzie:** `SimWeb/Program.cs`
*   **Kod:** `app.MapPost("/api/game/start-custom", async (context) => { ... })`
*   **Wyjaśnienie:** Argument w `MapPost` to funkcja anonimowa (wyrażenie lambda), która jest de facto delegatem (Action/Func).

### Serializacja JSON
**Gdzie:** `SimWeb/Program.cs`
*   **Deserializacja:** `JsonSerializer.Deserialize<List<CharacterRequest>>(body)` - zamiana tekstu JSON wysłanego przez przeglądarkę na obiekty C#.
*   **Serializacja:** `Results.Json(...)` - zamiana obiektów C# na tekst JSON wysyłany do klienta.
*   **Atrybuty:** Opcja `PropertyNameCaseInsensitive = true` pokazuje świadome sterowanie procesem deserializacji.
