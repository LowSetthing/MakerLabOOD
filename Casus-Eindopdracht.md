
# EINDOPDRACHT ITVT-3.1OOD — CASUS “MAKERLAB” 

## 1. CONTEXT 

De hogeschool opent een **Makerlab** : een open werkplaats waar studenten en medewerkers apparaten kunnen gebruiken voor projecten. Het lab start met een paar apparaten, maar het aantal en de soorten apparaten zullen de komende jaren groeien. 

Op dit moment gaat alles via een gedeeld Excel-bestand en een mailbox. Dat gaat mis: dubbele reserveringen, mensen die zonder instructie de lasersnijder gebruiken en storingen die dagen in de mailbox blijven liggen. Daarnaast worden de kosten die medewerkers maken één keer per maand met de hand uit Excel gehaald en doorbelast aan opleidingen en onderzoeksprojecten. Daarbij wordt regelmatig iets dubbel of op het verkeerde budget geboekt. 

De labbeheerder vraagt jou een applicatie te bouwen waarmee gebruikers apparaten kunnen reserveren, het lab de regels kan handhaven, storingen snel bij de juiste persoon terechtkomen, medewerkers hun kosten kunnen declareren en de beheerder inzicht krijgt in het gebruik. 

## 2. HET DOMEIN 

De regels in dit hoofdstuk hebben een nummer ( **R1** , **R2** , …). Dit is je **testbasis** : in je testplan en testrapport verwijs je naar deze nummers. 

### **Apparaten** 

Elk apparaat heeft een naam, een locatie in het lab en een status ( _beschikbaar_ , _in onderhoud_ , _defect_ ). Bij de start zijn er vier soorten apparaten: 

|**Apparaat**|**Kostenberekening**|**Max. sessieduur**|**Bijzonderheden**|
|---|---|---|---|
|**3D-printer**|€ 0,05 per gram<br>filament + € 0,50 per<br>begonnen uur|12 uur|Filamenttype (PLA/<br>PETG) verplicht|
|**Lasersnijder**|€ 1,00 per begonnen<br>10 minuten|2 uur|**Certificaat vereist**|
|**Soldeerstation**|Gratis|4 uur|–|



|**Apparaat**|**Kostenberekening**|**Max. sessieduur**|**Bijzonderheden**|
|---|---|---|---|
|**VR-set**|€ 2,00 per sessie<br>(vast)|1 uur|15 minuten<br>schoonmaaktijd tussen<br>sessies|



Het lab wil volgend jaar nieuwe apparaattypen toevoegen **zonder dat bestaande code ingrijpend moet veranderen.** 

### **Gebruikers** 

Er zijn drie rollen: **student** , **medewerker** en **labbeheerder** . Een medewerker kan daarnaast **budgethouder** zijn van een of meer kostenplaatsen (zie Declaraties). 

Een gebruiker kan een certificaat hebben voor een apparaattype. De labbeheerder reikt het uit na een instructie. 

### **Reserveringen** 

Een gebruiker reserveert een apparaat voor een tijdvak. Een reservering wordt geweigerd als een van de volgende regels wordt overtreden. De gebruiker krijgt een duidelijke melding **waarom** . 

- **R1** Het tijdvak overlapt niet met een andere reservering op hetzelfde apparaat. 

- 

- **R2** De sessieduur is niet langer dan de maximale sessieduur van het apparaattype. 

- **R3** Het apparaat heeft de status _beschikbaar_ . 

- 

- **R4** Als het apparaattype een certificaat vereist, heeft de gebruiker een certificaat dat **gedurende de hele sessie** geldig is. Een certificaat is één jaar geldig vanaf de datum van uitreiking. 

- **R5** Bij een VR-set zit er minimaal 15 minuten tussen het einde van de vorige reservering en het begin van de nieuwe. 

- **R6** Een gebruiker die drie keer niet is komen opdagen ( _no-show_ ) binnen 30 dagen, kan 14 dagen lang niet reserveren, gerekend vanaf de derde no-show. 

### **Kosten** 

Na afloop registreert de gebruiker het werkelijke gebruik (begin- en eindtijd, bij een 3D-printer ook het aantal grammen filament). Het systeem berekent dan de kosten. 

- **R7** De kosten per apparaattype staan in de tabel hierboven. “Begonnen” eenheden worden naar boven afgerond (61 minuten printen = 2 uur). 

- **R8** Het tarief hangt af van de rol: studenten betalen 100%, medewerkers 50%. Externe projectpartners betalen 150%; zij worden ingeschreven door een medewerker. Het lab wil later ook andere tariefvormen kunnen invoeren (bijv. een daltarief). 

- **R9** Alleen het eindbedrag wordt afgerond, op hele centen. 

### **Storingsmeldingen** 

Iedere gebruiker kan een storing melden met een omschrijving, een **categorie** ( _mechanisch_ , _elektrisch_ , _software_ , _gebruikersfout_ ) en een **urgentie** ( _laag_ , _normaal_ , _hoog_ ). 

- **R10** Een melding met urgentie _hoog_ zet het apparaat direct op _defect_ . Alleen de labbeheerder kan een apparaat weer op _beschikbaar_ zetten. 

Als de status van een apparaat verandert, krijgen verschillende partijen bericht: gebruikers met een toekomstige reservering op dat apparaat, de labbeheerder en een log (auditspoor). Waarschijnlijk komen er later meer partijen bij. 

### **Declaraties** 

Medewerkers betalen de kosten van een sessie niet zelf. Ze **declareren** die op een **kostenplaats** : het budget van een opleiding, minor of onderzoeksproject. De labbeheerder beheert de kostenplaatsen. Een kostenplaats heeft: - een code (bijv. <mark>`LEC-DIG-2026` )</mark> en een naam; - een budget in euro’s; - een geldigheidsperiode; - een budgethouder (een medewerker); - een lijst medewerkers die erop mogen declareren. 

Een declaratie hoort bij precies één afgeronde sessie. Een declaratie doorloopt de statussen 

hieronder. Alleen de getekende overgangen zijn toegestaan. 

```
          indienen              goedkeuren               verwerken
Concept ───────────► Ingediend ───────────► Goedgekeurd ───────────► Verwerkt
   ▲                     │
   │   aanpassen         │ afkeuren (met reden)
   └──────── Afgekeurd ◄─┘
```

- **R11** Alleen medewerkers kunnen declareren, en alleen op een kostenplaats waarvoor ze gemachtigd zijn. Sessies van een externe projectpartner worden gedeclareerd door de medewerker die de partner heeft ingeschreven. 

- **R12** Op de datum van de sessie valt die binnen de geldigheidsperiode van de kostenplaats. 

- **R13** Een sessie kan maar op één declaratie staan; een afgekeurde declaratie telt niet mee. 

- **R14** Een declaratie tot en met € 50,00 wordt bij indienen automatisch goedgekeurd. Een hoger bedrag moet de budgethouder goedkeuren. 

- **R15** Een budgethouder keurt nooit een eigen declaratie goed. In dat geval keurt de labbeheerder goed (functiescheiding). 

- **R16** Een declaratie wordt niet goedgekeurd als het resterende budget van de kostenplaats daardoor negatief wordt. Zodra 80% van het budget is goedgekeurd of verwerkt, krijgt de budgethouder een waarschuwing. 

- **R17** Alleen de labbeheerder kan goedgekeurde declaraties op _Verwerkt_ zetten; dat doet hij of zij één keer per maand voor alle goedgekeurde declaraties. Een verwerkte declaratie kan niet meer veranderen. 

### **Bestaande gegevens** 

De labbeheerder levert het huidige Excel-bestand aan als **CSV-export** met de apparaten en reserveringen van het afgelopen halfjaar. Het formaat ligt vast en wijkt af van je eigen model: Nederlandse datumnotatie, apparaattype als vrije tekst, kosten met een komma. Je moet deze gegevens kunnen importeren, en die import moet je ook opnieuw kunnen uitvoeren. Regels die niet te importeren zijn, leiden niet tot het afbreken van de import maar worden gerapporteerd. 

### **Rapportage** 

De labbeheerder wil per maand zien: gebruik per apparaat (uren), opbrengst per apparaat en per gebruikersrol, gedeclareerde bedragen per kostenplaats, het aantal storingen per categorie en het aantal no-shows. 

## 3. EISEN 

### **Functioneel (MoSCoW)** 

|**#**|**Eis**|**Regels**|**Prio**|
|---|---|---|---|
|F1|Apparaten (alle vier<br>typen) beheren door<br>labbeheerder|–|Must|
|F2|Reserveren met alle<br>weigerregels en<br>duidelijke foutmelding|R1–R5|Must|
||Werkelijk gebruik|||
|F3|registreren en kosten<br>berekenen|R7–R9|Must|
|F4|Inloggen; functionaliteit<br>afhankelijk van rol|–|Must|
|F5|Certificaten uitreiken<br>en intrekken|R4|Must|
|F6|Storing melden en<br>afhandelen|R10|Must|
||Declaraties indienen,|||
|F7|goedkeuren/afkeuren<br>en verwerken|R11–R15, R17|Must|



|**#**|**Eis**|**Regels**|**Prio**|
|---|---|---|---|
|F8|Notificaties bij<br>statuswijziging<br>apparaat (minimaal: in-<br>app + log)|–|Should|
|F9|Budgetbewaking op<br>kostenplaatsen|R16|Should|
|F10|Import van legacy-CSV|–|Should|
|F11|No-show-registratie<br>en tijdelijke blokkade|R6|Could|
|F12|Maandrapportage voor<br>de labbeheerder|–|Could|
|F13|Export van rapportage<br>(CSV/PDF)|–|Won’t (deze versie)|



### **Niet-functioneel** 

|**#**|**Eis**|
|---|---|
|NF1|De applicatie is geschreven in C# (.NET 8 of<br>hoger) en volgt een gelaagde architectuur<br>(minimaal: domein, applicatie/services,<br>infrastructuur, presentatie).|
|NF2|Domeinlogica (alle regels R1–R17) is volledig te<br>testen**zonder**database of webserver.|
|NF3|Gegevens worden opgeslagen in een relationele<br>database via Entity Framework Core met<br>migrations.|
|NF4|De applicatie draait in een container en wordt via<br>een CI/CD-pipeline (build → test → deploy)<br>uitgerold naar een cloudomgeving. De pipeline<br>faalt als tests falen.|
|NF5|Wachtwoorden worden nooit plain-text<br>opgeslagen; secrets staan niet in de repository.|



|**#**|**Eis**|
|---|---|
|NF6|Alle invoer wordt gevalideerd. Een gebruiker kan<br>alleen gegevens inzien of wijzigen waar hij of zij<br>recht op heeft (eigen reserveringen en<br>declaraties; een budgethouder ook de declaraties<br>op de eigen kostenplaatsen; de labbeheerder<br>alles).|
||Fouten worden afgehandeld zonder dat de<br>gebruiker een stacktrace ziet; fouten en|
|NF7|belangrijke gebeurtenissen (o.a. elke<br>statuswijziging van een declaratie) worden<br>gestructureerd gelogd.|
|NF8|De applicatie heeft een health-check-endpoint.|



## 4. KWALITEIT EN TESTEN 

Testen is in deze opdracht geen sluitstuk. Het loopt vanaf week 1 mee en volgt het testproces uit de lessen: **testbasis → risico’s → testcondities → testgevallen → testplan → uitvoering → bevindingen → rapportage** . Je werkt dit uit in je verslag (testplan en testrapportage) en in je repository. 

|**Stap**|**Wat lever je op**|**Eisen**|
|---|---|---|
|**Review testbasis**|Lijst met onduidelijkheden,<br>tegenstrijdigheden en<br>ontbrekende regels in deze<br>casus, met de aanname die je<br>daarbij doet.|De casus is bewust niet volledig.<br>Minimaal 5 punten.|
|**Productrisicoanalyse**|Risico’s per eis (F/NF),<br>beoordeeld op kans en impact,<br>in een risicomatrix.|Uit de matrix volgt hoe grondig<br>je elke eis test (testintensiteit).|
|**Testcondities**|Per regel (R1–R17) en per eis:<br>wat moet er getest worden?|Elke conditie verwijst naar een<br>regel of eis.|
|**Testtechnieken**|Testgevallen ontworpen met<br>een expliciete techniek.|Minimaal:**equivalentieklassen**<br>**+ grenswaarden**(bijv. R2, R4, R7,<br>R14), een**beslissingstabel**(bijv.<br>R1–R5 of R14–R15) en een<br>**toestandsovergangstest**<br>(declaratiestatus, inclusief<br>ongeldige overgangen).<br>Daarnaast**exploratief testen**<br>van de CSV-import.|



|**Stap**|**Wat lever je op**|**Eisen**|
|---|---|---|
|**Testgevallen**|ID, testconditie, precondities,<br>invoer/stappen, verwacht<br>resultaat.|Elk testgeval verwijst naar een<br>conditie.|
|**Testplan**|Scope, aanpak per testniveau<br>(unit, integratie, systeem,<br>acceptatie), testomgeving<br>(OTAP), tools, planning, entry-<br>en exitcriteria.|Inleveren in week 3.15.|
|**Traceerbaarheid**|Matrix: eis/regel → conditie →<br>testgeval → resultaat →<br>bevinding.|Je kunt voor elke Must-eis laten<br>zien hoe die is getest.|
|**Uitvoering**|Unit- en integratietests<br>automatisch in de pipeline;<br>systeem- en acceptatietests<br>als script, handmatig of<br>geautomatiseerd uitgevoerd op<br>de testomgeving.|Werkelijk resultaat en pass/fail<br>vastgelegd.|
|**Bevindingen**|Elk defect als issue in de<br>repository: stappen om te<br>reproduceren, verwacht/<br>werkelijk, severity en priority.|De fix verwijst naar het issue;<br>daarna een hertest en een<br>regressietest.|
|**Testrapport**|Uitgevoerd/geslaagd/gefaald,<br>dekking (code coverage én<br>eisendekking), open defecten<br>met impact, advies over<br>vrijgave.|Toetst het resultaat aan je<br>exitcriteria.|



## 5. WERKWIJZE EN PLANNING 

Je werkt individueel aan dit project. De opdracht groeit mee met de lessen; elke week voeg je iets toe. Reken op ongeveer **4 uur per week** naast de lessen. Je commit minimaal wekelijks; je commitgeschiedenis is onderdeel van de beoordeling. 

|**Lesweek**|**Thema les**|**Bouwen**|**Testen**|
|---|---|---|---|
|**3.10**(wk 46)|Opdrachtenweek|Repository opzetten.<br>Eerste klassendiagram.<br>Apparaat-hiërarchie,<br>`Gebruiker` ,<br>`Reservering` en<br>kostenberekening (R7–<br>R9) als pure C#-<br>klassen.|Review van de testbasis:<br>onduidelijkheden +<br>aannames.|
|**3.11**(wk 47)|Risico’s en<br>testcondities|Weigerregels R1–R5<br>met eigen exceptions.|Productrisicoanalyse +<br>risicomatrix.<br>Testcondities voor R1–<br>R9.|
|**3.12**(wk 48)|Testvormen|Tarief per rol<br>uitwisselbaar maken<br>(R8).|Unittestproject (xUnit/<br>NUnit). Testgevallen met<br>equivalentieklassen,<br>grenswaarden en een<br>beslissingstabel; waar<br>mogelijk test-first.|
|**3.13**(wk 49)|Testuitvoer en<br>rapportage|Kostenplaatsen en<br>declaraties in het<br>domein (R11–R15, R17).<br>Notificaties bij<br>statuswijziging<br>apparaat.|Toestandsovergangstest<br>voor declaraties.<br>Gevonden defecten als<br>issues (severity/<br>priority). Eerste testlog.|
|**3.14**(wk 50)|Architectuur en UML|Opsplitsen in lagen/<br>projecten,<br>dependency injection.|UML: component-,<br>sequentie- (bijv.<br>“declaratie indienen en<br>goedkeuren”) en<br>toestandsdiagram<br>(declaratie).|
|**3.15**(wk 51)|Opdrachtenweek|CSV-import met<br>foutafhandeling.<br>Storingsmeldingen<br>(R10).|**Testplan inleveren**,<br>inclusief<br>traceerbaarheidsmatrix.<br>Exploratieve test van de<br>import.|
|_Kerstvakantie_||_(optioneel inlopen)_||



|**Lesweek**|**Thema les**|**Bouwen**|**Testen**|
|---|---|---|---|
|**3.16**(wk 2)|Web, ORM,<br>documenteren|ASP.NET Core-<br>webapplicatie, EF Core<br>+ migrations,<br>authenticatie en rollen<br>(incl. budgethouder<br>per kostenplaats).|Integratietests (API/<br>database). Autorisatie<br>testen: kan gebruiker A<br>bij gegevens van B?|
|**3.17**(wk 3)|OTAP, containers, CI/<br>CD|Dockerfile + docker-<br>compose. Pipeline die<br>bouwt en tests draait.|Tests als quality gate in<br>de pipeline; coverage-<br>rapport.<br>Systeemtestscripts<br>schrijven.|
|||Deploy naar de cloud,<br>secrets via<br>environment variables,|Systeem- en<br>acceptatietests<br>uitvoeren op de<br>cloudomgeving.<br>**Peertest:**test 1 uur de<br>applicatie van een|
|**3.18**(wk 4)|Deployment|health check, logging/<br>monitoring.<br>Budgetbewaking (R16)<br>indien tijd.|medestudent en meld<br>bevindingen als issues<br>in diens repository.<br>Security-evaluatie (bijv.<br>OWASP Top 10-<br>checklist). Testrapport<br>afronden.|
|**3.19–3.20**|Eindoplevering en<br>assessment|Verslag + applicatie<br>opleveren;<br>assessment.||



## 6. OP TE LEVEREN 

**1. Link naar de repository** (docent heeft leesrechten), met een README die beschrijft hoe de applicatie lokaal gestart wordt. Bevindingen staan als issues in de repository. 

**2. URL van de draaiende applicatie** in de cloud, plus testaccounts per rol (inclusief een budgethouder). 

**3. Verslag** volgens de toetsopdracht: 

   - testplan (hoofdstuk 4: testbasisreview, risicoanalyse, condities, technieken, testgevallen, traceerbaarheid); 

   - testrapportage; 

   - technisch rapport (incl. UML, databaseontwerp, security-evaluatie). 

   - 

**4. Verantwoording AI-gebruik** conform de OER (niveau 0/1). 

## 7. ASSESSMENT 

Tijdens het assessment demonstreer je de applicatie, bespreek je je code en verslag en beantwoord je vragen. **Daarnaast voer je ter plekke een kleine uitbreiding uit** op je eigen code (zonder AI), inclusief de bijbehorende tests. Een goed ontworpen applicatie maakt zo’n uitbreiding klein en overzichtelijk. Dat is precies wat we willen zien. 

