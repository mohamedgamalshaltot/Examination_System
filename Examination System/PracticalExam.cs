using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
 public class PracticalExam : Exam
    {
        public McqQuestion[] McqQuestions { get; set; }
        public PracticalExam(int timeOfExam, int numberOfQuestions, McqQuestion[] mcqQuestions, Subject ExamSubject) : base(timeOfExam, numberOfQuestions, mcqQuestions,ExamSubject)
        {
            McqQuestions = mcqQuestions;
        }
        public override void ShowExam()
        {
            Console.WriteLine($"Practical Exam(MCQ Only)  | Time: {TimeOfExam} mins | Questions: {NumberOfQuestions}");
           if(McqQuestions == null || McqQuestions.Length == 0)
            {
                Console.WriteLine("No MCQ questions available.");
                return;
            }
           int[] userAnswer = new int[McqQuestions.Length];
          
                for (int i = 0; i < McqQuestions.Length; i++)
                {
                    McqQuestion currentQuestion = McqQuestions[i];
                    currentQuestion.DisplayQuestion();

                    int selectedId;
                    while (true)
                    {
                        Console.Write("Enter your answer ID: ");
                        bool isNumber = int.TryParse(Console.ReadLine(), out selectedId);
                        bool exists = false;

                        if (isNumber && currentQuestion.AnswerList != null)
                        {
                            foreach (var ans in currentQuestion.AnswerList)
                            {
                                if (ans != null && ans.AnswerId == selectedId)
                                {
                                    exists = true;
                                    break;
                                }
                            }
                        }

                        if (isNumber && exists)
                        {
                            userAnswer[i] = selectedId;
                            break;
                        }

                        Console.WriteLine("Invalid answer ID! Please choose a valid choice from the list.");
                    }

                    Console.WriteLine("--------------------------------------------------");
                }
            
           Console.WriteLine("\n === Exam Finished - Your Answers ===");
       
            for (int i = 0; i < McqQuestions.Length; i++)
            {
                McqQuestion q = McqQuestions[i];
                Console.WriteLine($"Question {i + 1}: {q.Body}");

                Console.WriteLine($"Question {i + 1}: Your Answer ID: {userAnswer[i]}");
                Console.WriteLine($"Correct Answer ID:{q.RightAnswer?.AnswerId} {q.RightAnswer?.AnswerText}");
                Console.WriteLine("--------------------------------------------------");
            }
        }

    }
}
