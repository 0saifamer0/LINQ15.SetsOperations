namespace LINQTut15.Shared
{
    public class Employee
    {
        public string EmployeeNo { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"[{EmployeeNo}] {Name}";
        }

        //public override bool Equals(object? obj)
        //{
        //    if (ReferenceEquals(null, obj)) return false;
        //    if (ReferenceEquals(this, obj)) return true;
        //    if (obj.GetType() != this.GetType()) return false;

        //    var other = (Employee)obj;

        //    return EmployeeNo == other.EmployeeNo && Name.Equals(other.Name);
        //}

        //public override int GetHashCode()
        //{
        //    return HashCode.Combine(EmployeeNo, Name);
        //}
    }
}