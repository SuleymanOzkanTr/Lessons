namespace Lesson.Helpers
{
    public class TitleHelper
    {
        public static void PrintTitle(string studentName)
        {
            Console.WriteLine("===================================");
            Console.WriteLine($"          {studentName} Works        ");
            Console.WriteLine("===================================\n\n\n");
          
        }

        public static void PrintEnd()
        {
            Console.WriteLine("===================================");
            Console.WriteLine("            End Works             ");
            Console.WriteLine("===================================\n\n");

            Console.ReadKey();
        }
    }
}
