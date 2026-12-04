using System.Reflection.Metadata.Ecma335;

namespace InterfaceExamples
{
    internal interface IScience : IPhysics , IChemistry , IBiology
    {
        public string ConductResearch()
        {
            return  "Conducting research in physics , chemistry , biology ";
        }
    }
}
