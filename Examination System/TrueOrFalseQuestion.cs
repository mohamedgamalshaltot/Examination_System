using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
  public class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string header, string body, int marks, Answer rightAnswer) : base(header, body, marks, new Answer[]
        {
            new Answer(1, "True"),
            new Answer(2, "False")
        },
            rightAnswer)
        {

        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}(Marks: {Marks})");
            Console.WriteLine($"{Body}");
            if (AnswerList != null)
            {
                foreach (var answer in AnswerList)
                {
                    Console.WriteLine($"{answer.AnswerId}. {answer.AnswerText}");
                }
            }
        }
    }
}
