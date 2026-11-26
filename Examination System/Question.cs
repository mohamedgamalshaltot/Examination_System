using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public abstract class Question
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Marks { get; set; }

        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }
        protected Question(string? header, string? body, int marks, Answer[] answerList, Answer rightAnswer )
        {
            Header = header;
            Body = body;
            Marks = marks;
            AnswerList = answerList;
            RightAnswer = rightAnswer;
        }

        public abstract void DisplayQuestion();
        public override string ToString()
        {
          return $"Header: {Header}\nBody: {Body}\nMarks: {Marks}";
        }
    }
   
}
