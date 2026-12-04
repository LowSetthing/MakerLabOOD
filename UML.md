````mermaid
---
title: MakerLab OOD
---
classDiagram
    class LaserCutter{
        + bool Certificate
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
    
    class CalculateCost{
        CostCalculation(SessionTime, Price)
    }
    
    
    class VrSet{
        + TimeSpan MaxTime
        + TimeSpan SessionTime
        + Bool IsAvailable
        
        
        
    }
    
    class LabManager{
        
    }
    class Student{
        
    }
    class Worker{
        
    }
    
    
````