
## Brugstilfælde

Hændelsesbaseret tilgang...

**Brugstilfælde: 1** Bestil varer til levering.

**Forudsætning:** Kunde har oprettet en konto.

**Forløb:** Kunde fylder kurven med ønskede varer. Kunden går til checkout, udfylder personlige oplysninger og betalingskort. Kunde placerer ordrer og får en kvittering.

**Aktiver:** Betalingskort værdier, personlige oplysninger, Varer og leveringsadresse. 


## Misbrugstilfælde

**Misbrugstilfælde:**

1. Uautoriseret adgang til andre brugeres ordrer, leveringsoplysninger og kortdata.

**Tilknyttet brugstilfælde: 1**

**Forudsætning:** Aktør har adgang til applikationen med brugerkonto og kompetencer inden for misbrug af it-systemer.

**Forløb:** Den ondsindede aktør tilgår bestillings- eller ordreoversigten i applikationen og forsøger at fremsøge eller tilgå ordrer, der tilhører andre kunder, for derigennem at få vist fortrolige aktiver i form af ordredetaljer, personlige oplysninger, leveringsadresse samt gemte betalingskortoplysninger.

**Konsekvens:** Truslen udgør et direkte brud på fortroligheden af kundernes personlige og finansielle aktiver. Hvis adgangskontrollen på ordreniveau ikke håndhæves korrekt, kan enhver bruger med adgang til systemet potentiel tilgå andre kunders historik og oplysninger.

2. Manipulation af ordre- eller prisoplysninger under bestilling (f.eks. ændre varepris til 0 kr. eller ændre leveringsadresse på en eksisterende ordre).

**Tilknyttet brugstilfælde: 2**

**Forudsætning:** Aktør har adgang til applikationen med brugerkonto og kompetencer inden for misbrug af it-systemer.

**Forløb:** Den ondsindede aktør placerer en ordrer vi hjemmesiden. Inden ordren sendes til systemet ændres der på
varepris eller anden oplysning for at købe varer til reduceret pris.

**Konsekvens:** Truslen udgør et direkte brud på integriteten af ordrerdetaljer i webshoppen. Hvis ordrerdetaljerne ikke kontrolleres af systemet, kan dette potentielt udnyttes til finansiel svindel.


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

**Misbrugstilfælde 1**

**Konsekvens:** 3 – Alvorligt

**Sandsynlighed:** 4 - Sandsynligt

**begrundelse:** Misbrugstilfældet påvirker fortrologheden af en eller flere ordre med en midlertidig forringelse af bestillingsprocessen (3). Det vurderes som sandsynligt (3), da det foregår i det almindelige bestillingsforløb, og kun kræver en begrænset indsats eller simpel nysgerrighed.

**Beregnet risiko:** 12 Høj



**Misbrugstilfælde 2**

**Konsekvens:** 3 – Alvorligt

**Sandsynlighed:** 3 - Muligt

**begrundelse:** Misbrugstilfældet påvirker integriteten af en enkelt ordre med et afgrænset økonomisk tab og en midlertidig forringelse af bestillingsprocessen (3). Det vurderes som muligt (3), da det foregår i det almindelige bestillingsforløb, men kræver en moderat indsats og grundlæggende kendskab til, hvordan bestillingen afvikles.

**Beregnet risiko:** 9 Høj


**Antagelser**

- For brugstilfælde 1 antages det at følsomme oplysninger fremgår via kvittering/ordreroversigten.

- For brugstilfælde 2 antages det at ordrerdetaljer ikke kontrolleres i systemet.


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


<img src="dia1.png" alt="Risikomatrice" width="600" />


Information Disclosure
Trussel / interaktion: En autentificeret bruger forespørger ordre-, leverings- eller kortdata via API'et, og API'et henter og udleverer data fra databasen uden at kontrollere, om ordren/dataene faktisk tilhører den anmodende bruger. 


**Udledt sikkerhedskrav:**: API'et skal validere ejerskab/rettighed for den aktuelle bruger på enhver forespørgsel om ordre-, leverings- og kortdata, før data returneres. 

<img src="dia2.png" alt="Risikomatrice" width="600" />


Tampering 
Trussel / interaktion: En aitentificeret bruger ændre i sin ordrerforsprøgsel. Aktøren kan gennefører en ordrer med et lavere prissæt.


**Udledt sikkerhedskrav:** API'et må ikke stole på priser, rabatter eller ordrebeløb sendt fra klienten, men skal beregne og validere dem på serversiden ud fra autoritative data i databasen.


## Implementering af sikkerhedsforbedringer

**Hvad er der galt?**: I CheckoutController ligger Receipt metoden hvor en bruger kan angive et vilkårligt id-værdi, som tilsidesætter OrderId fra sessionen, og i OrderRepository slås ordren alene på baggrund af OrderId, uden at kontrollerer, om den tilhører den aktuelle kunde.

<img src="GammelControllerMetode.png" alt="Risikomatrice" width="600" />

**manglende Ejerskabskontrol på CustomerId:** Order-modellen har feltet CustomerId, men koden verificere ikke, om order.CustomerID mather den autenficerede kunde.

<img src="CusId.png" alt="Risikomatrice" width="600" />

**Usikker fejlhåndtering ved manglende match**: _context.Orders.Single(...) kaster en InvalidOperationException, hvis et opslag ikke rammer præcis én række, i stedet for at håndtere manglende adgang/fund kontrolleret. Tung og unødvendig fejlhåndtering. Giver angriber præg om ordren eksistere.


<img src="fejl.png" alt="Risikomatrice" width="600" />

**Manglende værdi-invarians ved indgang:** Ugyldige ordrenumre (f.eks. 0 eller negative tal) stoppes ikke tidligt med et tydeligt domæneprimitiv.


**STRIDE & OWASP Top 10:** Knyttet til Broken Access Control / Information Disclosure, fordi en bruger kan tilgå andres ordre-, leverings- og betalingsoplysninger.

**Fagligt grundlag**

For at sikre en metodisk begrundet løsning tog vi udgangspunkt i OWASP ASVS Application Security standard 5.0.0 (v5.0.0-8.2.2 og v5.0.0-8.3.1), som stiller krav om adgangskontrol på objektniveau i et betroet serverlag. Til selve kodeimplementeringen fulgte vi anbefalingerne fra OWASP Insecure Direct Object Reference Prevention Cheat Sheet, hvor opslaget på ordren (Receipt / GetOrderById) begrænses til den autentificerede brugers egne ordrer.

 **OWASP ASVS 5.0.0 krav 8.2.2**:Adgang til specifikke dataobjekter (Order) skal begrænses til brugere med eksplicit tilladelse/ejerskab for at afhjælpe IDOR og BOLA.

 <img src="8.2.2.png" alt="Risikomatrice" width="600" />

 **OWASP ASVS 5.0.0 krav 8.3.1:** Autorisationsregler skal håndhæves i et betroet serverlag (controller/repository) og ikke bero på værdier, brugeren selv kan manipulere.

<img src="3.3.1.png" alt="Risikomatrice" width="600" />

**OWASP Insecure Direct Object Reference Prevention Cheat Sheet:** Opslag skal begrænses til den aktuelle brugers egne objekter ud fra en betroet server-identitet, og forespørgsler uden ejerskab skal afvises sikkert uden at afsløre, om ordren findes hos en anden bruger.

**Secure by Design (domæneprimitiver, domæneexceptions og neutral fejlhåndtering):** I stedet for at lade rå værdier og generiske framework-exceptions drive flowet indfører vi et OrderId-domæneprimitiv (> 0), en domænespecifik OrderNotAccessibleException (arvet fra AbstractWebGoatException) og en klar adskillelse mellem interne fejloplysninger og brugervendte beskeder.



**Identificér kunden sikkert på serversiden:** CheckoutController.Receipt bruger GetCustomerOrAddError() til at finde den aktuelle kunde via _userManager.GetUserName(User) og _customerRepository.GetCustomerByUsername(username) og stopper med fejl i ModelState, hvis kunden ikke kan identificeres.

<img src="GammelControllerMetode.png" alt="Risikomatrice" width="600" />


<img src="ConCon.png" alt="Risikomatrice" width="600" />

**Håndhæv værdi-invarians med OrderId:** Når et ordrenummer er fundet (id eller session), pakkes det ind i domæneprimitivet OrderId (readonly record struct), som kræver value > 0 og ellers kaster ArgumentOutOfRangeException.

<img src="pri.png" alt="Risikomatrice" width="600" />

**Bind ordreopslaget til både orderId og customerId:** OrderRepository.GetOrderByIdForCustomer(OrderId orderId, string customerId) bruger .SingleOrDefault(o => o.OrderId == orderId.Value && o.CustomerId == customerId) i stedet for .Single(...).

<img src="GammelRepositoryMetode.png" alt="Risikomatrice" width="600" />


<img src="RepNew.png" alt="Risikomatrice" width="600" />

**Kast domæneexception og vis en neutral besked til brugeren:** Hvis ingen ordre matcher både OrderId og CustomerId, kastes OrderNotAccessibleException (med OrderId og CustomerId til intern kontekst/test/logning). I Receipt fanges både ArgumentOutOfRangeException og OrderNotAccessibleException, og brugeren får en neutral besked i ModelState ("The requested order could not be displayed.") uden at afsløre, om ordren findes hos en anden kunde.

<img src="excep.png" alt="Risikomatrice" width="600" />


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
skrive ind en unique identifer havde været bedre men er uden for scope hr lavet et domin primitive

Handling failures securlet dan bergh reference secure by design

Vi har at gøre med en Business exception. da vi forsøger at brydde en domæneregel.
bør have en technical exception also?'
lave e domain exception?
timeout tid på den

UNIT TESTS?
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

OWASP Risk Rating Methodology

Erhvervsstyrelsens
IT-risikovurderingsværktøj
i risikostying doc er der eksmepler nederst røv fedt
ISO 27005 lol til det her

