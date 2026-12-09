### Brugstilfælde
**brugstilfælde 3:** kommenterer på en anden brugers blogopslag.


**Forudsætning:** Der findes et blogopslag, som aktøren kan tilgå.


**Aktøre:** Besøgende (både anonyme og ind-loggede brugere).


**Forløb:** Aktør tilgår communitysiden og vælger et blogopslag. Aktør skriver en kommentar, og trykker gem. Systemet gemmer kommentaren for andre brugere at tilgå.


**Aktiver:**
- Kommentarens indhold.
- Blogopslagets indhold.
- brugerdata.
- Andre besøgendes browserindhold og oplysninger, som er tilgængelige fra applikationens sikkerhedskontekst.






## 2. Misbrugstilfælde 1


### Fremprovokering af uhensigtet adfærd via kommenatrsporet.


**Forudstætning:** En aktør har adgang til applikationen, og har kompetencer indenfor misbrug af it-systemer.


**Forløb:** En ondsindet aktør kan indsætte skadelig kode gennem bloggens kommentarfunktion. Indholdet gemmes og efterfølgende påvirker andre besøgende eller hjemmesiden.


**Konsekvens:**
- **Integritet (I):** En angriber kan manipulere det indhold, som andre brugere ser.
- **Fortrolighed (C):** Afhængigt af angrebets muligheder kan oplysninger, som er tilgængelige i offerets browser, blive kompromitteret.
- ** Tilgængeligged (A):** Tilgængeligheden til kommentarsporet kan fjernes???

## 2. Misbrugstilfælde 2


### Uautoriseret adgang til andre brugeres data?


**Forudstætning:** En aktør har adgang til applikationen, og har kompetencer indenfor misbrug af it-systemer.


**Forløb:** En ondsindet bruger tilgår communitysiden og forsøger at tilgå fortrolige data tilhørende andre brugere.


**Konsekvens:**
- **Fortrolighed (C):** Afhængigt af angrebets muligheder kan oplysninger vedrørende andre brugere blive kompromitteret.




## Risikovurdering


Til udarbejdelsen er der anvendt en kvalitativ tilgang, da vi ikke har fuld indsigt i virksomhedens aktiver.


**Konsekvensskala:**


**1 Ubetydelig:** Misbrugstilfældet påvirker kun uvæsentlig information uden reel værdi for brugere eller drift og kræver minimal indsats at rette.


**2 Begrænset:** Misbrugstilfældet giver en aktør adgang til eller mulighed for at ændre enkelte ikke-følsomme oplysninger uden at påvirke centrale brugstilfælde eller skabe nævneværdig forretningsmæssig skade.


**3 Alvorlig:** Misbrugstilfældet påvirker fortrolighed, integritet eller tilgængelighed i et begrænset omfang – f.eks. for enkelte brugere, med afgrænsede data eller som en midlertidig forringelse af et brugstilfælde, der kan håndteres uden større drifts- eller forretningsmæssig skade.


**4 Farligt:** Misbrugstilfældet rammer et centralt aktiv med et betydeligt brud på fortrolighed, integritet eller tilgængelighed – f.eks. læk eller ændring af følsomme oplysninger på tværs af flere brugere, uautoriseret brug af privilegerede funktioner, mærkbart tillidstab eller længerevarende påvirkning af et centralt brugstilfælde.


**5 Katastrofalt:** Misbrugstilfældet kompromitterer hele applikationens værdi og kerneaktiver – f.eks. tab eller ødelæggelse af samtlige data, omfattende økonomisk skade eller alvorlige lovmæssige konsekvenser


**Sandsynlighedsskala:**


**1 Usandsynligt:** Kræver meget specielle eller urealistiske omstændigheder og typisk en høj grad af målrettet indsats eller specialviden, som sjældent forekommer i systemets brug.


**2 sjældent:** Kræver særlige forudsætninger, bestemte roller eller en vis teknisk/målrettet indsats fra en aktør, før det kan lade sig gøre.


**3 Muligt:** Kan lade sig gøre under almindelig brug, men kræver en moderat indsats, bestemte betingelser eller grundlæggende kendskab til systemets måde at fungere på.


**4 Sandsynligt:** Ligger tæt på normal brug og kræver kun begrænset indsats eller simpel nysgerrighed fra en aktør uden særlige forudsætninger.


**5 Næsten sikkert:** Er direkte tilgængeligt uden særlige kompetencer eller forudsætninger og sker let ved almindelig eksponering.


**Risiko:** Konsekvens x sandsynlighed = Risiko

![alt text](risikomatrixskabelon.png)





MISBRUGSTILFÆLDE 1
**Konsekvens:** 4 – farlig


**Sandsynlighed:** 4 - sandsynligt


**begrundelse:** Misbrugstilfælder påvirker Integritet af enkelte burgers oplæg, med et midlertigtig forringelse af Communitysiden.
Da misbrugdstilfælder forgår under almindelige blogopslagsforløb, og kun kræver brgrænset undstas fra aktøren.


**Beregnet risiko:** 16 Høj


**Håndtering:** Risikoen forsøges minimeret ved at gå videre til Trusselsmodellering og efterfølgende implementere relevante sikkerhedsforbedringer.


**Antagelser**


- For brugstilfælde 1 antages det at kommentarsporet stoler blindt på aktørens input. 


**usikkerhed og manglende viden:**


- Usikkerhed om systemets interne kontroller (MT 1.1 og 1.2): Da vurderingen foretages ud fra systemets overordnede funktioner før den tekniske analyse, ved vi endnu ikke, hvilke kontroller der allerede forhindrer ondsindet input.


MISBRUGSTILFÆLDE 2
**Konsekvens:** 3 – alvorligt


**Sandsynlighed:** 3 - Muligt


**begrundelse:** Misbrugstilfælder påvirker fortroliggeded af enkelte burgers fata.
misbrugdstilfælder forgår under almindelige blogopslagsforløb, og kræver moderat undstas fra aktøren.


**Beregnet risiko:** 9 Høj


**Håndtering:** Risikoen forsøges minimeret ved at gå videre til Trusselsmodellering og efterfølgende implementere relevante sikkerhedsforbedringer.


**Antagelser**


- Det antages, at opslagsforløbet håndterer, viser eller refererer til brugerdata, som kan lækkes ved ukorrekt håndtering. 


**usikkerhed og manglende viden:**


- Usikkerhed om systemets interne kontroller (MT 1.1 og 1.2): Da vurderingen foretages ud fra systemets overordnede funktioner før den tekniske analyse, ved vi endnu ikke, hvilke kontroller der allerede forhindrer komprimmetering af brugerdata?




**Evaluering / prioritering:**


Højest prioriteret (misbrug 1 – Score 12):Fremprovokering af uhensigtet adfærd via kommenatrsporet. prioriteres øverst til videre analyse i trusselsmodelleringen (STRIDE), fordi konsekvensen ved et brud på fortroligheden af følsomme kundedata er høj (4), og adgangskravet kun er tilgang til hjemmesiden. 


Sekundær prioritering / evt. afgrænsning (MT 1.2 – Score 9): 
### Uautoriseret adgang til andre brugeres data? tages med som næste prioritet, hvis tidsrammen på tre uger tillader det. Fravælges det af tidsmæssige årsager, dokumenteres det som et projektmæssigt fravalg (ikke en formel risikoaccept på vegne af en risikoejer).


## 4. Trusselsmodellering




### Arkitektur / Komponenter


Brugstilfældet består af tre centrale komponenter:


- **Browser:** Den besøgendes browser, hvor blogopslag og kommentarer vises, og hvor nye kommentarer skrives.
- **API / Webapplikation:** API Modtager kommentarer fra brugeren, behandler dem og sørger for, at de bliver gemt og vist på hjemmesiden.
- **Database:** Gemmer blogopslag, kommentarer og brugeroplysninger.


### Tillidsgrænser


**Tillidsgrænse 1:** Mellem browseren og API'et. API'et må ikke stole blindt på indhold, som brugeren sender gennem kommentarfeltet. En bruger kan forsøge at indsætte skadeligt indhold i stedet for en almindelig kommentar.


**Tillidsgrænse 2:** Mellem API'et og databasen. Applikationen skal sikre, at kommentarer behandles korrekt, inden de gemmes eller hentes fra databasen.


**Tillidsgrænse 3:** Når gemte kommentarer sendes fra applikationen til andre besøgendes browsere. Kommentarindhold skal behandles sikkert, inden det vises, så browseren ikke fortolker det som kode.

![alt text](TrustzonesDiagramm.png)



STRIDE – (T)Fremprovokering af uhensigtet adfærd via kommentarsporet
Trussel: Tampering (manipulation)
Trussel / interaktion:
En ondsindet bruger indsætter skadelig kode i en kommentar. Hvis applikationen gemmer og senere viser kommentaren uden korrekt håndtering, kan andre besøgendes browsere fortolke indholdet som kode i stedet for almindelig tekst.
Det kan medføre, at hjemmesiden udfører handlinger, som den besøgende ikke selv har bedt om. Det kan eksempelvis påvirke det indhold, brugeren ser, eller misbruge oplysninger og funktioner, som er tilgængelige i brugerens browser.
Udledte sikkerhedskrav:
Applikationen skal behandle brugerens kommentar som upålidelig input. Kommentarindhold skal valideres på serversiden og HTML-kodes korrekt, inden det vises i andre brugeres browsere. Hvis kommentarer skal understøtte HTML-formatering, skal tilladt HTML begrænses gennem en sikker allowlist-baseret rensning.
STRIDE – (I) Information Disclosure  
Trussel / interaktion:
Hvis skadelig kode i en kommentar bliver udført i andre besøgendes browsere, kan en angriber potentielt få adgang til oplysninger, som er tilgængelige i browserens sikkerhedskontekst. Det kan eksempelvis være oplysninger, der vises på hjemmesiden, eller funktioner, som den besøgende har adgang til.
Udledte sikkerhedskrav:
Applikationen skal forhindre, at kommentarer kan udføre uønsket kode i andre brugeres browsere. Dette skal blandt andet sikres gennem korrekt HTML-kodning af kommentarer og sikker håndtering af brugerinput. Følsomme oplysninger må desuden ikke være tilgængelige for uvedkommende brugere.


## Implementering

![alt text](inde.cshtmlRAWhtml-1.png)

Her blev Html.Raw() brugt til at vise kommentarer på blogindlæg. Det betød, at HTML-kode i kommentarerne blev fortolket af browseren, hvilket kunne gøre det muligt at afvikle skadelig JavaScript-kode hos andre besøgende



![alt text](index.cshtml.noXSS.png)

Html.Raw() er fjernet og erstattet med @response.Contents. Razor sørger nu automatisk for at HTML-enkode kommentarerne, så eventuel HTML- og JavaScript-kode vises som almindelig tekst i stedet for at blive afviklet af browseren.












WebGoat.NET/Views/Blog/_BlogEntryPartial.cshtml

![alt text](RawInputBlogEntry.png)
Her blev Html.Raw() brugt til at vise blogindlæggets indhold. Det betyder, at HTML-kode blev fortolket som HTML i stedet for almindelig tekst, hvilket kunne gøre det muligt at afvikle skadelig kode.

![alt text](CorrectedInputBlog.png)

Html.Raw() er fjernet og erstattet med @Model.Contents. Razor sørger nu automatisk for at HTML-enkode indholdet, så HTML-kode vises som almindelig tekst i stedet for at blive fortolket og afviklet af browseren.


## Verificering

Før implementering 
![alt text](FørRettelse.png)

Efter implementering
![alt text](Efter>Rettelse.png)
