````mermaid
---
title: MakerLab OOD
---
classDiagram
class Device{
<<abstract>>
+ string Name
+ string Location
+ DeviceStatus Status
+ MaintenanceReport Report
+ bool Certificate
+ TimeSpan MaxTime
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
+ CleaningSession()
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
+ List~Certificate~
}

class LabManager{
+ LabManager()
}

class Student{
+ Student()
}

class Staff{
+ Staff()
}

class CostCentre{
+ string Id
+ string Name
+ Decimal BudgetInEuro
+ TimeSpan ValidityPeriod
+ List~Staff~
+ List~BudgetKeeper~
}

class Reservation{
+ DateTime StartTime
+ DateTime EndTime
+ TimeSpan SessionTime
}

class Certificate{
+ TimeSpan IssuedDate
+ TimeSpan ExpiryDate
}

class Declaration{
+ List~FinishedSession~
}

class MaintenanceReport{
+ Category category
+ Severity severity
}

class Category{
<<Enumeration>>
Mechanical
Electric
Software
Gebruikersfout
}

class Severity{
<<Enumeration>>
Low
Normal
High


}

class IPricingStrategy{
<<interface>>
+ Decimal CalculateDiscount(Decimal amount)
}

class HalfOff{
+ decimal CalculateDiscount(decimal amount)
}

class Full{
+ decimal CalculateDiscount(decimal amount)
}

class HalfExtra{
+ decimal CalculateDiscount(decimal amount)
}

Device <|-- LaserCutter
Device <|-- SolderingStation
Device <|-- ThreeDPrinter
Device <|-- VrSet
Device <|-- Certificate

User <|-- Certificate
User <|-- LabManager
User <|-- Student
User <|-- Staff
User "*" --> "1" IPricingStrategy : + DiscountMethod
User "1" -- "0..*" Reservation : makes

Device "1" -- "0..*" Reservation : reserved through
Reservation "1" -- "0..1" Declaration : results in

User "1" -- "0..*" Declaration : submits
Declaration "0..*" -- "1" CostCentre : charged to

Device o-- MaintenanceReport : has
MaintenanceReport ..> Category : uses
MaintenanceReport ..> Severity : uses
Device ..> DeviceStatus : uses

ThreeDPrinter ..|> ICostCalculate
LaserCutter ..|> ICostCalculate
SolderingStation ..|> ICostCalculate
VrSet ..|> ICostCalculate

IPricingStrategy <|.. HalfOff
IPricingStrategy <|.. Full
IPricingStrategy <|.. HalfExtra
````