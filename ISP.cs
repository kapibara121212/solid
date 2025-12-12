using System;

namespace SolidLab
{
    
    public interface ICodeWriter { void WriteCode(); }
    public interface ITester { void TestCode(); }
    public interface IManager { void Manage(); }

   
    public class Developer : ICodeWriter
    {
        public void WriteCode() => Console.WriteLine("Пишу код...");
    }

   
    public class Tester : ITester
    {
        public void TestCode() => Console.WriteLine("Тестую код...");
    }

    public class TeamLead : ICodeWriter, IManager
    {
        public void WriteCode() => Console.WriteLine("Пишу складний код...");
        public void Manage() => Console.WriteLine("Роздаю завдання...");
    }
}