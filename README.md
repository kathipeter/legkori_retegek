# Légköri rétegek szimulációja

Kathi Péter  
2026. 06. 06.

## Leírás

A program célja egy egymás felett elhelyezkedő ózon, oxigén és szén-dioxid rétegekből álló légkör viselkedésének szimulálása különböző időjárási viszonyok (zivataros, napos, egyéb) hatására. A szimuláció egy-egy lépése során először minden réteg egymástól függetlenül reagál az aktuális időjárásra az alábbi szabályok szerint, majd az átalakult anyagmennyiségek alulról felfelé haladva felszállnak.

| Időjárás / Anyag | Ózon | Oxigén | Széndioxid |
| :--- | :--- | :--- | :--- |
| **Zivataros** | - | 50% ózonná | - |
| **Napos** | - | 5% ózonná | 5% oxigénné |
| **Más** | 5% oxigénné | 15% széndioxiddá | - |

A felszálló anyagmennyiség a felette lévő első ugyanolyan típusú, de nem éppen felszálló réteget vastagítja; amennyiben ilyen nincs, és a vastagsága eléri a legalább 0,5 km-t, új rétegként a légkör legtetejére kerül. Egyetlen meglévő réteg vastagsága sem csökkenhet 0,5 km alá: ha ez bekövetkezne, a megmaradt réteg is felszáll és egyesül a felette lévő első azonos anyagú réteggel, vagy annak hiányában megszűnik. A szimuláció addig fut, amíg valamelyik gázfajta teljesen el nem tűnik a légkörből.

## Terv

A feladat központi eleme, amikor az időjárás megváltozik, amire a rétegek reagálnak az időjárási viszonytól függően.

### Használati eset diagram (Use Case)

```mermaid
flowchart LR
    Legkor((Légkör))
    Idojaras((Időjárás))
    
    UC1([Rétegek felszállása])
    UC2([Rétegek reagálása])
    UC3([Időjárási viszony megváltoztatása])
    
    Legkor --- UC1
    Legkor --- UC2
    UC1 -.->|&lt;invokes&gt;| UC2
    UC2 -.->|&lt;include&gt;| UC3
    UC3 --- Idojaras
```

A szimuláció egy lépése során a főprogram, a légkör, valamint az egyes légrétegek és az időjárás között zajlik kommunikáció.

### Szekvenciadiagram

```mermaid
sequenceDiagram
    participant F as Főprogram
    participant I as Időjárás
    participant L as Légkör
    participant LR as Légréteg
    participant IV as IdőjárásVisitor

    F->>I: changeState(aktuálisIdojaras)
    activate I
    I-->>F: 
    deactivate I

    F->>L: szimulációLépés(aktuálisIdojaras)
    activate L
    loop minden rétegen
        L->>LR: Accept(aktuálisIdojaras)
        activate LR
        LR->>IV: Visit(self)
        activate IV
        IV-->>LR: Légréteg
        deactivate IV
        LR-->>L: Légréteg
        deactivate LR
    end
    L->>L: felszállásÉsEgyesülésKezelése()
    L-->>F: Boolean
    deactivate L
```

A folyamatot a Főprogram indítja el. Először beállítja a megfelelő viszonyt az Időjárás `changeState()` metódusának meghívásával, majd elindítja a reakciót a Légkör `szimulációLépés()` metódushívásával, paraméterként átadva az aktuális időjárást.

Ezután a Légkör egy cikluson belül minden rétegén meghívja az `Accept()` metódust. A légréteg ekkor meghívja az aktuális időjárás `Visit()` metódusát, átadva neki önmagát. Ez a hívás elvégzi az adott anyagra és időjárásra vonatkozó átalakítást, majd visszatérési értékként visszaadja a felszálló újonnan keletkezett Légréteget, amelyet az eredeti réteg tovább is ad a Légkörnek.

Miután minden réteg reagált, a Légkör meghívja a saját `felszállásÉsEgyesülésKezelése()` metódusát, amely végrehajtja a rétegek fizikai átrendeződését és összevonását. A folyamat végén a Légkör egy logikai értékkel tér vissza a Főprogramnak, amely a szimuláció folytatásának feltételét jelzi.

A légkörben található rétegek típusait alosztályok bevezetésével adjuk meg. Az `Ózon`, `Oxigén` és `Széndioxid` osztályok egy közös, absztrakt `Légréteg` ősosztályból származnak, amely a réteg fizikai vastagságát is nyilvántartja.

Mivel a rétegek átalakulása egyszerre függ az adott légréteg anyagától és az aktuális időjárási viszonytól, ezért alkalmazzuk a látogató (Visitor) tervezési mintát. Egy légrétegnek a szimulációs lépés során az aktuális időjárás objektum lesz a „látogatója”.

Az absztrakt `Légréteg` előírja az `Accept()` metódust, míg az időjárási viszonyokat reprezentáló konkrét látogatók (`ZivatarosVisitor`, `NaposVisitor`, `MásVisitor`) annyi túlterhelt `Visit()` metódust tartalmaznak, ahányféle légréteg létezik. A látogatók a reakció során létrejövő új, felszálló anyagmennyiséget egy új `Légréteg` objektumként adják vissza.

A rendszerben az időjárások osztályai egyszerre töltik be a látogató és az állapot szerepét. Az `Időjárás` osztály az Állapot (State) tervezési mintát alkalmazva közvetlenül egy `IdőjárásVisitor` típusú referenciát tárol aktuális állapotként, amelyet a `changeState()` metódussal az éppen beolvasott karakternek megfelelően tud lecserélni.

### Osztálydiagram

```mermaid
classDiagram
    class Légkör {
        +szimulációLépés(aktualisIdojaras : Időjárás)
        +felszállásÉsEgyesülésKezelése()
        +hianyzikValamelyikAnyag() : Boolean
    }

    class Légréteg {
        <<abstract>>
        -vastagság : Real
        +Accept(v : IdőjárásVisitor) : Légréteg
    }

    class Ózon {
        +Accept(v : IdőjárásVisitor) : Légréteg
    }

    class Oxigén {
        +Accept(v : IdőjárásVisitor) : Légréteg
    }

    class Széndioxid {
        +Accept(v : IdőjárásVisitor) : Légréteg
    }

    class Időjárás {
        -state : IdőjárásVisitor
        +changeState(state : IdőjárásVisitor)
    }

    class IdőjárásVisitor {
        <<Interface>>
        +Visit(l : Ózon) : Légréteg
        +Visit(l : Oxigén) : Légréteg
        +Visit(l : Széndioxid) : Légréteg
    }

    class ZivatarosVisitor {
        +Visit(l : Ózon) : Légréteg
        +Visit(l : Oxigén) : Légréteg
        +Visit(l : Széndioxid) : Légréteg
    }

    class NaposVisitor {
        +Visit(l : Ózon) : Légréteg
        +Visit(l : Oxigén) : Légréteg
        +Visit(l : Széndioxid) : Légréteg
    }

    class MásVisitor {
        +Visit(l : Ózon) : Légréteg
        +Visit(l : Oxigén) : Légréteg
        +Visit(l : Széndioxid) : Légréteg
    }

    Légkör "1" *-- "*" Légréteg : -légrétegek
    Légréteg <|-- Ózon
    Légréteg <|-- Oxigén
    Légréteg <|-- Széndioxid
    Légréteg ..> IdőjárásVisitor
    Időjárás o-- IdőjárásVisitor
    IdőjárásVisitor <|.. ZivatarosVisitor
    IdőjárásVisitor <|.. NaposVisitor
    IdőjárásVisitor <|.. MásVisitor
```

## Tesztelési terv

### Szimuláció (főciklus és leállási feltétel)

* **A bemeneti légrétegek hossza szerint:**
  * nulla légréteg (azonnali leállás)
  * egyetlen légréteg (azonnali leállás, hiszen a másik két anyag már kezdetben hiányzik)
  * több légréteg (minden anyagból van legalább egy, a szimuláció elindul)
* **Az időjárási karaktersorozat olvasása szerint:**
  * a szimuláció véget ér, mielőtt a karaktersorozat végére érnénk
  * a szimuláció a karaktersorozat végére ér, és megfelelően elölről kezdi azt (ciklikus olvasás)
* **A leállási feltétel (amíg el nem fogy egy anyag) vizsgálata:**
  * az ózon fogy el először a légkörből
  * az oxigén fogy el először a légkörből
  * a szén-dioxid fogy el először a légkörből

### Szimulációs Lépés (felszállás és átrendeződés listaműveletei)

* **Felsorolás eleje, illetve vége (alsó és felső rétegek):**
  * a legalsó réteg vastagsága csökken 0,5 km alá, felszáll, és az felette lévő elemek listája helyesen csúszik össze
  * a legfelső réteg reagál és száll fel (nincs felette semmi, így vagy új réteget képez, vagy azonnal megszűnik)
* **A felszállás három lehetséges kimenetelének vizsgálata:**
  * Felszáll, és van felette azonos anyagú réteg -> a felette lévő vastagodik, az eredeti megszűnik.
  * Felszáll, nincs felette azonos, de a felszálló rész >= 0,5 km -> új réteg jön létre a lista legvégén (légkör teteje).
  * Felszáll, nincs felette azonos, és a felszálló rész < 0,5 km -> a felszálló anyagmennyiség (réteg) nyomtalanul megszűnik.

### A Reakció metódusok vizsgálata

Kilenc különböző esete van a résztvevő légréteg anyagának (ózon, oxigén, szén-dioxid) és az időjárási viszonynak (zivataros, napos, más) függvényében a feladatban megadott táblázat alapján. Külön ellenőrizendő:

* Azok az esetek, ahol nincs változás (pl. `zivataros + ózon = null`/üres felszálló réteg tér vissza).
* Azok az esetek, ahol az eredeti réteg vastagsága csökken, és egy új, más típusú rétegpéldány keletkezik a megadott százalékos értékkel (pl. `napos + oxigén` = az oxigén csökken, és egy új 5%-os ózon réteg jön létre felszállóként).
