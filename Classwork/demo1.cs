using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

class student
{
    public void saveStudent()
    {
        
    }
    public void printStudentReport()
    {
        
    }
}

// one class should do one task 


// bad example
class Student
{
    public String Name {get;set;}
}

class StudentRepository
{
    public void save(Student student)
    {
        
    }
}


// good example

class StudentReport
{
    public void print(Student student)
    {
        
    }

}

//Open and Close 

// class should be open for extension and close for modification 

// liskov principle
// child class should replace base class witout and 

// if b is child of a we should be able to use everwhere a is used 


class bird
{
    public virtual void fly()
    {
        System.Console.WriteLine("Bird is flying );");
    }
}

// Bad example 
class Ostrich : bird
{
    public override void fly()
    {
        throw new Exception("He can't fly");
    }
}


// 
interface