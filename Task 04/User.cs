using System;
using System.Collections.Generic;

namespace ExaminationMangegmentSystem
{
    class Doctor
    {
        public void MakeExam(Exam exam)
        {
            int q_counts;

            // ============================================== Count of Questions =============================================
            while (true)
            {
                Console.Write("How Many Questions Do You Want To Add: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out q_counts) && q_counts > 0)
                    break;

                Console.WriteLine("Invalid input. Please enter a positive number.\n");
            }

            // ========================================== Add Questions ====================================================
            for (int qindex = 0; qindex < q_counts; qindex++)
            {
                Console.WriteLine($"\nEnter Details for Question {qindex + 1}:");

                int type;
                while (true)
                {
                    Console.WriteLine("Choose Question Type:");
                    Console.WriteLine(" 1 - Multiple Choice");
                    Console.WriteLine(" 2 - True or False");
                    Console.Write("Your Choice: ");

                    if (int.TryParse(Console.ReadLine(), out type) && (type == 1 || type == 2))
                        break;

                    Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                }

                Console.Write("Enter Question Title: ");
                string? title = Console.ReadLine();

                int marks;
                while (true)
                {
                    Console.Write("Enter Question Marks: ");
                    if (int.TryParse(Console.ReadLine(), out marks) && marks > 0)
                        break;
                    Console.WriteLine("Invalid input. Please enter a positive integer for marks.");
                }

                //:================================================== Multiple Choice ===========================================:
                if (type == 1)
                {
                    string[] options = new string[4];
                    for (int j = 0; j < options.Length; j++)
                    {
                        char optionLabel = (char)('A' + j);
                        Console.Write($"Option {optionLabel}: ");
                        options[j] = Console.ReadLine() ?? string.Empty;
                    }

                    char correctAnswer;
                    while (true)
                    {
                        Console.Write("Enter Correct Answer (A, B, C, or D): ");
                        string? answerInput = Console.ReadLine();
                        if (!string.IsNullOrEmpty(answerInput) && "ABCD".Contains(char.ToUpper(answerInput[0])))
                        {
                            correctAnswer = char.ToUpper(answerInput[0]);
                            break;
                        }
                        Console.WriteLine("Invalid input. Please enter A, B, C, or D.");
                    }

                    MCQ mcq = new MCQ(title ?? string.Empty, marks, correctAnswer, options);
                    exam.AddQuestion(mcq);
                }
                // :============================================== True / False ===================================================:
                else
                {
                    char correct;
                    while (true)
                    {
                        Console.Write("Enter Correct Answer (A for True / B for False): ");
                        string? input = Console.ReadLine();

                        if (!string.IsNullOrEmpty(input) &&
                            (input.Trim().Equals("A", StringComparison.OrdinalIgnoreCase) ||
                             input.Trim().Equals("B", StringComparison.OrdinalIgnoreCase)))
                        {
                            correct = char.ToUpper(input.Trim()[0]);
                            break;
                        }

                        Console.WriteLine("Invalid input. Please enter A or B.");
                    }

                    exam.AddQuestion(new TrueFalse(title ?? string.Empty, marks, correct));
                }
            }

            Console.WriteLine("\nQuestions Added Successfully!");
        }
    
    }
    // ============================================ Student Class ========================================================:
    class Student
    {
        public void TakeExam(Exam exam)
        {
            double totalScore = 0;

            Console.WriteLine("\nStarting the Exam...\n");

            foreach (var question in exam.Questions)
            {
                question.Display();

                char studentAnswer;
                while (true)
                {
                    Console.Write("Your Answer: ");
                    string? input = Console.ReadLine();

                    if (!string.IsNullOrEmpty(input) && char.IsLetter(input[0]))
                    {
                        studentAnswer = char.ToUpper(input[0]);
                        break;
                    }

                    Console.WriteLine("Invalid input. Please enter a valid letter (A, B, C, D...).");
                }

                if (question.CheckAnswer(studentAnswer))
                {
                    totalScore += question.Marks;
                    Console.WriteLine("Correct!\n");
                }
                else
                {
                    Console.WriteLine($"Wrong! The correct answer is {question.CorrectAnswer}\n");
                }
            }

            Console.WriteLine($"Exam Finished! Your Total Score: {totalScore} / {exam.TotalMarks()}");
        }
    }
}
