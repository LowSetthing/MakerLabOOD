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

class Worker{
+ Worker()
}

class CostCentre{
+ string Id
+ string Name
+ Decimal BudgetInEuro
+ TimeSpan ValidityPeriod
+ List~Worker~
+ List~BudgetKeeper~
}

class Reservation{
+ TimeSpan StartTime
+ TimeSpan EndTime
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
+ enum Category
+ enum Severity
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
User <|-- Worker
User "*" --> "1" IPricingStrategy : + DiscountMethod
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

IPricingStrategy <|.. HalfOff
IPricingStrategy <|.. Full
IPricingStrategy <|.. HalfExtra
````