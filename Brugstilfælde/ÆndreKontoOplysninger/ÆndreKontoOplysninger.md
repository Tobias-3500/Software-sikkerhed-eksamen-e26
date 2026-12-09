# Brugstilfælde 2 – Bruger ændrer sine kontooplysninger

## Brugstilfælde

En bruger logger ind på systemet og ændrer sine egne kontooplysninger. Det kan eksempelvis være virksomhed, kontaktperson, adresse, by, postnummer og land.

Systemet skal sikre, at brugeren kun kan se og ændre sine egne oplysninger, og at de indsendte data bliver valideret, inden de gemmes i databasen.

### Aktiver

- **Kundeoplysninger:** Kontaktperson, virksomhed, adresse, by og postnummer.
- **Brugerkonto:** Brugerens konto og tilknytning til de pågældende kundeoplysninger.
- **Brugeridentitet:** Brugerens autentificerede identitet, som sikrer, at man kun kan ændre sine egne oplysninger.
- **Database:** Indeholder de personlige oplysninger, som brugeren kan ændre.

### Aktør

Besøgende på hjemmesiden med en konto.

### Artefakter

- Personlige oplysninger

## Misbrugstilfælde

Der identificeres to relevante misbrugstilfælde:

### Misbrugstilfælde 1: Uautoriseret adgang til andre brugeres oplysninger

En angriber forsøger at få adgang til en anden brugers personlige oplysninger uden tilladelse. Det kan eksempelvis ske ved at manipulere forespørgsler eller udnytte manglende adgangskontrol.

### Misbrugstilfælde 2: Uautoriseret ændring af andre brugeres oplysninger

En angriber forsøger at ændre en anden brugers kontooplysninger uden tilladelse. Det kan eksempelvis ske ved at manipulere data, som sendes fra browseren til serveren.

## 3. Risikovurdering

Risikovurderingen tager udgangspunkt i sandsynlighed og konsekvens med inspiration fra ISO 27005.

### Konsekvensskala

1. **Ubetydelig:** Misbrugstilfældet påvirker kun uvæsentlig information uden reel værdi for brugere eller drift og kræver minimal indsats at rette.
2. **Begrænset:** Misbrugstilfældet giver en aktør adgang til eller mulighed for at ændre enkelte ikke-følsomme oplysninger uden at påvirke centrale brugstilfælde eller skabe nævneværdig forretningsmæssig skade.
3. **Alvorlig:** Misbrugstilfældet påvirker fortrolighed, integritet eller tilgængelighed i et begrænset omfang – f.eks. for enkelte brugere, med afgrænsede data eller som en midlertidig forringelse af et brugstilfælde, der kan håndteres uden større drifts- eller forretningsmæssig skade.
4. **Farligt:** Misbrugstilfældet rammer et centralt aktiv med et betydeligt brud på fortrolighed, integritet eller tilgængelighed – f.eks. læk eller ændring af følsomme oplysninger på tværs af flere brugere, uautoriseret brug af privilegerede funktioner, mærkbart tillidstab eller længerevarende påvirkning af et centralt brugstilfælde.
5. **Katastrofalt:** Misbrugstilfældet kompromitterer hele applikationens værdi og kerneaktiver – f.eks. tab eller ødelæggelse af samtlige data, omfattende økonomisk skade eller alvorlige lovmæssige konsekvenser.

### Sandsynlighedsskala

1. **Usandsynligt:** Kræver meget specielle eller urealistiske omstændigheder og typisk en høj grad af målrettet indsats eller specialviden, som sjældent forekommer i systemets brug.
2. **Sjældent:** Kræver særlige forudsætninger, bestemte roller eller en vis teknisk/målrettet indsats fra en aktør, før det kan lade sig gøre.
3. **Muligt:** Kan lade sig gøre under almindelig brug, men kræver en moderat indsats, bestemte betingelser eller grundlæggende kendskab til systemets måde at fungere på.
4. **Sandsynligt:** Ligger tæt på normal brug og kræver kun begrænset indsats eller simpel nysgerrighed fra en aktør uden særlige forudsætninger.
5. **Næsten sikkert:** Er direkte tilgængeligt uden særlige kompetencer eller forudsætninger og sker let ved almindelig eksponering.

### Risikovurdering af misbrugstilfældene

#### Misbrugstilfælde 1 – Uautoriseret adgang til andre brugeres oplysninger

- **Konsekvens:** 3 – Alvorlig.
- **Sandsynlighed:** 2 – Sjældent.
- **Risiko:** 3 × 2 = 6 – Moderat.

**Begrundelse:** Hvis en angriber får adgang til andre brugeres oplysninger, kan det føre til brud på fortroligheden og misbrug af personlige kundeoplysninger. Risikoen vurderes dog som moderat, da systemet anvender `[Authorize]` og identificerer brugeren via ASP.NET Identity frem for et bruger-ID fra browseren.

#### Misbrugstilfælde 2 – Uautoriseret ændring af andre brugeres oplysninger

- **Konsekvens:** 3 – Alvorlig.
- **Sandsynlighed:** 2 – Sjældent.
- **Risiko:** 3 × 2 = 6 – Moderat.

**Begrundelse:** Uautoriserede ændringer kan påvirke kundernes oplysninger og systemets dataintegritet. Risikoen reduceres af, at systemet kun opdaterer de felter, der er defineret i ViewModel, og identificerer kunden ud fra den aktuelle bruger.

Begge misbrugstilfælde vurderes samlet til moderat risiko. Der er dog fortsat behov for at undersøge blandt andet CSRF-beskyttelse, cookieindstillinger og inputvalidering.

## 4. Trusselsmodellering

Trusselsmodelleringen tager udgangspunkt i de mulige trusler, der kan opstå, når en bruger ændrer sine kontooplysninger.

Systemet håndterer personlige kundeoplysninger, og det er derfor vigtigt at sikre, at uvedkommende ikke kan få adgang til eller ændre disse oplysninger. Der er særligt fokus på tillidsgrænsen mellem brugerens browser og systemet, da data fra browseren ikke kan betragtes som troværdige, før de er kontrolleret.

STRIDE-modellen anvendes til at identificere relevante trusler:

| STRIDE-kategori | Trussel | Betydning for systemet |
|---|---|---|
| **S – Spoofing** | En angriber udgiver sig for at være en anden bruger. | Kan give adgang til en anden brugers konto og oplysninger. |
| **T – Tampering** | En angriber forsøger at ændre andre brugeres oplysninger. | Kan føre til manipulerede eller forkerte kundeoplysninger. |
| **R – Repudiation** | En bruger kan benægte at have foretaget en ændring. | Manglende logning kan gøre det svært at dokumentere, hvem der har ændret oplysningerne. |
| **I – Information Disclosure** | En angriber får adgang til andre brugeres personlige oplysninger. | Kan føre til brud på fortrolighed og kundernes privatliv. |
| **D – Denial of Service** | En angriber forsøger at gøre systemet utilgængeligt. | Brugere kan blive forhindret i at tilgå eller ændre deres oplysninger. |
| **E – Elevation of Privilege** | En bruger forsøger at opnå flere rettigheder end tilladt. | Kan give mulighed for at udføre handlinger, som brugeren ikke har tilladelse til. |

De mest relevante trusler for dette brugstilfælde er Information Disclosure og Tampering, da de direkte vedrører henholdsvis uautoriseret adgang til og ændring af kundeoplysninger.

## 5. Implementering – Bruger ændrer sine kontooplysninger

### 5.1 Beskyttelse mod CSRF

- **Fil:** `AccountController.cs`
- **Placering:** På POST-metoden, der håndterer ændring af kontooplysninger.

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
```

**Forklaring:**

`[ValidateAntiForgeryToken]` beskytter mod Cross-Site Request Forgery (CSRF). Det sikrer, at en angriber ikke kan få en bruger til ubevidst at sende en formular, som ændrer brugerens kontooplysninger. Serveren kontrollerer, at formularen indeholder et gyldigt anti-forgery-token.

### 5.2 Begrænsning af adgang til egne oplysninger

- **Fil:** `AccountController.cs`
- **Placering:** På metoden, der håndterer ændring af kontooplysninger.

```csharp
[Authorize]
```

Brugerens identitet hentes fra serverens login-session:

```csharp
var username = _userManager.GetUserName(User);
```

**Forklaring:**

`[Authorize]` sikrer, at kun autentificerede brugere kan tilgå funktionen. Ved at hente brugerens identitet fra ASP.NET Identity på serveren sikres det, at brugeren kun får adgang til sine egne kundeoplysninger. Det begrænser risikoen for IDOR (Insecure Direct Object Reference), hvor en bruger forsøger at tilgå en anden brugers oplysninger.

### 5.3 Beskyttelse af autentificeringscookies

- **Fil:** `Startup.cs`
- **Placering:** I `ConfigureServices`.

```csharp
services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
});
```

**Forklaring:**

`HttpOnly` beskytter autentificeringscookien mod at blive læst af JavaScript i browseren. Det gør det sværere for en angriber at stjæle brugerens sessionscookie gennem eksempelvis Cross-Site Scripting (XSS). Det hjælper med at beskytte brugerens login-session og dermed adgangen til personlige oplysninger.

### 5.4 Server-side validering

- **Fil:** `ChangeAccountInfoViewModel.cs`
- **Placering:** På de eksisterende properties i ViewModel-klassen.

```csharp
using System.ComponentModel.DataAnnotations;
```

Eksempel på validering:

```csharp
[Required]
[StringLength(100)]
public string CompanyName { get; set; }

[Required]
[StringLength(100)]
public string ContactTitle { get; set; }

[Required]
[StringLength(200)]
public string Address { get; set; }

[Required]
[StringLength(100)]
public string City { get; set; }

[StringLength(100)]
public string Region { get; set; }

[StringLength(20)]
public string PostalCode { get; set; }

[Required]
[StringLength(100)]
public string Country { get; set; }
```

**Forklaring:**

Ved hjælp af Data Annotations udføres server-side validering af brugerens indtastede oplysninger. `[Required]` sikrer, at obligatoriske felter ikke efterlades tomme, mens `[StringLength]` begrænser længden af de indtastede værdier. Det beskytter mod ugyldige eller uventet lange input.

### 5.5 Logning af kontoændringer

- **Fil:** `AccountController.cs`
- **Placering:** Umiddelbart efter at ændringerne er gemt i databasen.

```csharp
_logger.LogInformation(
    "User {Username} changed account information at {Timestamp}",
    username,
    DateTime.UtcNow
);
```

**Forklaring:**

Logning gør det muligt at registrere, hvem der har ændret kundeoplysninger, og hvornår ændringen fandt sted. Det giver mulighed for efterfølgende kontrol og undersøgelse af mistænkelig aktivitet.

### Samlet sikkerhedsformål

Implementeringen skal sikre, at brugere kun kan tilgå og ændre deres egne kontooplysninger. Derudover beskytter den mod CSRF, reducerer risikoen for sessionsmisbrug, validerer brugerinput og gør det muligt at spore ændringer gennem logning.

## 6. Verifikation

Sikkerhedsforanstaltningerne verificeres gennem test af de relevante funktioner.

- **Adgangskontrol:** Kontroller, at en bruger kun kan tilgå og ændre sine egne kontooplysninger.
- **Mass Assignment:** Forsøg at indsende ekstra felter, eksempelvis brugerroller eller andre beskyttede oplysninger, og kontroller, at de ikke bliver ændret.
- **CSRF:** Kontroller, at en POST-forespørgsel uden et gyldigt antiforgery-token bliver afvist.
- **Inputvalidering:** Indsend tomme, for lange eller ugyldige værdier, og kontroller, at systemet afviser dem.
- **Cookie-sikkerhed:** Kontroller i browserens udviklerværktøjer, at autentifikationscookien har `HttpOnly`-attributten aktiveret.

Testene skal dokumentere, at sikkerhedsforanstaltningerne fungerer efter hensigten, og at brugere ikke kan få adgang til eller ændre andre brugeres oplysninger.

---

## Supplerende eksamensnoter

### Martins eksamensguldkorn

- **Demonstration:**
  - Statisk kodeanalyse (til demonstration).
  - CI/CD-pipeline: Vis et push, og at koden virker (demo).
  - Tredjepartssårbarhedsscanning/-test (til demonstration).
- Der skal være ét teknisk eksempel til eksamen.
- Vælg tre brugstilfælde med ét misbrugstilfælde til hver.
- Et "smoking gun"-eksempel er ikke nødvendigt; det er metoden, der tæller.
