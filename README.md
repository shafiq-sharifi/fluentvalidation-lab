# FluentValidation Lab

[![.NET CI](https://github.com/shafiq-sharifi/fluentvalidation-lab/actions/workflows/dotnet.yml/badge.svg)](https://github.com/shafiq-sharifi/fluentvalidation-lab/actions/workflows/dotnet.yml)

## Om projektet

Detta projekt är en övningsuppgift i C# och .NET där
jag arbetar med validering av användarinmatning med
FluentValidation och automatiserade tester med xUnit.

Syftet är att lära mig att skapa valideringsregler,
hantera felmeddelanden och testa programmets funktionalitet.

## Översikt över övningarna

| Övning | Innehåll | Tekniker | Status |
|---|---|---|---|
| 1 | Medlemsregistrering | Regex, When, IsInEnum | Klar |
| 2 | Kontoregistrering | Must, Cascade, Equal | Klar |
| 3 | Personnummervalidering | Luhn, Regex, Extension-metod | Klar |
| 4 | Webbutiksorder | SetValidator, RuleForEach, When, LINQ, JSON | Klar |
| 5 | Bibliotekssystemet | ValidateAndThrow, Include, arv, ISBN-13, LINQ | Klar |

## Övning 1 – Medlemsregistrering

Användaren kan registrera sig som medlem genom att ange:

- Förnamn
- Efternamn
- E-postadress
- Telefonnummer
- Postnummer
- Medlemskap (Bas, Premium eller Student)
- Ålder

Varje fält valideras separat. Vid felaktig inmatning
visas ett felmeddelande och användaren får försöka igen.

## Övning 2 – Kontoregistrering

Användaren kan skapa ett konto med användarnamn
och lösenord.

Följande valideringsregler används:

- Användarnamnet får inte vara tomt.
- Användarnamnet får inte vara upptaget.
- Lösenordet måste innehålla minst 8 tecken.
- Lösenordet måste innehålla minst en siffra.
- Lösenordet måste innehålla minst en stor bokstav.
- Lösenordet måste innehålla minst en liten bokstav.
- Lösenordet måste innehålla minst ett specialtecken.
- Lösenordet får inte innehålla användarnamnet.
- Lösenordet och bekräftelsen måste matcha.

Lösenordet visas med stjärnor vid inmatning.

## Övning 3 – Personnummervalidering

Användaren kan ange ett svenskt personnummer som
kontrolleras med egna valideringsregler.

Följande valideringsregler används:

- Personnumret får inte vara tomt.
- Personnumret måste ha rätt format.
- Personnumret måste innehålla ett giltigt födelsedatum.
- Födelsedatumet får inte ligga i framtiden.
- Kontrollsiffran måste vara korrekt enligt Luhn-algoritmen.
- Personnummer med 10 eller 12 siffror accepteras.
- Personnummer med eller utan bindestreck accepteras.
- Personnummer med plustecken stöds också.

Reguljära uttryck (Regex) används för att kontrollera
personnumrets format.

Personnumret normaliseras till 10 siffror innan
kontrollsiffran kontrolleras med Luhn-algoritmen.

Vid giltig inmatning visas ett grönt meddelande.
Vid felaktig inmatning visas ett rött felmeddelande.

Valideringen kontrollerar personnumrets uppbyggnad,
inte om personnumret tillhör en registrerad person.

### Luhn-algoritmen

Luhn-algoritmen används för att kontrollera att personnumrets
sista siffra är korrekt.

Siffrorna multipliceras växelvis med 2 och 1 från vänster.
Om resultatet blir större än 9 adderas resultatets siffror.
Därefter summeras alla värden. Om summan är jämnt delbar
med 10 är kontrollsiffran giltig.

Exempel: 900101-2385

| Siffra | 9 | 0 | 0 | 1 | 0 | 1 | 2 | 3 | 8 | 5 |
|---|---|---|---|---|---|---|---|---|---|---|
| Multiplikator | 2 | 1 | 2 | 1 | 2 | 1 | 2 | 1 | 2 | 1 |
| Resultat | 18 | 0 | 0 | 1 | 0 | 1 | 4 | 3 | 16 | 5 |
| Justerat värde | 9 | 0 | 0 | 1 | 0 | 1 | 4 | 3 | 7 | 5 |

Summa: 9 + 0 + 0 + 1 + 0 + 1 + 4 + 3 + 7 + 5 = 30.

30 % 10 = 0, vilket innebär att kontrollsiffran är giltig.

### Egen extension-metod

Klassen SwedishRuleExtensions innehåller extension-metoden
Personnummer(), som gör det möjligt att återanvända
personnummervalideringen i FluentValidation.

Metoden används i PersonValidator och anropar den statiska
valideringsmetoden IsValidPersonnummer i SwedishRules.

## Övning 4 – Validering av webbutiksorder

I denna övning valideras en komplett beställning
från en webbutik med hjälp av FluentValidation.

### Funktioner

- Validering av kunduppgifter och e-postadress.
- Validering av kundens adress.
- Validering av underobjekt med SetValidator().
- Validering av orderrader med RuleForEach().
- Villkorlig validering av företagskunder med When().
- Företagsnamn och organisationsnummer måste anges
  för företagskunder.
- Minst en orderrad måste finnas.
- Produktnamn måste anges.
- Antal produkter måste vara större än 0.
- Produktpriset får inte vara negativt.
- Felmeddelanden visar vilken orderrad och
  egenskap som är felaktig.

### Nästa nivå (VG)

- Orderns totalbelopp får inte överstiga 50 000 kr.
- Samma produkt får inte förekomma på flera orderrader.
- LINQ används för att upptäcka dubbla produkter.
- Beställningar läses in från JSON-filer.
- Spectre.Console används för färgade resultat.

### JSON-exempel

| Fil | Resultat |
|---|---|
| valid-order.json | Giltig beställning på 21 500 kr |
| invalid-order.json | 9 valideringsfel |
| vg-invalid-order.json | 2 valideringsfel |

Samtliga tre JSON-exempel har testats manuellt
med förväntat resultat.

### Exempel på konsolutdata

Exempel på valideringsfel för en ogiltig beställning:

```text
Customer.Name
Customer.Email
Customer.Address.Street
Customer.Address.City
Customer.CompanyName
Customer.OrganizationNumber
Lines[0].ProductName
Lines[0].Quantity
Lines[1].UnitPrice
```

Vid en giltig beställning visas ett grönt
bekräftelsemeddelande och orderns totalbelopp.

Vid en ogiltig beställning visas röda
felmeddelanden som identifierar felaktiga egenskaper.

## Projektstruktur

- ValidationLab.App – Konsolapplikation och användarmeny.
- ValidationLab.Core – Modeller och valideringsregler.
- ValidationLab.Tests – Automatiserade enhetstester.

## Tekniker och verktyg

- C#
- .NET 10
- FluentValidation
- xUnit
- Regex
- Luhn-algoritmen
- LINQ
- JSON
- System.Text.Json
- Spectre.Console
- Visual Studio Code
- Git och GitHub

## Starta programmet

Kör följande kommando i terminalen:

```bash
dotnet run --project ValidationLab.App
```

Huvudmenyn innehåller följande alternativ:

1. Medlemsregistrering
2. Kontoregistrering
3. Personnummervalidering
4. Validera webbutiksorder
5. Bibliotekssystem
0. Avsluta

## Bygg projektet

```bash
dotnet build
```

## Kör testerna

```bash
dotnet test
```

## Testresultat

Vid den senaste testkörningen:

- 
- Totalt antal tester: 126
- Godkända tester: 126
- Misslyckade tester: 0
- Överhoppade tester: 0


Samtliga 7 manuella tester för övning 3
genomfördes också med godkänt resultat.

Samtliga 3 JSON-exempel för övning 4
testades manuellt med förväntat resultat.

## Vad jag har lärt mig

- Att använda FluentValidation.
- Att skapa egna valideringsregler med Must.
- Att använda CascadeMode.Stop.
- Att hantera felaktig användarinmatning.
- Att separera ansvar mellan olika klasser.
- Att skriva enhetstester med Fact och Theory.
- Att använda Regex för formatkontroll.
- Att använda Luhn-algoritmen för kontrollsiffror.
- Att normalisera personnummer.
- Att validera datum med DateTime.TryParseExact.
- Att använda statiska klasser och metoder.
- Att använda Git och GitHub för versionshantering.
- Att skapa egna extension-metoder i FluentValidation.
- Att skapa återanvändbara valideringsregler.
- Att validera komplexa objekt med flera underobjekt.
- Att återanvända validatorer med SetValidator().
- Att validera listor med RuleForEach().
- Att skapa villkorliga valideringsregler med When().
- Att använda LINQ för att upptäcka dubbla produkter.
- Att beräkna orderns totalbelopp.
- Att läsa och deserialisera JSON-filer med System.Text.Json.
- Att använda Spectre.Console för färgade felmeddelanden.
- Att identifiera fel i specifika orderrader.
- Att testa komplexa valideringsregler med xUnit.

## Övning 5 – Bibliotekssystem

I denna övning används FluentValidation för att validera
böcker, tidskrifter och medlemmar i ett bibliotekssystem.

### Funktioner

- Validering av titel, författare och utgivningsår.
- Validering av ISBN-13 med korrekt kontrollsiffra.
- Återanvändning av medlemsregler från övning 1.
- ValidateAndThrow för att förhindra att ogiltiga objekt sparas.
- Hantering av ValidationException i konsolappen.
- Svenska felmeddelanden.
- Automatiska tester med xUnit och TestValidate.

### Nästa nivå (VG)

- Arv genom basklassen LibraryItem.
- Gemensamma valideringsregler i LibraryItemValidator.
- Återanvändning av regler med Include().
- Separata validatorer för Book och Magazine.
- Kontroll av dubbla ISBN-nummer med LINQ.
- Valideringsregel för högst fem lånade böcker per medlem.

### Varför FluentValidation ligger i Core

Jag har installerat FluentValidation i ValidationLab.Core
eftersom validering tillhör programmets affärslogik.

På så sätt kan samma validatorer användas av konsolappen,
testprojektet och framtida applikationer utan att reglerna
behöver skrivas om.

Det ger en tydligare separation mellan användargränssnitt
och affärslogik.

### Jämförelse mellan if-satser och FluentValidation

#### Validering med if-satser

Fördelar:
- Enkelt att förstå för nybörjare.
- Kräver inga externa bibliotek.
- Passar bra för små och enkla kontroller.

Nackdelar:
- Koden blir längre när antalet regler ökar.
- Svårare att underhålla och återanvända regler.
- Validering och affärslogik kan lätt blandas ihop.

#### Validering med FluentValidation

Fördelar:
- Tydligare och mer strukturerad kod.
- Valideringsregler samlas i separata klasser.
- Regler kan återanvändas med Include och SetValidator.
- Enklare att skriva automatiska tester.
- Stöd för egna felmeddelanden och komplexa regler.

Nackdelar:
- Kräver installation av ett externt bibliotek.
- Kräver tid för att lära sig bibliotekets funktioner.
- Kan vara onödigt för mycket enkla kontroller.

#### Min slutsats

Jag tycker att if-satser fungerar bra i mindre program
med få valideringsregler. I större projekt föredrar jag
FluentValidation eftersom koden blir mer strukturerad,
lättare att testa och enklare att underhålla.

Genom dessa fem övningar har jag lärt mig hur man
separerar validering från övrig programlogik och hur
man skapar återanvändbara valideringsregler.

### Manuella tester för övning 5

| Test | Förväntat resultat | Status |
|---|---|---|
| Registrera giltig bok | Boken sparas | Godkänt |
| Registrera dubbelt ISBN | Felmeddelande visas | Godkänt |
| Registrera ogiltigt ISBN | Felmeddelande visas | Godkänt |
| Registrera giltig medlem | Medlemmen sparas | Godkänt |
| Registrera ogiltig medlem | Felmeddelanden visas | Godkänt |
| Visa alla böcker | Endast giltiga böcker visas | Godkänt |
| Visa alla medlemmar | Endast giltiga medlemmar visas | Godkänt |

### Exempel på felmeddelanden

- ISBN-numret finns redan i biblioteket.
- ISBN måste vara ett giltigt ISBN-13.

Samtliga 7 manuella tester genomfördes med godkänt resultat.
