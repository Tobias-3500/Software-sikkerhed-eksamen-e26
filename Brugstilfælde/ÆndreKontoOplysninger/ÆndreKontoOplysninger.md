# Brugstilfælde 2 – Bruger ændrer sine kontooplysninger

## 1. Brugstilfælde

En bruger logger ind på systemet og ændrer sine egne kontooplysninger. Det kan eksempelvis være virksomhed, kontaktperson, adresse, by, postnummer og land.

Systemet skal sikre, at brugeren kun kan se og ændre sine egne oplysninger, og at de indsendte data bliver valideret, inden de gemmes i databasen.

### Aktiver

- **Kundeoplysninger:** Kontaktperson, virksomhed, adresse, by og postnummer.
- **Brugerkonto:** Brugerens konto og tilknytning til de pågældende kundeoplysninger.
- **Brugeridentitet:** Brugerens autentificerede identitet.
- **Database:** Indeholder de kundeoplysninger, som brugeren kan ændre.

### Aktør

En kunde, der har oprettet en konto og er logget ind på hjemmesiden.

### Artefakter

- Beskrivelse af brugstilfældet.
- ViewModel med valideringsregler.
- Testresultater og screenshots fra inputvalideringen.

---

## 2. Misbrugstilfælde – Omgåelse af inputvalidering

### Beskrivelse

En bruger med en konto forsøger bevidst at indsende ugyldige eller for lange værdier i formularen til ændring af kontooplysninger. Det kan eksempelvis være et firmanavn, der overskrider den tilladte længde, eller et obligatorisk felt, der efterlades tomt.

Angriberen kan forsøge at omgå validering i browseren ved at manipulere en HTTP-forespørgsel direkte. Hvis serveren ikke validerer dataene, kan ugyldige eller uventede værdier blive gemt i databasen.

### Forudsætning

Aktøren har en brugerkonto og er logget ind på systemet, så formularen til ændring af egne kontooplysninger er tilgængelig.

### Hovedforløb for misbruget

1. Brugeren logger ind og åbner siden til ændring af kontooplysninger.
2. Brugeren indtaster ugyldige eller for lange værdier, eksempelvis et firmanavn på mere end 40 tegn.
3. Brugeren forsøger at indsende formularen.
4. Angriberen kan forsøge at omgå browserens validering ved at manipulere eller sende en POST-forespørgsel direkte.
5. Hvis serveren ikke validerer inputtet, kan de ugyldige værdier blive gemt i databasen.

### Berørte aktiver

- Kundeoplysninger, herunder virksomhedsnavn, kontaktperson og adresse.
- Databasens integritet.
- De funktioner og processer, der efterfølgende anvender kundeoplysningerne.

### Sikkerhedsmæssig konsekvens

Ugyldige eller uventede data kan blive gemt i systemet. Det kan føre til inkonsistente kundeoplysninger, fejl i funktioner, der anvender oplysningerne, eller uventet opførsel i applikationen.

**Primært berørt sikkerhedsmål:** Integritet, fordi systemets data kan blive ændret med værdier, der ikke overholder de definerede krav.

Fortrolighed påvirkes ikke direkte af dette misbrugstilfælde. Tilgængelighed kan eventuelt påvirkes indirekte, hvis ugyldige data medfører fejl i efterfølgende funktioner, men dette er ikke demonstreret.

---

## 3. Risikovurdering

Risikovurderingen tager udgangspunkt i sandsynlighed og konsekvens med inspiration fra ISO/IEC 27005.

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

### Risikovurdering af misbrugstilfældet

- **Konsekvens:** [Fastlægges af projektgruppen]
- **Sandsynlighed:** [Fastlægges af projektgruppen]
- **Risikoscore:** [Konsekvens × sandsynlighed]

**Begrundelse:** Vurderingen skal tage udgangspunkt i, hvilke felter der kan påvirkes, hvor let en bruger kan omgå eventuel browservalidering, om serveren afviser ugyldigt input, og hvilke følger ugyldige data kan have for applikationen.

> **Bemærkning:** De tidligere risikoscorer på 6 vedrørte uautoriseret adgang til eller ændring af andre brugeres oplysninger. De bør ikke automatisk genbruges for dette ændrede misbrugstilfælde. Projektgruppen skal foretage og begrunde en ny vurdering.

---

## 4. Trusselsmodellering

Trusselsmodelleringen fokuserer på data, der indsendes, når en bruger ændrer sine kontooplysninger. Den centrale tillidsgrænse går mellem brugerens browser og webapplikationen, fordi data fra browseren skal betragtes som upålidelige, indtil serveren har valideret dem.

### Relevante komponenter og dataflow

1. Brugeren indtaster kontooplysninger i browserens formular.
2. Browseren sender oplysningerne til webapplikationens `AccountController`.
3. ASP.NET Core binder de indsendte værdier til `ChangeAccountInfoViewModel`.
4. ViewModelens Data Annotations og controllerens `ModelState.IsValid` bruges til at kontrollere inputtet.
5. Kun hvis valideringen lykkes, opdateres kunden gennem `CustomerRepository`, og oplysningerne gemmes i databasen.

### Tillidsgrænse

- **Browser → Webapplikation:** Brugerinput krydser en tillidsgrænse og skal betragtes som upålideligt. Serveren skal validere dataene, også selvom browseren allerede har udført client-side validering.

### STRIDE-analyse

| STRIDE-kategori | Trussel | Relevans for dette misbrugstilfælde |
|---|---|---|
| **S – Spoofing** | En angriber forsøger at udgive sig for at være en anden bruger. | Ikke den primære trussel i denne analyse. Fokus er på validering af input fra en autentificeret bruger. |
| **T – Tampering** | En bruger manipulerer de værdier, der sendes fra browseren, eksempelvis ved at indsende et firmanavn på mere end 40 tegn eller et tomt obligatorisk felt. | **Høj relevans.** Uden server-side validering kan værdier, der ikke overholder reglerne, blive gemt. |
| **R – Repudiation** | En bruger benægter at have indsendt eller ændret bestemte oplysninger. | Begrænset relevans for selve inputvalideringen. Logning kan være relevant, hvis ændringer skal kunne spores. |
| **I – Information Disclosure** | En angriber får adgang til oplysninger, som vedkommende ikke må se. | Ikke direkte relateret til dette misbrugstilfælde. |
| **D – Denial of Service** | Meget store eller uhensigtsmæssige input forsøger at belaste applikationen. | Mulig, men ikke demonstreret. Længdebegrænsninger kan reducere visse inputrelaterede risici, men erstatter ikke øvrig beskyttelse mod DoS. |
| **E – Elevation of Privilege** | En bruger forsøger at opnå flere rettigheder end tilladt. | Ikke den primære trussel i denne analyse. |

**Konklusion på STRIDE:** Tampering er den mest relevante kategori, fordi misbrugstilfældet handler om at manipulere input, så værdier, der ikke overholder systemets regler, bliver accepteret og gemt. De øvrige kategorier er vurderet i forhold til netop dette afgrænsede misbrugstilfælde.

---

## 5. Implementering – server-side inputvalidering

For at reducere risikoen for, at ugyldige eller uventede data bliver gemt, er der implementeret server-side inputvalidering i `ChangeAccountInfoViewModel.cs`.

### Før implementeringen

Felterne manglede de relevante begrænsninger for, hvilke værdier brugeren kunne indsende. Et firmanavn kunne eksempelvis være tomt eller overskride den forventede længde.

![Inputvalidering før rettelsen](./inputvalidering%20fejl.png)

### Efter implementeringen

Der er tilføjet Data Annotations i ViewModelen. For `CompanyName` er der blandt andet tilføjet:

```csharp
[Required(ErrorMessage = "Company name is required.")]
[StringLength(40, ErrorMessage = "Company name cannot exceed 40 characters.")]
public string? CompanyName { get; set; }
```

De øvrige felter har også relevante `StringLength`-begrænsninger.

I `AccountController` kontrollerer `ModelState.IsValid`, om de indsendte værdier overholder valideringsreglerne, inden oplysningerne gemmes. Hvis modellen ikke er gyldig, returneres formularen, og `SaveCustomer` bliver ikke kaldt.

I formularens `.cshtml`-fil anvendes `asp-validation-for` til at vise fejl ved de enkelte felter. `_ValidationScriptsPartial` indlæser jQuery Validation og Unobtrusive Validation, så fejl også kan vises i browseren. Server-side valideringen er dog den afgørende sikkerhedskontrol, fordi client-side validering kan omgås.

![Inputvalidering efter rettelsen](./inputvalidering%20rettet.png)

### Sikkerhedsmæssig betydning

Inputvalideringen reducerer risikoen for, at ugyldige eller uventet lange værdier bliver gemt i systemet. Den sikrer, at de indsendte data overholder de definerede krav, inden de behandles og gemmes.

---

## 6. Verifikation

Inputvalideringen verificeres ved at afprøve både gyldige og ugyldige værdier. Testene skal udføres mod applikationen efter implementeringen.

| Test | Testdata | Forventet resultat | Faktisk resultat |
|---|---|---|---|
| Maksimal tilladt længde | `CompanyName` med 40 tegn | Værdien accepteres, hvis øvrige krav er opfyldt. | [Indsæt resultat] |
| Overskridelse af længde | `CompanyName` med 41 tegn | Værdien afvises, og fejlmeddelelsen vises. Oplysningen gemmes ikke. | [Indsæt resultat] |
| Tomt obligatorisk felt | `CompanyName` er tomt | Værdien afvises med fejlmeddelelsen "Company name is required." Oplysningen gemmes ikke. | [Indsæt resultat] |
| Omgåelse af client-side validering | Send en POST-forespørgsel med 41 tegn uden om browserens validering | Serverens `ModelState.IsValid` afviser værdien, og oplysningerne gemmes ikke. | [Indsæt resultat] |
| Gyldig værdi | `CompanyName` med færre end eller præcis 40 tegn | Værdien accepteres, hvis øvrige krav er opfyldt, og kan gemmes. | [Indsæt resultat] |

### Begrænsninger ved verifikationen

Testene dokumenterer de inputværdier og grænser, der er afprøvet. De beviser ikke, at alle tænkelige ugyldige input eller alle andre former for sikkerhedsproblemer er håndteret. Længdevalidering kontrollerer eksempelvis ikke i sig selv, om en adresse eller et postnummer er semantisk korrekt. Client-side validering kan omgås, og derfor er server-side validering nødvendig.

---

## 7. Samlet konklusion

Misbrugstilfældet er afgrænset til forsøg på at indsende ugyldige eller for lange værdier ved ændring af egne kontooplysninger. Den implementerede server-side inputvalidering med Data Annotations og kontrollen af `ModelState.IsValid` reducerer risikoen for, at sådanne værdier bliver gemt i databasen.

Verifikationen skal vise, at gyldige værdier accepteres, mens ugyldige værdier – herunder et tomt firmanavn eller et firmanavn på mere end 40 tegn – afvises både ved normal formularindsendelse og ved forsøg på at omgå client-side validering.
