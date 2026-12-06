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

-## Testresultat

Vid den senaste testkörningen:

- Totalt antal tester: 94
- Godkända tester: 94
- Misslyckade tester: 0
- Överhoppade tester: 0

Samtliga 7 manuella tester för övning 3
genomfördes också med godkänt resultat.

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