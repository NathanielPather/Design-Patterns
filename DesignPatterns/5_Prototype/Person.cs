using System.Runtime;

namespace DesignPatterns._5_Prototype
{
    public class Person
    {
        public int Age;
        public DateTime BirthDate;
        public string Name;
        public IdInfo IdInfo;

        // Creates a new object
        // Copies references
        public Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }

        // Completely independent from original
        public Person DeepCopy()
        {
            Person clone = (Person)this.MemberwiseClone();
            clone.IdInfo = new IdInfo(IdInfo.IdNumber);
            clone.Name = String.Copy(Name);
            return clone;
        }
    }
}
