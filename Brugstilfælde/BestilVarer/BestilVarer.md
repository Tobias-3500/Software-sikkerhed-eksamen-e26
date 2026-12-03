# Hvordan kan sandsynligheden for misbrug af WebGoat.NET reduceres inden for en projektperiode på tre uger?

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

## Hvilke centrale brugstilfælde kan identificeres i WebGoat.NET? (Brugstilfælde)

**Kontekst: ???**

**Brugstilfælde:** Bestil varer til levering.

**Forudsætning:** Kunde har oprettet en konto.

**Beskrivelse:** Kunde fylder kurven med ønskede varer. Kunden går til checkout, udfylder personlige oplysninger og betalingskort. Kunde placerer ordrer og får en kvittering.

**Aktiver:** Betalingskort værdier, personlige oplysninger, Varer og leveringsadresse. 


## Hvordan kan de identificerede brugstilfælde misbruges? (Misbrugstilfælde)

Her er der anvendt en aktivbaseret tilgang, da vi i forvejen har indsigt i hvilke data systemet opererer med. Vi kan derved være konkrete med misbrugstilfælde. Hvorimod den hændelsesbaserede...

**Misbrugstilfælde:** Uautoriseret adgang til andre brugeres ordrer, leveringsoplysninger og kortdata.

- flere tilfælde?
- flere tilfælde?
- ...

**Forudsætning:** Aktør har adgang til applikationen med brugerkonto og kompetencer inden for misbrug af it-systemer.

**Beskrivelse:** Den ondsindede aktør tilgår bestillings- eller ordreoversigten i applikationen og forsøger at fremsøge eller tilgå ordrer, der tilhører andre kunder, for derigennem at få vist fortrolige aktiver i form af ordredetaljer, personlige oplysninger, leveringsadresse samt gemte betalingskortoplysninger.

**Foranstaltning:** Systemet verificerer, at en bruger er logget ind på sin konto (autentifikation), før ordre- og checkout-funktioner kan tilgås.

**Bemærkning:** Truslen udgør et direkte brud på fortroligheden af kundernes personlige og finansielle aktiver. Hvis adgangskontrollen på ordreniveau ikke håndhæves korrekt, kan enhver bruger med adgang til systemet potentiel tilgå andre kunders historik og oplysninger.


## Hvilke misbrugstilfælde bør prioriteres på baggrund af en risikovurdering? (Risikovurdering)

Til udarbejdelsen er der anvendt en kvalitativ tilgang, da vi ikke har fuld indsigt i virksomhedens aktiver.

**DREAD:** ???

**Risiko:** Konsekvens x sandsynlighed = Risiko

<img src="RisikoMatrix.png" alt="Risikomatrice" width="600" />

**Konsekvens:** 4 – Farligt

Misbrugstilfældet involverer personlige oplysninger, leveringsoplysninger og betalingskortoplysninger, hvilket kan medføre alvorlige økonomiske, juridiske og omdømmemæssige konsekvenser for forretningen og kunderne.


**Sandsynlighed:** 3 - Muligt

En angriber skal blot have adgang som bruger i systemet, og hvis der mangler ejerskabskontrol på ordreopslag, er det et realistisk scenarie at forsøge. 

**Beregnet risiko:** 12 Høj

**Evaluering / prioritering:** Risikoen vurderes som høj og prioriteres videre til minimering. 

**Håndtering:** Risikoen søges minimeret ved at gå videre til Trusselsmodellering og efterfølgende implementere relevante sikkerhedsforbedringer. 

**usikkerhed, antagelser og manglende viden:**
Risikovurderingen er gennemført med et kvalitativt grundlag med fokus på at prioritere misbrugstilfælde frem for præcise risikoværdier. vurderingen bygger på antagelsen om, at enhver autenficieret bruger kan forsøge at tilgå andre kunders ordrer og tilhørende oplysniger. Derudover er der usikkerhed omkring den præcise forretningsmæssige og juridiske omkostning. 

## Trusselsmodellering
DIAGRAMMER
1. Hvilke dele af virkeligheden skal afspejles i systemet?
2. Hvem skal bruge systemet?
3. Til hvad skal systemet anvendes og især hvorfor?
De tre områder repræsenteres af henholdsvis 1) objektmodellen, 2) aktørerne, som er i kontakt
med systemet, og 3) use cases.

**Arkitektur og tillidsgrænser:**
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


## Hvordan kan sandsynligheden for de prioriterede misbrugstilfælde reduceres gennem forbedringer af applikationens implementering? (Implementering af sikkerhedsforbedringer)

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