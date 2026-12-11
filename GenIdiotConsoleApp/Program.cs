using System.Xml.Linq;

namespace GenIdiotConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("questions.txt") == false)
            {
                List<string> startQuestions =
                [
                    "Укол делается раз в 30 минут, сколько времени надо на 3 укола?60",
                    "На 2 руках 10 пальцев, сколько пальцев на 5 руках?25",
                    "Горело 5 свечей, 2 потухли, сколько осталось?2",
                    "2 + 2 * 2?6",
                    "Сколько распилов нужно сделать, чтобы распилить бревно на 10 частей?9"
                ];
                foreach (string question in startQuestions)
                {
                    File.AppendAllText("questions.txt", question + "\n");
                }
            }
            while (true)
            {
                List<string> questions = File.ReadAllLines("questions.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
                Console.Write("Введите имя ");
                string name = GetUserName();
                double rightAnswerCount = 0;
                QuestionReplace(questions);
                if (questions.Count == 0)
                {
                    Console.WriteLine("Список вопросов пуст, не хотите ли добавить новый? Введите Да или Нет");
                    string res = Console.ReadLine();
                    if (res == "Да")
                    {
                        AddQuestion();
                    }
                    else
                    {
                        Console.WriteLine("Список пуст. Игра окончена.");
                        break;
                    }
                }
                foreach (string line in questions)
                {
                    string question = line.Split('?')[0] + "?";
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
                string add = GetYesNo();
                if (add == "Да")
                {
                    AddQuestion();
                }


                Console.WriteLine("Хотите удалить вопрос? Введите Да или Нет");
                string delete = GetYesNo();
                if (delete == "Да")
                {
                    RemoveQuestion(questions);
                }


                Console.WriteLine("Хотите увидеть результаты? Введите Да или Нет");
                string result = GetYesNo();
                if (result == "Да")
                {
                    GetResults();
                }


                Console.WriteLine("Не хотите сыграть еще раз? Введите Да или Нет");
                string end = GetYesNo();
                if (end == "Нет")
                {
                    break;
                }
            }
            static string GetYesNo()
            {
                while (true)
                {
                    string input = Console.ReadLine().Trim();
                    if (input == "Да" || input == "да")
                    {
                        return "Да";
                    }
                    if (input == "Нет" || input == "нет")
                    {
                        return "Нет";
                    }
                    Console.Write("Неверный ввод. Введите Да или Нет ");
                }
            }
            static string GetUserName()
            {
                while (true)
                {
                    string userName = Console.ReadLine();
                    if (userName.Length < 10)
                    {
                        return userName;
                    }
                    else
                    {
                        Console.Write("Имя слишком длинное, введите другое ");
                    }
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
                    Console.Write("Неверный формат входных данных, введите число ");
                }
            }
            static void AddQuestion()
            {
                Console.WriteLine("Введите вопрос ");
                string question = Console.ReadLine();
                Console.WriteLine("Введите ответ ");
                int answer = GetUserAnswer();
                File.AppendAllText("questions.txt", question + answer + "\n");
            }
            static void RemoveQuestion(List<string> questions)
            {
                for (int i = 0; i < questions.Count; i++)
                {
                    Console.WriteLine(i + 1 + " " + questions[i].Split('?')[0]);
                }
                if (questions.Count <= 1)
                {
                    Console.WriteLine("В тесте должен остаться хотя бы один вопрос");
                    return;
                }
                else
                {
                    Console.Write("Выберите номер вопроса, который хотите удалить ");
                    while (true)
                    {
                        int index = GetUserAnswer() - 1;
                        if (index >= 0 && index < questions.Count)
                        {
                            questions.RemoveAt(index);
                            File.WriteAllLines("questions.txt", questions);
                            return;
                        }
                        Console.Write($"Введите число из диапазона от 1 до {questions.Count + 1} ");
                    }
                }
            }
        }
    }
}