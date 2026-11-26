
namespace Examination_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1, "C# OOP");

            // 1. نوع الامتحان (1 = Practical, 2 = Final)
            int examType;
            while (true)
            {
                Console.WriteLine("Enter the type of exam (1 for Practical, 2 for Final):");
                if (int.TryParse(Console.ReadLine(), out examType) && (examType == 1 || examType == 2))
                    break;
                Console.WriteLine("Invalid choice! Please enter 1 or 2.");
            }

            // 2. وقت الامتحان (30 إلى 180 دقيقة)
            int examTime;
            while (true)
            {
                Console.WriteLine("Please enter the time for the exam (30 to 180 minutes):");
                if (int.TryParse(Console.ReadLine(), out examTime) && examTime >= 30 && examTime <= 180)
                    break;
                Console.WriteLine("Invalid time! Must be between 30 and 180 minutes.");
            }

            // 3. عدد الأسئلة
            int numberOfQuestions;
            while (true)
            {
                Console.WriteLine("Please enter the number of questions:");
                if (int.TryParse(Console.ReadLine(), out numberOfQuestions) && numberOfQuestions > 0)
                    break;
                Console.WriteLine("Invalid number! Enter a positive number.");
            }

            // 4. إنشاء الأسئلة تفاعلياً حسب العدد والنوع
            if (examType == 1)
            {
                McqQuestion[] practicalQuestions = new McqQuestion[numberOfQuestions];
                for (int i = 0; i < numberOfQuestions; i++)
                {
                    Console.WriteLine($"\n--- Question {i + 1} (MCQ) ---");
                    practicalQuestions[i] = ReadMcqQuestion(i + 1);
                }

                subject.CreateExam(
                    isFinal: false,
                    timeOfExam: examTime,
                    numberOfQuestions: numberOfQuestions,
                    questions: practicalQuestions
                );
            }
            else
            {
                Question[] finalQuestions = new Question[numberOfQuestions];
                for (int i = 0; i < numberOfQuestions; i++)
                {
                    int qType;
                    while (true)
                    {
                        Console.WriteLine($"\n--- Question {i + 1}: Choose type (1 for MCQ, 2 for True/False) ---");
                        if (int.TryParse(Console.ReadLine(), out qType) && (qType == 1 || qType == 2))
                            break;
                        Console.WriteLine("Invalid choice! Enter 1 or 2.");
                    }

                    if (qType == 1)
                    {
                        finalQuestions[i] = ReadMcqQuestion(i + 1);
                    }
                    else
                    {
                        finalQuestions[i] = ReadTrueOrFalseQuestion(i + 1);
                    }
                }

                subject.CreateExam(
                    isFinal: true,
                    timeOfExam: examTime,
                    numberOfQuestions: numberOfQuestions,
                    questions: finalQuestions
                );
            }

            Console.WriteLine();
            subject.SubjectExam?.ShowExam();
        }

        static McqQuestion ReadMcqQuestion(int questionNumber)
        {
            Console.WriteLine("Please enter the question body:");
            string body = Console.ReadLine() ?? "";

            int marks;
            while (true)
            {
                Console.WriteLine("Please enter the question marks:");
                if (int.TryParse(Console.ReadLine(), out marks) && marks > 0)
                    break;
                Console.WriteLine("Invalid marks! Enter a positive number.");
            }

            int choicesCount;
            while (true)
            {
                Console.WriteLine("Please enter the number of choices:");
                if (int.TryParse(Console.ReadLine(), out choicesCount) && choicesCount >= 2)
                    break;
                Console.WriteLine("Enter at least 2 choices.");
            }

            Answer[] answers = new Answer[choicesCount];
            for (int c = 0; c < choicesCount; c++)
            {
                Console.WriteLine($"Please enter choice #{c + 1} text:");
                string text = Console.ReadLine() ?? "";
                answers[c] = new Answer(c + 1, text);
            }

            int rightId;
            while (true)
            {
                Console.WriteLine($"Please enter the right answer ID (1 to {choicesCount}):");
                if (int.TryParse(Console.ReadLine(), out rightId) && rightId >= 1 && rightId <= choicesCount)
                    break;
                Console.WriteLine($"Invalid ID! Choose between 1 and {choicesCount}.");
            }

            return new McqQuestion($"Question {questionNumber}", body, marks, answers, answers[rightId - 1]);
        }

        static TrueOrFalseQuestion ReadTrueOrFalseQuestion(int questionNumber)
        {
            Console.WriteLine("Please enter the question body:");
            string body = Console.ReadLine() ?? "";

            int marks;
            while (true)
            {
                Console.WriteLine("Please enter the question marks:");
                if (int.TryParse(Console.ReadLine(), out marks) && marks > 0)
                    break;
                Console.WriteLine("Invalid marks! Enter a positive number.");
            }

            int rightId;
            while (true)
            {
                Console.WriteLine("Please enter the right answer ID (1 for True, 2 for False):");
                if (int.TryParse(Console.ReadLine(), out rightId) && (rightId == 1 || rightId == 2))
                    break;
                Console.WriteLine("Invalid choice! Enter 1 for True or 2 for False.");
            }

            Answer rightAnswer = rightId == 1 ? new Answer(1, "True") : new Answer(2, "False");
            return new TrueOrFalseQuestion($"Question {questionNumber}", body, marks, rightAnswer);
        }
    }
}