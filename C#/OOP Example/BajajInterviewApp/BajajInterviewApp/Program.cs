namespace BajajInterviewApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bajaj Interview App ");
            //Student student = new Student();
            //student.StudentId = -3053566;// - will crash thw code // add try catch block // ctrl ks

            try
            {
                Student student = new Student();
                //student.StudentId = -3053566;//throws error
                //student.SelectionEvent += MySQLStorage; git bhjenge sir
                //student.RejectionEvent += OracleStorage;
                student.StudentId = 3053566;
                student.StudentName = "Deepa";
                student.TotalMarks = 90;
                string companyRuleAfterInterview = "Congratulations";
                Console.WriteLine(companyRuleAfterInterview);
                student.InterviewCities("Pune", "Mumbai", "Chennai");
                Console.WriteLine();
                student.InterviewCities("pune", "mumbai", "chennai", "kolkata", "jaipur");
                //Console.WriteLine(student.CalculateResult(student.TotalMarks));
            }

            catch (ArgumentException ae)
            {

                Console.WriteLine(ae.Message);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            finally { Console.WriteLine("Exception handled "); }
            // everything inherited from super base class any object that be ..called object 

        }

    }
}
