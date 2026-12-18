//namespace Assignment_Day_02
//{
//    /*
//     * Q1. Create class student with private member variable Prn_no, (subjects) Java, c#, Html ,Total, Percentage. 
//    Write parameterized constructor and initialized instance member.
//    Write method public void get_total() which will set Total Percentage variable
//    Write method public void get_percentage() which will set Percentage variable
//    Write method public string display() which will display Prn_no ,total and percentage
//    Create 2 object of a class and display record.

//     */
//    class Student
//    {
//        private int Prn_no;
//        private int java;
//        private int csharp;
//        private int Html;
//        private int Total;
//        private double Percenatage;

//        public Student(int Prn_no,int java,int csharp,int Html)
//        {
//            this.Html = Html;
//            this.java = java;
//            this.Prn_no = Prn_no;
//            this.csharp = csharp;
//        }
//        public void getTotal()
//        {
//            Total = Html + java + csharp;
//        }
//        public void getPercentage()
//        {
//            Percenatage = (Total / 300.0) * 100;
//        }
//        public string display()
//        {
//            return $"PRN:{Prn_no},Total: {Total}, Percentage: {Percenatage:F2} ";
//        }
//    }
//    internal class Question1
//    {
//        static void Main(string[] args)
//        {
//            Student s1 = new Student(1, 89, 80, 57);
//            Student s2 = new Student(2, 75, 46, 79);
//            s1.getTotal();
//            s1.getPercentage();
//            s2.getTotal();
//            s2.getPercentage();
//            Console.WriteLine(s1.display());
//            Console.WriteLine(s2.display());
//        }
//    }
//}
