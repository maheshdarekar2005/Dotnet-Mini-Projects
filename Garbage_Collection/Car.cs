using System;

class Car
{
    public int CurrentSpeed{get;set;}
    public String? PetName{get;set;}
    public Car(){}
    public Car(String? name,int speed)
    {
        PetName = name;
        CurrentSpeed = speed;
    }
    public override string ToString()
    {
        return $"{PetName}\t {CurrentSpeed}";
    }
}