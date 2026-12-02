# FluentValidation Lab

## Om projektet

Detta projekt är en övningsuppgift i C# och .NET där
jag arbetar med validering av användarinmatning med
FluentValidation och automatiserade tester med xUnit.

Syftet är att lära mig att skapa valideringsregler,
hantera felmeddelanden och testa programmets funktionalitet.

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

## Projektstruktur

- ValidationLab.App – Konsolapplikation och användarmeny.
- ValidationLab.Core – Modeller och valideringsregler.
- ValidationLab.Tests – Automatiserade enhetstester.

## Tekniker och verktyg

- C#
- .NET 10
- FluentValidation
- xUnit
- Visual Studio Code
- Git och GitHub

## Starta programmet

Kör följande kommando i terminalen:

```bash
dotnet run --project ValidationLab.App
```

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

- Totalt antal tester: 63
- Godkända tester: 63
- Misslyckade tester: 0
- Överhoppade tester: 0

## Vad jag har lärt mig

- Att använda FluentValidation.
- Att skapa egna valideringsregler med Must.
- Att använda CascadeMode.Stop.
- Att hantera felaktig användarinmatning.
- Att separera ansvar mellan olika klasser.
- Att skriva enhetstester med Fact och Theory.
- Att använda Git och GitHub för versionshantering.