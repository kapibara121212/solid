using System;

namespace SolidLab
{
   

    public class Report
    {
        public string Text { get; set; }

        public void GenerateReport()
        {
            Text = "÷е важливий зв≥т. ÷ифри, дан≥, анал≥тика.";
            Console.WriteLine("«в≥т усп≥шно сформовано.");
        }
    }

    public class ReportSaver
    {
        public void SaveToFile(Report report, string filename)
        {
            
            Console.WriteLine($"«бер≥гаЇмо зв≥т у файл '{filename}': {report.Text}");
        }
    }
}