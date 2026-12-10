````mermaid
---
title: MakerLab OOD
---
classDiagram
class Device{
<<abstract>>
+ string Name
+ string Location
+ bool IsAvailable
+ bool Certificate
    }

class LaserCutter{
+ TimeSpan SessionTime
+ TimeSpan MaxSessionTime
}

class SolderingStation{
+ TimeSpan MaxSessionTime
+ TimeSpan SessionTime
}

class ThreeDPrinter{
+ TimeSpan MaxSessionTime
+ TimeSpan SessionTime
+ Enum FilamentType
}

class ICostCalculate{
<<interface>>
+ CostCalculation(SessionTime, Price)
}

class VrSet{
+ TimeSpan MaxTime
+ TimeSpan SessionTime
+ bool IsAvailable
}

class DeviceStatus{
<<enumeration>>
Available
InMaintenance
Defect
    }

class User{
<<abstract>>
+ string Name
+ bool Certificate
}

class LabManager{
+ LabManager()
}

class Student{
+ Student()
}

class Worker{
+ Worker()
}

class CostCentre{
+ string Id
+ string Name
+ double BudgetInEuro
+ TimeSpan ValidityPeriod
+ List~Worker~
+ List~BudgetKeeper~
}

class Reservation{
+ TimeSpan StartTime
+ TimeSpan EndTime
}

class Declaration{
+ List~FinishedSession~
}

class MaintenanceReport{
+ enum Category
+ enum Severity
}

Device <|-- LaserCutter
Device <|-- SolderingStation
Device <|-- ThreeDPrinter
Device <|-- VrSet

User <|-- LabManager
User <|-- Student
User <|-- Worker

User "1" -- "0..*" Reservation : makes
Device "1" -- "0..*" Reservation : reserved through
Reservation "1" -- "0..1" Declaration : results in

User "1" -- "0..*" Declaration : submits
Declaration "0..*" -- "1" CostCentre : charged to

Device "1" -- "0..*" MaintenanceReport : has
Device ..> DeviceStatus : uses

ThreeDPrinter ..|> ICostCalculate
LaserCutter ..|> ICostCalculate
SolderingStation ..|> ICostCalculate
VrSet ..|> ICostCalculate
````