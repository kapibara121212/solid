using System;

namespace SolidLab
{
    
    public class Bird
    {
        public void Eat() => Console.WriteLine("Птах їсть");
    }

    
    public interface IFlyable
    {
        void Fly();
    }

    
    public class Duck : Bird, IFlyable
    {
        public void Fly() => Console.WriteLine("Качка летить!");
    }

    
    public class Penguin : Bird
    {
      
    }
}