 public enum Dept
    {
        HR,
        Payroll,
        IT
    }
    public class Employee
    {
        static int getid;
        int id;
        public Employee() {
            id = ++getid;
        }
        public string Name { get; set; }
        public int Id { 
            get { return id; } 
             }
        public string Email { get; set; }
        public Dept? Department { get; set; }


        public override string ToString()
        {
            return String.Format("{0} {1} {2} {3}", Id, Name, Email, Department);
        }
    }
