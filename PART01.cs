/*
==============================
Part 01 : Theoretical Questions
==============================

Q1: What is an Interface in C#?

An interface is a contract that defines methods and properties that a class must implement.
It does not contain implementation, only method signatures.

Example:
interface IPrintable
{
    void Print();
}

Benefits of Interfaces:
1. Loose Coupling

2. Multiple Inheritance

3. Polymorphism
   


-------------------------------------------------

Q2:

a) Problem in the design:

Both interfaces (IEnglishSpeaker and IArabicSpeaker) contain a method called Greet().
The Translator class implements only one Greet() method, so both interfaces share the same implementation.

Currently it prints:
"Hello / Ahlan"

-------------------------------------------------

b) Fix:

We use Explicit Interface Implementation.

Example:

class Translator : IEnglishSpeaker, IArabicSpeaker
{
    void IEnglishSpeaker.Greet()
    {
        Console.WriteLine("Hello");
    }

    void IArabicSpeaker.Greet()
    {
        Console.WriteLine("Ahlan");
    }
}

This technique is called:
Explicit Interface Implementation.

-------------------------------------------------

c) Can we call translator.Greet() ?

No.

Because explicit interface methods are not accessible directly from the object.

We must cast the object to the interface.

Example:

Translator t = new Translator();

((IEnglishSpeaker)t).Greet();
((IArabicSpeaker)t).Greet();


-------------------------------------------------

Q3: Shallow Copy vs Deep Copy

Shallow Copy:
Copies the object but references inside the object remain shared.

Deep Copy:
Copies the object and all referenced objects.

When to use:

Shallow Copy:
When objects contain only value types.

Deep Copy:
When objects contain reference types and must be independent.

Risk of Shallow Copy:

If the object has reference fields, both objects will point to the same memory.
Changing one will affect the other.


-------------------------------------------------

Q4: Output Explanation

Output:

Dev - Testing
QA - Testing

Explanation:
Title is copied separately (value).
Dept is a reference, so both objects share the same Department object.
*/