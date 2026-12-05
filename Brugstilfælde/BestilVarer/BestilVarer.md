Projektet skal omfatte:
• En metodisk analyse af applikationens sikkerhed.
• Identifikation og prioritering af relevante sikkerhedsproblemer.
• Trusselsmodellering af udvalgte sikkerhedsproblemer.
• Implementering af relevante sikkerhedsforbedringer.
• Test og verifikation af de implementerede forbedringer.
• Dokumentation gennem relevante artefakter og kildekode

Projektet skal afgrænses, prioriteres og kvalificeres på et fagligt begrundet og risikobaseret grundlag.

Den overordnede metode omfatter seks trin:
Brugstilfælde → Misbrugstilfælde → Risikovurdering → Trusselsmodellering → Implementering af
sikkerhedsforbedringer → Verifikation

## Brugstilfælde

Hændelsesbaseret tilgang...

**Brugstilfælde: 1** Bestil varer til levering.

**Forudsætning:** Kunde har oprettet en konto.

**Forløb:** Kunde fylder kurven med ønskede varer. Kunden går til checkout, udfylder personlige oplysninger og betalingskort. Kunde placerer ordrer og får en kvittering.

**Aktiver:** Betalingskort værdier, personlige oplysninger, Varer og leveringsadresse. 

**Forventet resultat:**


## Misbrugstilfælde

**Misbrugstilfælde:**

- Uautoriseret adgang til andre brugeres ordrer, leveringsoplysninger og kortdata.

- Manipulation af ordre- eller prisoplysninger under bestilling (f.eks. ændre varepris til 0 kr. eller ændre leveringsadresse på en eksisterende ordre).

**Tilknyttet brugstilfælde: 1**

**Forudsætning:** Aktør har adgang til applikationen med brugerkonto og kompetencer inden for misbrug af it-systemer.

**Forløb:** Den ondsindede aktør tilgår bestillings- eller ordreoversigten i applikationen og forsøger at fremsøge eller tilgå ordrer, der tilhører andre kunder, for derigennem at få vist fortrolige aktiver i form af ordredetaljer, personlige oplysninger, leveringsadresse samt gemte betalingskortoplysninger.

**Konsekvens:** Truslen udgør et direkte brud på fortroligheden af kundernes personlige og finansielle aktiver. Hvis adgangskontrollen på ordreniveau ikke håndhæves korrekt, kan enhver bruger med adgang til systemet potentiel tilgå andre kunders historik og oplysninger.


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

<img src="RisikoMatrix.png" alt="Risikomatrice" width="600" />

Misbrugstilfælde 1

**Konsekvens:** 4 – farligt

**Sandsynlighed:** 3 - Muligt

**begrundelse:** Misbrugstilfældet kan medføre læk af følsomme kundoplsyninger på tværs af flere brugere, hvilket skaber stort tillidstab og potentielle lovmæssige konsekvenser (4). Det vurderes som muligt (3), da det foregår gennem normale brugerfunktioner efter oprettelse af konto, men kræver en moderat indsats samt den betingelse, at systemet ikke begrænser adgangen på ordreniveau.

**Beregnet risiko:** 12 Høj

**Håndtering:** Risikoen søges minimeret ved at gå videre til Trusselsmodellering og efterfølgende implementere relevante sikkerhedsforbedringer. 


**Misbrugstilfælde 2**

**Konsekvens:** 3 – Alvorligt

**Sandsynlighed:** 3 - Muligt

**begrundelse:** Misbrugstilfældet påvirker integriteten af en enkelt ordre med et afgrænset økonomisk tab og en midlertidig forringelse af bestillingsprocessen (3). Det vurderes som muligt (3), da det foregår i det almindelige bestillingsforløb, men kræver en moderat indsats og grundlæggende kendskab til, hvordan bestillingen afvikles.

**Beregnet risiko:** 9 Høj


**Håndtering:** Risikoen søges minimeret ved at gå videre til Trusselsmodellering og efterfølgende implementere relevante sikkerhedsforbedringer. 

**Antagelser**

- For brugstilfælde 1 antages det at følsomme oplysninger fremgår via kvittering/ordreroversigten.

- 

**usikkerhed og manglende viden:**

- Usikkerhed om systemets interne kontroller (MT 1.1 og 1.2): Da vurderingen foretages ud fra systemets overordnede funktioner før den tekniske analyse, ved vi endnu ikke, hvilke kontroller der allerede forhindrer uautoriseret adgang til ordrer eller sikrer, at ordre- og prisoplysninger ikke kan manipuleres. Dette afklares i næste trin gennem trusselsmodelleringen.


**Evaluering / prioritering:**

Højest prioriteret (MT 1 – Score 12): Uautoriseret adgang til andre brugeres ordrer og betalingsdata prioriteres øverst til videre analyse i trusselsmodelleringen (STRIDE), fordi konsekvensen ved et brud på fortroligheden af følsomme kundedata er høj (4), og adgangskravet kun er en almindelig brugerkonto.

Sekundær prioritering / evt. afgrænsning (MT 1.2 – Score 9): Manipulation af ordre- og prisoplysninger tages med som næste prioritet, hvis tidsrammen på tre uger tillader det. Fravælges det af tidsmæssige årsager, dokumenteres det som et projektmæssigt fravalg (ikke en formel risikoaccept på vegne af en risikoejer).



## Trusselsmodellering

**Arkitektur / Komponenter:**
- Browser (kunde/angriber)
- API / Webapplikation (ordre- og checkout-logik)
- Database (ordrer, kunder, leveringsadresser, betalingskortdata). 

**Tillidsgrænse 1:** API kontrollerer ikke browseren og må ikke stole på brugerinput eller parametre. 

**Tillidsgrænse 2:** Logisk/fysisk afgrænsning mellem applikationslogikken og datalageret, hvor data udveksles og gemmes. 


<img src="Arkitekturdiagram.png" alt="Risikomatrice" width="600" />


Relevante STRIDE-trusler og sikkerhedskrav
STRID DIAGRAM DFD

Information Disclosure (Videregivelse af information) 
Trussel / interaktion: En autentificeret bruger forespørger ordre-, leverings- eller kortdata via API'et, og API'et henter og udleverer data fra databasen uden at kontrollere, om ordren/dataene faktisk tilhører den anmodende bruger. 

**Aktiver:**: Ordredata, personlige oplysninger, leveringsadresse og betalingskortoplysninger. 

**Udledt sikkerhedskrav:**: API'et skal validere ejerskab/rettighed for den aktuelle bruger på enhver forespørgsel om ordre-, leverings- og kortdata, før data returneres. 

A01:2025 Broken Access Control
IDOR
BRUGT TAINT ANALYSIS MED SECURTIY CODE SCAN
objektmodel: afspejler virkeligheded. her modellerer vi ikke objekterr i programmet. men de ting som systemt skal afspejle i virkleigheden.
1 stamdata, 2 samlende objekter

domænodel. mere genral oversigt hvilke objekter og klasser syatemt skal indolde???????


## Implementering af sikkerhedsforbedringer

Implementering
Med udgangspunkt i den identificerede risiko (12 – Høj) og STRIDE-truslen Information Disclosure (IDOR / manglende ejerskabskontrol på ordreniveau) har vi implementeret server-side ejerskabskontrol i OrderRepository og opdateret CheckoutController, så ordrer kun udleveres, hvis de tilhører den aktuelt autentificerede bruger. Det sikrer, at et ordre-ID sendt fra klienten ikke i sig selv giver adgang til andres data.

Verifikation og begrænsninger
Vi har verificeret ændringen ved at teste applikationen efter implementeringen. Resultaterne dokumenterer, at ejerskabskontrollen blokerer uautoriseret opslag af ordrer. Verifikationen har den begrænsning, at 














<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>
<br>


UNIT TESTS?
data flow diagram?
data classificaition?
SDLC secure developmen lifecykle
ISO/IEC 27005
ISO/IEC 27005 deler risikostyring op i
fem trin, som denne guide også tager
udgangspunkt i:
• Etablering af kontekst – afdækning
af virksomhedens interne og eksterne
interessenter
• Identifikation af risici – interne og
eksterne risici
• Analyse af risici
• Evaluering af risici
• Håndtering af risici.
midterste 3 er risikovurdering
v ISO/IEC 27005 hele risikostyringsprocessen, mens tilgangen ’OCTAVE Allegro’5
arbejder med risikovurdering og derfor ikke
omfatter selve håndteringen af identificerede risici.

Kontektst tabel?? giver den meing? i har jo ikk lavet en kontekst først? iso/IEC 27005

Identifikation og beskrivelse af
informationssikkerhedsrisici
Den første proces handler om at lokalisere,
identificere og beskrive potentielle risici ved
at se på kilder til risici og potentielle hændelser. Formålet er at udarbejde en liste over
alle de risici, der kan hindre, påvirke eller
forsinke opfyldelsen af jeres mål eller true
jeres forretningsgrundlag. Når I skal udarbejde jeres risikoidentifikation, er der to tilgange,
I kan benytte jer af:
• Den hændelsesbaserede tilgang
• Den aktivbaserede tilgang.
vi bruger hændlesesbasere. har ikke indblik i virksomhedens aktiver eller? mby gå med aktivbaseret/ bruge en liste over forskllige ?trusselskataloger fra bl.a. ISO/IEC 27005 og NIST SP-800-30

Risikoejer for hver risiko


Hvis I arbejder med personoplysninger, er det
vigtigt at have fokus på overholdelsen af
persondataforordningen (GDPR). I den forbindelse kan det ved behandling af personoplysninger være nødvendigt, at I udarbejder
en risikovurdering, hvor I udregner konsekvensen ved en hændelse for den eller de personer, hvis oplysninger det handler om, i stedet
for fra jeres synspunkt. Dette kan standarden ISO/IEC 2913415 hjælpe med. Der er også
hjælp at hente i Datatilsynets vejledning
”Vejledende tekst om risikovurdering”, hvor
der er et særskilt afsnit om risikovurdering
set fra de registreredes perspektiv16.

ved risikoåndtering er der 4 muligheder 1accept 2 unggå 3 flytte dele risioken 4 forsøge minimere // cost benefit

Standarden ISO/IEC 2700218 indeholder en
lang række sikkerhedsforanstaltninger, der
kan anvendes som inspiration til at forebygge og håndtere risici. Ligeledes indeholder
sikkerdigital.dk og andre best practices19
også metoder, der kan bruges i risikohåndteringsfasen.

ISO/IEC 29134 Information technology –
Security techniques – Guidelines for privacy
impact assessment
Hvis man arbejder med persondata, kan det
være relevant at udføre en ’privacy impact
assesment’ (PIA). Den internationale standard ISO/IEC 29134 beskriver, hvordan en
sådan kan udføres og minder meget om
processen i ISO/IEC 27005. De største forskelle ligger primært i etablering af kontekst
og hvilke interessenter, der skal underrettes,
samt at man i forbindelse med konsekvensanalysen skal tage udgangspunkt i den persons interesser, som data omhandler, i stedet
for organisationens interesser. 

hva er der han har lagt ud ocatve allegro

DREAD er et akronym for
• Damage – Hvor alvorlig er truslen?
• Reproducibility – Hvor let er det at
gentage truslen?
• Exploitability – Hvor krævende er det
at udføre truslen?
• Affected users – Hvor mange brugere
vil blive berørt af truslen?
• Discoverability – Hvor let er det at
opdage truslen?
DREAD kan anvendes som et alternativ til
den tidligere beskrevne vurderingsmodel
(hvor man kigger på konsekvens og sandsynlighed) til at vurdere trusler og ka

OWASP Risk Rating Methodology

Erhvervsstyrelsens
IT-risikovurderingsværktøj
i risikostying doc er der eksmepler nederst røv fedt
ISO 27005 lol til det her

De sidste 5 CICD pipeline / unit tests