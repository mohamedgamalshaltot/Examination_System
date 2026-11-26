using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
   public class Subject
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam? SubjectExam { get; set; }
        public Subject(int subjectId , string? subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }
        public void CreateExam(bool isFinal, int timeOfExam,int numberOfQuestions, Question[] questions)
        {
            if (isFinal)
            {
                SubjectExam = new FinalExam(timeOfExam, numberOfQuestions, questions, this);
            }
            else
            {
                McqQuestion[] mcqList = Array.ConvertAll(questions, q => (McqQuestion)q);
                SubjectExam = new PracticalExam(timeOfExam, numberOfQuestions, mcqList, this);
            }
        }
        public override string ToString()
        {
            return $"ID: {SubjectId} {SubjectName}";
        }
    }
}
