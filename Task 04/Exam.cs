namespace ExaminationMangegmentSystem
{
    class Exam
    {
        public List<Question> Questions { get; set; } = new List<Question>();
        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }
        public double TotalMarks() => Questions.Sum(q => q.Marks);
    }
}
