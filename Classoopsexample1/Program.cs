using static Classoopsexample1.oopsclass;

namespace Classoopsexample1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if you want to access the class outside you need to create the object for that class.
            // Syntax: classname objectname = new classname();
            oopsclass objectname = new oopsclass();
            //objectname is used to call the method and syntax is objectname.methodname();
            int result1 = objectname.DislayEmployeeNumber();
            Console.WriteLine(result1);//print the data in console window
            string result2 = objectname.DispalyName();
            Console.WriteLine(result2);
            objectname.excutesiplogic();
            Console.ReadLine();
        }
    }
}
