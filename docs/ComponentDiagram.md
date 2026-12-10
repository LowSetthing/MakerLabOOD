````mermaid
---
title: Component diagram
---
flowchart TD
    Web["«component»<br/>Makerlab.Web"]
    App["«component»<br/>Makerlab.Application"]
    Dom["«component»<br/>Makerlab.Domain"]
    Inf["«component»<br/>Makerlab.Infrastructure"]
    DB[("Database")]
    IRR(("IReserveringRepository"))

    App -.-> IRR
    Web -.-> App
    Inf -.-> Dom
    Inf --- IRR
    App -.-> Dom
    Inf -.-> DB
````
