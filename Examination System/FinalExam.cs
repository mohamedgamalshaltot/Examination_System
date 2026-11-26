using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
public class FinalExam : Exam
    {
        public FinalExam(int timeOfExam, int numberOfQuestions, Question[] questions, Subject ExamSubject) : base(timeOfExam, numberOfQuestions, questions,  ExamSubject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== Final Exam | Subject: {ExamSubject?.SubjectName} | Time: {TimeOfExam} mins ===");
            Console.WriteLine();

            if (Questions == null || Questions.Length == 0)
            {
                Console.WriteLine("No questions available in this exam.");
                return;
            }

            int[] userAnswers = new int[Questions.Length];
            int earnedGrade = 0;
            int totalMarks = 0;


            for (int i = 0; i < Questions.Length; i++)
            {
                Question currentQuestion = Questions[i];
                totalMarks += currentQuestion.Marks;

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
                        userAnswers[i] = selectedId;
                        break;
                    }

                    Console.WriteLine("Invalid answer ID! Please choose a valid choice from the list.");
                }

                Console.WriteLine("--------------------------------------------------");
            }

            // 2. حساب الدرجة وعرض الأسئلة والإجابات والدرجة النهائية (النقطة 9)
            Console.WriteLine("\n=== Final Exam Summary & Grade ===");
            for (int i = 0; i < Questions.Length; i++)
            {
                Question q = Questions[i];
                bool isCorrect = (q.RightAnswer != null && userAnswers[i] == q.RightAnswer.AnswerId);

                if (isCorrect)
                {
                    earnedGrade += q.Marks;
                }

                Console.WriteLine($"Q{i + 1}: {q.Body} ({q.Marks} Marks)");
                Console.WriteLine($"Your Answer ID: {userAnswers[i]}");
                Console.WriteLine($"Right Answer: {q.RightAnswer?.AnswerId}. {q.RightAnswer?.AnswerText}");
                Console.WriteLine($"Status: {(isCorrect ? "Correct" : "Incorrect")}");
                Console.WriteLine("----------------------------------------");
            }

            Console.WriteLine($"Your Grade: {earnedGrade} / {totalMarks}");

        }
    }
}
