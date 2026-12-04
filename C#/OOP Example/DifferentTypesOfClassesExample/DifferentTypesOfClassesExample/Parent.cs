namespace DifferentTypesOfClassesExample
{
    internal class Parent
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        private int socialId { get; set; }

        protected string Pan { get; set; } = string.Empty;




    }
    internal class Child : Parent
    {
        public Child()
        {

        }
    }
}
