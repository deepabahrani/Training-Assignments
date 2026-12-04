using System.Diagnostics.Contracts;

namespace BajajInterviewApp;

internal class Student
{
    //never declare public methods in class as loss of control and data access and always have isolation from object , data members and logic 
    private int _StudentId;

    public int StudentId
    {
        get { return _StudentId; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Student ID must be greater than 0");
                // validation is very important if decided to do in js we can disable it and the entire app can get disruppted 

            }
            _StudentId = value;
        } // set has hidden parameter value which is preserved it in the method 

        // set method we can do validations 
    }
    // auto implemented property // short hand 
    public string StudentName { get; set; } = string.Empty; // all class property are nullable // always throws warning for assigning the value 
                                                            // add  string? accepts null values or assign default or assign empty 


    // build - creates assembly and console are exes app 
    // alt + b + u 
    // ctrl + shift + b this will build automatically 


    // important 
    private readonly string _CompanyName; // changed only in contructor and used in dependency injection 

    // ctor - tab creates constructor 

    public Student()
    {
        _CompanyName = "Bajaj Finserv"; // private name cant be used outside the class 

    }
    public int TotalMarks { get; set; }
    //public string 
    public string CalculateResult(int tMark, ref string applyMessage)
    {
        if (tMark > 70)
        {
            return $"Student {StudentName} has been selected in {_CompanyName}";
        }
        else
        {
            applyMessage = "You will not be allowed to apply for the interview for next 6months !";
            return $"Student {StudentName} has been rejected from {_CompanyName}";
        }
    }
    public void InterviewCities( params string[] cities)
    {
        for (int i = 0; i < cities.Length; i++)
        {
            Console.WriteLine($"Bajaj interview is scheduled in city : {cities[i]}");
        }
    }

}
