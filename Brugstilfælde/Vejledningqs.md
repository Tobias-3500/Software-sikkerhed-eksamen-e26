

øvelser



https://its-software-sikkerhed-90b345.gitlab.io/exercises/13_Gruppe_%C3%B8velse_Udarbejde_Trusselsmodellering_til_web_applikation/#velser

https://its-software-sikkerhed-90b345.gitlab.io/exercises/16_Gruppe_%C3%B8velse_dom%C3%A6ne_modellering/

https://ucl.itslearning.com/plans/courses/24388/plan/797679?BackDestination=3&TopicId=92824

https://its-software-sikkerhed-90b345.gitlab.io/weekly/ww_40/#kompetencer

https://its-software-sikkerhed-90b345.gitlab.io/weekly/ww_41/#velser

https://its-software-sikkerhed-90b345.gitlab.io/weekly/ww_43/#velser

https://its-software-sikkerhed-90b345.gitlab.io/weekly/ww_44/#frdigheder

https://its-software-sikkerhed-90b345.gitlab.io/weekly/ww_45/#onsdag

1. bør jeg kun gennemgå 1 enkelt misbrugstilfælde? eller alle 3?
- ja gennemgå gerne 2 løbende

2. afgrænsning være samlet eller under hvert brugstilfælde?
samlet afgrænsning..


3. Brugstilfælde diagram? der er ikke rigtig identificeret nogle eksterne afhængigheder (mitid / lign)
- eventuul præsenter de 3 med et diagram

4. hvor i kæden er det vi kontrollere i kodne om sårbaheden er til stede? hvor i processen laver vi ikke antagelser mere...
 - efter trusselsmoddelering

5. Ville en objekt/domænemoderlinger være et plus?? giver de mening mellem trusselvmodderling og implemetering?
- ja eventuel efter trusselsmodelering..

6. Til risikomatricen? ville det give mening at lave en custom matrice? eller læner det sig mere op af risikostyringen? vi har jo ikke 
indsigt i hele vikrsomhedens aktiver?? altsaa mere kvalitattiv tilgang?'
- der skal opsættes parametre for hvad eks KAtastrofal betyder

7. Vi bruger en aktivbaseret tilgang da vi har insigt i den data som systemt opererer med? eller er det mere en hændelsebasret tilgang? modsigende den kvalitatoive tilgang???
- hændelsesbaseret

8. metoden til hvordqn vi frinder frem til sårbahheden? statisk kode analyse eller ? skal det det udformes.. ()
- snuk codeql


Undersøg validering mellem browser og API. (til diagrammet)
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

