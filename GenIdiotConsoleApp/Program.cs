using System.Xml.Linq;

namespace GenIdiotConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> questions = File.ReadAllLines("questions.txt").ToList();
            //List<string> tasks =
            //[
            //    "Сколько будет 2 + 2 * 2?",
            //    "Сколько распилов нужно сделать, чтобы распилить бревно на 10 частей?",
            //    "На 2 руках 10 пальцев, сколько пальцев на 5 руках?",
            //    "Укол делается каждые 30 минут, сколько минут нужно на 3 укола?",
            //    "Горело 5 свечей, 2 потухли, сколько свечей осталось?"
            //];
            //List<int> answers = [6, 9, 25, 60, 2];
            while (true)
            {
                Console.Write("Введите имя ");
                string name = Console.ReadLine();
                double rightAnswerCount = 0;
                QuestionReplace(questions);
                foreach (string line in questions)
                {
                    string question = line.Split('?')[0];
                    int answer = Convert.ToInt32(line.Split('?')[1]);
                    Console.WriteLine(question);
                    int guess = GetUserAnswer();
                    if (guess == answer)
                    {
                        rightAnswerCount++;
                    }
                }

                double rightAnswersPercent = (double)rightAnswerCount / questions.Count * 100;
                string diagnoz = GetDiagnoz(rightAnswersPercent);
                Console.WriteLine($"{name}, ты {diagnoz}");


                File.AppendAllText("results.txt", name + " " + rightAnswerCount + " " + diagnoz + "\n");


                Console.WriteLine("Хотите добавить вопрос? Введите Да или Нет");
                string add = Console.ReadLine();
                if (add == "Да")
                {
                    AddQuestion();
                }


                Console.WriteLine("Хотите удалить вопрос? Введите Да или Нет");
                string delete = Console.ReadLine();
                if (delete == "Да")
                {
                    RemoveQuestion(questions);
                }


                Console.WriteLine("Хотите увидеть результаты? Введите Да или Нет");
                string result = Console.ReadLine();
                if (result == "Да")
                {
                    GetResults();
                }


                Console.WriteLine("Не хотите сыграть еще раз? Введите Да или Нет");
                string end = Console.ReadLine();
                if (end == "Нет")
                {
                    break;
                }
            }


            static void QuestionReplace(List<string> questions)
            {
                for (int i = 0; i < 100; i++)
                {
                    int firstQuestion = new Random().Next(questions.Count);
                    int secondQuestion = new Random().Next(questions.Count);
                    string question = questions[firstQuestion];
                    questions[firstQuestion] = questions[secondQuestion];
                    questions[secondQuestion] = question;
                }
            }
            static void GetResults()
            {
                Console.WriteLine();
                Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", "Имя", "Число верных ответов", "Диагноз"));
                Console.WriteLine("-------------------------------------------------");
                string[] result = File.ReadAllLines("results.txt");
                foreach (string line in result)
                {
                    string[] parts = line.Split();
                    Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", parts[0], parts[1], parts[2]));
                    Console.WriteLine("-------------------------------------------------");
                }
            }
            static string GetDiagnoz(double rightAnswersPercent)
            {
                string diagnoz;
                if (rightAnswersPercent == 0)
                {
                    diagnoz = "Идиот";
                }
                else if (rightAnswersPercent <= 20)
                {
                    diagnoz = "Кретин";
                }
                else if (rightAnswersPercent <= 40)
                {
                    diagnoz = "Дурак";
                }
                else if (rightAnswersPercent <= 60)
                {
                    diagnoz = "Нормальный";
                }
                else if (rightAnswersPercent <= 80)
                {
                    diagnoz = "Талант";
                }
                else
                {
                    diagnoz = "Гений";
                }
                return diagnoz;
            }
            static int GetUserAnswer()
            {
                while (true)
                {
                    string data = Console.ReadLine();
                    if (int.TryParse(data, out int guess))
                    {
                        return guess;
                    }
                    Console.WriteLine("Неверный формат входных данных, введите число");
                }
            }
            static void AddQuestion()
            {
                Console.WriteLine("Введите вопрос ");
                string question = Console.ReadLine();
                Console.WriteLine("Введите ответ ");
                int answer = GetUserAnswer();
                File.AppendAllText("questions.txt", question + "." + answer + "\n");
            }
            static void RemoveQuestion(List<string> questions)
            {
                for (int i = 0; i < questions.Count; i++)
                {
                    Console.WriteLine(i + 1 + " " + questions[i].Split('.')[0]);
                }
                Console.WriteLine("Выберите номер вопроса, который хотите удалить");
                while (true)
                {
                    int index = GetUserAnswer() - 1;
                    if (index >= 0 && index < questions.Count)
                    {
                        questions.RemoveAt(index);
                        foreach (string line in questions)
                        {
                            File.WriteAllText("questions.txt", string.Empty);
                            File.AppendAllText("questions.txt", line.Split('.')[0] + "." + line.Split('.')[1] + "\n");
                        }
                        break;
                    }
                    Console.WriteLine($"Введите число из диапазона от 1 до {questions.Count + 1}");
                }
            }
        }
    }
}