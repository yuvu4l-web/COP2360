using System;

public class Contractor
{
    // Private member variables
    private string contractorName;
    private int contractorNumber;
    private DateTime contractorStartDate;

    // Constructor
    public Contractor(string name, int number, DateTime startDate)
    {
        contractorName = name;
        contractorNumber = number;
        contractorStartDate = startDate;
    }

    // (Getters)
    public string GetContractorName()
    {
        return contractorName;
    }

    public int GetContractorNumber()
    {
        return contractorNumber;
    }

    public DateTime GetContractorStartDate()
    {
        return contractorStartDate;
    }

    //(Setters)
    public void SetContractorName(string name)
    {
        contractorName = name;
    }

    public void SetContractorNumber(int number)
    {
        contractorNumber = number;
    }

    public void SetContractorStartDate(DateTime startDate)
    {
        contractorStartDate = startDate;
    }
    
    public class Program
    { 
        
        public static void Main()
        {
            Contractor contractor = new Contractor(
                "John Smith",
                1001,
                new DateTime (2026, 12,1)
                
            );
            
            Console.WriteLine(contractor.GetContractorName());
            Console.WriteLine(contractor.GetContractorNumber());
            Console.WriteLine(contractor.GetContractorStartDate());
        }
    }
    
}
