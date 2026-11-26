using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
  public class McqQuestion : Question
    {
        public McqQuestion(string header, string body, int marks, Answer[] answerList,Answer rightAnswer) : base(header, body, marks,answerList,rightAnswer)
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
