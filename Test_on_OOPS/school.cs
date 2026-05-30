using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_on_OOPS
{
    public abstract class school
    {
        string studentname;
        int studentage;
        int studentclass;
        static string schoolname;
        static school()
        {
            schoolname = "naramada high school";
            Console.WriteLine("School name is :" + schoolname);
        }
        public school(string sn, int sa, int sc)
        {
            studentname = sn;
            studentage = sa;
            studentclass = sc;
        }

        public void studentdetails()
        {
            Console.WriteLine("Student name is :" + studentname);
            Console.WriteLine("Student age is :" + studentage);
            Console.WriteLine("Student class is :" + studentclass);
        }
        public abstract void studentmarks();

    }
    class marks : school
    {
        int maths;
        int science;
        int telugu;
        public marks(string sn, int sa, int sc, int telugu, int maths, int science) : base(sn, sa, sc)
        {
           this. telugu = telugu;
           this. maths = maths;
           this. science = science;
        }
        public override void studentmarks()
        {
            Console.WriteLine("Telugu marks in Annual exams :" + telugu);
            Console.WriteLine("Maths marks in Annual exams :" + maths);
            Console.WriteLine("Science marks in Annual exams :" + science);
        }
    }
}
