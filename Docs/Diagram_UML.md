```mermaid
flowchart LR
    classDef actor fill:#f5f5f5,stroke:#333,stroke-width:1.5px,color:#111;
    classDef uc fill:#fff7e6,stroke:#cc7a00,stroke-width:1.5px,color:#111;
    classDef system fill:transparent,stroke:#777,stroke-width:1.5px,stroke-dasharray: 4 4;

    A((Admin)):::actor
    L((Lekarz)):::actor
    P((Pacjent)):::actor
    G((Gosc)):::actor

    subgraph S[System Gabinetu Stomatologicznego]
        direction TB
        UC1([Rejestracja i logowanie]):::uc
        UC2([Przegladanie uslug i cennika]):::uc
        UC3([Rezerwacja terminu wizyty]):::uc
        UC4([Zarzadzanie wizytami i opisami leczenia]):::uc
        UC5([Pelne zarzadzanie systemem i danymi]):::uc
    end

    class S system

    G --> UC1
    G --> UC2

    P --> UC1
    P --> UC2
    P --> UC3
    P --> UC4

    L --> UC1
    L --> UC2
    L --> UC4

    A --> UC1
    A --> UC5
```
