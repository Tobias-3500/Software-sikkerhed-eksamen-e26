# Fase 1 – Blogkommentarer

## 1. Brugstilfælde

### Bruger kommenterer på blogopslag

**Aktør:** Besøgende (både anonyme og loggede ind brugere).

**Forudsætning:** Der findes et blogopslag, som brugeren kan åbne.

**Hovedforløb:**
1. Brugeren åbner et blogopslag.
2. Brugeren vælger at skrive en kommentar.
3. Brugeren indtaster sin kommentar.
4. Brugeren indsender kommentaren.
5. Systemet gemmer kommentaren.
6. Kommentaren vises under blogopslaget.

**Aktiver:**
- Kommentarens indhold.
- Blogopslagets indhold.
- Brugerens identitet eller forfatternavn.
- Andre besøgendes browserindhold og oplysninger, som er tilgængelige fra applikationens sikkerhedskontekst.

**Bemærkning:** Det er muligt at kommentere uden at være logget ind.

---

## 2. Misbrugstilfælde

### Stored Cross-Site Scripting (XSS) i blogkommentarer

**Angriber:** En anonym besøgende eller en bruger med adgang til kommentarfunktionen.

**Beskrivelse:**

En angriber kan indsende skadeligt JavaScript gennem bloggens kommentarfunktion. Hvis indholdet gemmes og efterfølgende vises til andre besøgende uden korrekt HTML-enkodning eller sanitering, kan browseren afvikle JavaScript-koden.

**Berørt sikkerhed:**
- **Integritet (I):** En angriber kan manipulere det indhold, som andre brugere ser.
- **Fortrolighed (C):** Afhængigt af angrebets muligheder kan oplysninger, som er tilgængelige i offerets browser, blive kompromitteret.

**Teknisk årsag:**

I `Views/Blog/Index.cshtml` anvendes:

```cshtml
@Html.Raw(response.Contents)
```

Dette medfører, at kommentarindholdet gengives som rå HTML uden automatisk HTML-enkodning.

**Verifikation:**

Vi testede kommentarfunktionen ved at indsende HTML og JavaScript.

Først blev HTML fortolket af browseren, hvilket blev bekræftet ved, at teksten blev vist med fed skrift.

Derefter blev følgende JavaScript indsendt:

```html
<script>alert('XSS-test')</script>
```

Browseren viste en pop op-boks, hvilket bekræfter, at JavaScript kunne afvikles gennem kommentarfunktionen.

**Konklusion:**

Testen bekræfter en Stored XSS-sårbarhed i bloggens kommentarfunktion. Sårbarheden skyldes, at brugerindsendt indhold gengives som rå HTML uden tilstrækkelig beskyttelse.

---

## 3. Risikovurdering

- **Konsekvens:** 4 – Farligt
- **Sandsynlighed:** 4 – Sandsynligt
- **Risikoscore:** 4 × 4 = 16

**Begrundelse:**

Begrundelsen er, at enhver besøgende kan indsende kommentarer, og at vi har demonstreret, at JavaScript kan gemmes og afvikles i andre besøgendes browsere.

Mulige konsekvenser er manipulation af sidens indhold og misbrug af brugerens browserkontekst. Hvor meget data en angriber kan få adgang til, afhænger blandt andet af browserens sikkerhedsindstillinger og applikationens øvrige beskyttelse.

---

## 4. Trusselsmodellering

### STRIDE – Blogkommentarer

**Brugstilfælde:** Bruger responderer på blogopslag.

**Misbrugstilfælde:** Angriber indsender JavaScript gennem en blogkommentar (Stored XSS).

### Systemets dataflow

1. Brugeren åbner bloggen i sin browser.
2. Brugeren indsender en kommentar til webapplikationen.
3. Webapplikationen gemmer kommentaren i databasen.
4. Webapplikationen henter kommentaren igen.
5. Kommentaren vises i browseren med `Html.Raw`.
6. Browseren afvikler det indsendte JavaScript.

### Trust boundaries (tillidsgrænser)

- **Browser → Webapplikation:** Brugerinput krydser en tillidsgrænse og skal betragtes som upålideligt.
- **Webapplikation → Database:** Kommentarindhold gemmes og hentes igen.
- **Webapplikation → Browser:** Kommentarindhold sendes tilbage til browseren og skal behandles sikkert, før det gengives.

### STRIDE-analyse

| STRIDE | Trussel | Relevans |
|---|---|---|
| Spoofing | Angriber kan forsøge at udgive sig for at være en anden kommentarskribent. | Mulig |
| Tampering | Angriber indsender HTML eller JavaScript, som ændrer det viste indhold. | Høj |
| Repudiation | En anonym bruger kan muligvis benægte at have indsendt en kommentar. | Mulig |
| Information Disclosure | JavaScript kan potentielt få adgang til oplysninger i den besøgendes browserkontekst. | Høj |
| Denial of Service | Skadeligt indhold kan forsøge at forstyrre bloggens funktion eller brugeroplevelsen. | Mulig |
| Elevation of Privilege | XSS kan muligvis misbruge brugerens eksisterende rettigheder i applikationen. | Mulig |

### Konklusion

Den mest relevante STRIDE-trussel er Tampering, fordi angriberen kan indsende indhold, der bliver fortolket som aktiv HTML og JavaScript.

Information Disclosure er også relevant, fordi JavaScript potentielt kan misbruge oplysninger, som er tilgængelige i den besøgendes browserkontekst.

Vi har konkret demonstreret JavaScript-afvikling, men ikke testet alle de mulige konsekvenser. Derfor skal de øvrige STRIDE-trusler betragtes som potentielle trusler, der kræver yderligere undersøgelse.

---

## 5. Implementering af sikkerhedsforbedringer

*Indsæt beskrivelsen af de implementerede sikkerhedsforbedringer her.*

---

## 6. Verifikation

### Test af HTML i blogkommentarer

Vi har testet bloggens kommentarfunktion ved at indsende følgende HTML:

```html
<b>Dette er en XSS-test</b>
```

Resultatet var, at teksten blev vist med fed skrift på hjemmesiden. Det viser, at applikationen fortolker HTML-indhold fra brugerens kommentar.

Ved gennemgang af kildekoden fandt vi følgende i `Views/Blog/Index.cshtml`:

```cshtml
@Html.Raw(response.Contents)
```

Denne metode gengiver indholdet som rå HTML uden automatisk HTML-enkodning.

Testen viser derfor, at brugerindsendt HTML bliver fortolket af browseren. Det er en potentiel sikkerhedsrisiko, da en angriber muligvis kan indsende skadeligt scriptindhold, som efterfølgende bliver vist til andre besøgende.