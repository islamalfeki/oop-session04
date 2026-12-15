namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 
            /*
             * Q1 Abstraction 
             * 
             * a) What is Abstraction in Object-Oriented Programming? 
             * 
             *     Abstraction is the process of hiding implementation details c
             *     
             * b) Why is abstraction considered one of the four pillars of OOP? 
             * 
             *     Abstraction hides complex implementation details and shows only the essential features
             *     of an object (through abstract classes and interfaces). This reduces complexity , allows
             *     implementations to change without affecting the code that uses them. It supports
             *     maintainability, reusability, and loose coupling .
             *      
             */

            #endregion

            #region Question02
            /*
             * Q2 Abstract Classes vs. Interfaces 
             * 
             * a) What is the difference between an Abstract Class and an Interface? 
             * 
             *     Abstract class -> can have fields and constructors – can use any access modifiers for members – 
             *      class can inherit one abstract class – provides base functionality and common behavior
             *      
             *     Interface -> cannot have fields and constructors – members inside are public by default -
             *       class can implement more than interface – define a contract
             *       
             * b) When would you choose an Interface instead of an Abstract Class? 
             * 
             *       when unrelated classes need to share a contract without sharing a common base 
             *       or implementation – class can inherit only one class but implement multiple interfaces
             *       
             * c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
             * 
             *     no , class inherits from only on abstract class – yes , class can implement multiple interfaces
             *     
             */

            #endregion
        }
    }
}
