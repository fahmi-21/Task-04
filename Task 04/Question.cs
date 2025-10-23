using System;

namespace ExaminationMangegmentSystem
{
    abstract class Question
    {
        public string Title { get; set; }
        public int Marks { get; set; }
        public char CorrectAnswer { get; set; }
        protected Question(string title, int marks , char correctanswer)
        {
            Title = title;
            Marks = marks;
            CorrectAnswer = correctanswer;
        }
        public abstract void Display();
        public abstract bool CheckAnswer(char answer);
    }
    class MCQ :Question
    {
        public string[] Options { get; set; }
        public MCQ(string title , int marks , char correctanswer, string[] options)
            :base (title , marks , correctanswer)
        {
            Options = options;
        }

        public override void Display()
        {
            Console.WriteLine($"Question: {Title}");
            for (int i = 0; i <  Options.Length ; i++)
            {
                char optionLabel = (char)('A' + i);
                Console.WriteLine($"{optionLabel}. {Options[i]}");
            }
        }
        public override bool CheckAnswer(char answer)
        {
            return char.ToUpper(answer) == char.ToUpper(CorrectAnswer) ;
        }
    }
    class TrueFalse : Question
    {
        public TrueFalse(string title , int marks , char correctanswer)
            : base (title , marks , correctanswer)
        {

        }
        public override void Display()
        {
            Console.WriteLine($"Question: {Title} ");
            Console.WriteLine("A. True");
            Console.WriteLine("B. False");
        }
        public override bool CheckAnswer(char answer)
        {
            return char.ToUpper(answer) == char.ToUpper(CorrectAnswer);
        }
    }
}