using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
   public abstract class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Subject ExamSubject { get; set; }
        protected Exam(int timeOfExam, int numberOfQuestions, Question[] questions, Subject examSubject)
        {
            TimeOfExam = timeOfExam;
            NumberOfQuestions = numberOfQuestions;
            Questions = questions;
            ExamSubject = examSubject;
        }
        public abstract void ShowExam();
    }
}
