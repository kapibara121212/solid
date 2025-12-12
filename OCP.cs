using System;

namespace SolidLab
{
    
    public abstract class SalaryCalculator
    {
        public abstract double CalculateSalary(double baseSalary);
    }

    
    public class JuniorSalary : SalaryCalculator
    {
        public override double CalculateSalary(double baseSalary) => baseSalary;
    }

    
    public class SeniorSalary : SalaryCalculator
    {
        public override double CalculateSalary(double baseSalary) => baseSalary * 1.5 + 500;
    }
}