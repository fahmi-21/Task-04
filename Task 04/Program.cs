namespace ExaminationMangegmentSystem
{

    public class Program
    {
        public static void Main(string[] args)
        {
            Exam exam = new Exam();
            Doctor doctor = new Doctor();
            Student student = new Student();

            while ( true )
            {
                Console.WriteLine("|----------------------|");
                Console.WriteLine("|        Menu          |");
                Console.WriteLine("|----------------------|");
                Console.WriteLine("|     1. Doctor Mode   |");
                Console.WriteLine("|     2. Student Mode  |");
                Console.WriteLine("|     3. Exit          |");
                Console.WriteLine("|----------------------|");
                Console.WriteLine();
                Console.Write("Select Your Mode: ");
                string? input = Console.ReadLine();
                int mode;

                while (!int.TryParse(input, out mode))
                {
                    Console.Write("Invalid Input: ");
                    input = Console.ReadLine();
                }
                if ( mode == 1 )
                {

                    doctor.MakeExam(exam);
                }
                else if ( mode == 2 )
                {
                    if (exam.Questions.Count == 0)
                    {
                        Console.WriteLine("No Questions Avilable.");
                    }
                    else
                    {
                        student.TakeExam(exam);
                    }
                }
                else if ( mode == 3 )
                {
                    Console.WriteLine("Exite programm...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Choice.");
                }
            }
        }
    }
}
