````mermaid
---
title: Component diagram
---
flowchart TD
    Web["«component»<br/>Makerlab.Web"]
    App["«component»<br/>Makerlab.Application"]
    Dom["«component»<br/>Makerlab.Domain"]
    Inf["«component»<br/>Makerlab.Infrastructure"]

    IRR((" "))
    IRR_Label["IReserveringRepository"]

    DB[("   ")]
    DB_Label["Database"]

    Web -.-> App
    App -.-> Dom
    Inf -.-> Dom
    Inf --- IRR
    Inf -.-> DB
    App -.-> IRR

    IRR ~~~ IRR_Label
    DB ~~~ DB_Label

    style IRR_Label fill:none,stroke:none
    style DB_Label fill:none,stroke:none
