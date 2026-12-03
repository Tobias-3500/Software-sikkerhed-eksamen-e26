
2. GIver det mening at inddrage problemformuleringen i fremlæggelsen?

3. bør jeg kun gennemgå 1 enkelt misbrugstilfælde? eller alle 3?

- have flere misbrugstilfælde til hver brugstilfælde men kun gå i dybden med 1?

4. afgrænsning være samlet eller under hvert brugstilfælde?
samlet afgrænsning..

5. Der står i eksamensbeskrivelsen "Der skal skabes en forståelse af applikationens kontekst, centrale formål og funktionalitet." Er kontekst ment som konteksten beskrevet i "guide-til-risikostyring-dansk-standard.pdf" eller som i Del 2 intro til ....
har vi allerede..

6. Brugstilfælde diagram? der er ikke rigtig identificeret nogle eksterne afhængigheder (mitid / lign)
ja mby

7. Under foransatltning i misbrugstilfælde? giver det mening at skrive sådan`? tager det ufgangspunkt i vi allerde tildels har testet applikationen? eller på en formodning vi har? Den vi beskriver er ikke en ekstern afhængighed
nej tak

- hvor i kæden er det vi kontrollere i kodne om sårbaheden er til stede? hvor i processen laver vi ikke antagelser mere...
efter trusselsmoddelering

8. Ok med de tre spørgsmål at være halvt besvaret i repositoriÅ? så man bare kna pull dem up og snak ud fra nogle stikord?

9. Ville en objekt/domænemoderlinger være et plus?? giver de mening mellem trusselvmodderling og implemetering?
- 

10. Til risikomatricen? ville det give mening at lave en custom matrice? eller læner det sig mere op af risikostyringen? vi har jo ikke 
indsigt i hele vikrsomhedens aktiver?? altsaa mere kvalitattiv tilgang?'

- iver det mening her at opsætte parametre for om en risko skal håndteres? feks alt over 10 skal håndteres? mere risikistyring??

11. Vi bruger en aktivbaseret tilgang da vi har insigt i den data som systemt opererer med? eller er det mere en hændelsebasret tilgang? modsigende den kvalitatoive tilgang???

hændelsesbaseret

13. giver det mening her at opsætte parametre for om en risko skal håndteres? feks alt over 10 skal håndteres?

14. DREAD analyse til trusselvvurdeing/priotering
Kan backfire

15. bør have flere misbrugstilfælde til pritering? men ikke gå i dybden med alle?
2

16. metoden til hvordqn vi frinder frem til sårbahheden? statisk kode analyse eller ? skal det det udformes.. ()
snuk codeql




Undlad at inddrage problemformuleringen.
Vis et diagram over brugstilfældene, og gå i dybden med ét af dem.
Analysér de tilhørende misbrugstilfælde.


Trusselsmodellering og risikostyring
Misbrugstilfælde og trusselsmodellering skal formuleres, så alle i virksomheden kan forstå dem.
Undersøg validering mellem browser og API.
Undersøg brugerkontoen mellem API og database.
Undersøg primært API'et, da det er det første kontaktpunkt.
Undersøg TLS, TCP og autentifikation mellem API og database.
Anvend 4-trinsmodellen fra ISO 27005 ved databaseangrebsvektoren (risikostyring).
Efter trusselsmodelleringen undersøges de konkrete sårbarheder.


Domænemodellering og implementering
Domæneprimitiver skal anvendes under implementeringen i forbindelse med inputvalidering.
Gennemgå Martins slides om domænemodellering, og undersøg, hvordan modellerne skal implementeres.
Domænemodelleringen skal kunne anvendes aktivt i vores implementering.
Relevant materiale: Gruppeøvelse – Domænemodellering.


Softwarescanning
Anvend Snyk og CodeQL til sikkerhedsscanning af softwaren.

