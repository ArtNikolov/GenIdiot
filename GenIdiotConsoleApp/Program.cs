namespace GenIdiotConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> tasks =
            [
                "Сколько будет 2 + 2 * 2?",
                "Сколько распилов нужно сделать, чтобы распилить бревно на 10 частей?",
                "На 2 руках 10 пальцев, сколько пальцев на 5 руках?",
                "Укол делается каждые 30 минут, сколько минут нужно на 3 укола?",
                "Горело 5 свечей, 2 потухли, сколько свечей осталось?"
            ];
            List<int> answers = [ 6, 9, 25, 60, 2 ];
            List<string> results = [];
            List<int> indexes = [];
            string diagnoz = "";
            while (true)
            {
                Console.Write("Введите имя ");
                string name = Console.ReadLine();
                double rightAnswerCount = 0;
                while (indexes.Count < tasks.Count)
                {
                    int index = new Random().Next(tasks.Count);
                    if (indexes.Contains(index) == false)
                    {
                        Console.WriteLine(tasks[index]);
                        int guess = GetUserAnswer();
                        if (guess == answers[index])
                        {
                            rightAnswerCount++;
                        }
                        indexes.Add(index);
                    }
                }
                    
                double rightAnswersPercent = rightAnswerCount / tasks.Count * 100;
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
                Console.WriteLine($"{name}, ты {diagnoz}");


                indexes.Clear();
                results.Add($"{name}: верных ответов: {rightAnswerCount}. {diagnoz}.");


                Console.WriteLine("Хотите увидеть результаты? Введите Да или Нет");
                string result = Console.ReadLine();
                if (result == "Да")
                {
                    GetResults(results);
                }


                Console.WriteLine("Хотите добавить вопрос? Введите Да или Нет");
                string add = Console.ReadLine();
                if (add == "Да")
                {
                    AddQuestion(tasks);
                    AddAnswer(answers);
                }


                Console.WriteLine("Не хотите сыграть еще раз? Введите Да или Нет");
                string end = Console.ReadLine();
                if (end == "Нет")
                {
                    break;
                }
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
            static void GetResults(List<string> results)
            {
                for (int i = 0; i < results.Count; i++)
                {
                    Console.WriteLine(results[i]);
                }
            }
            static List<string> AddQuestion(List<string> questions)
            {
                Console.WriteLine("Введите вопрос ");
                string question = Console.ReadLine();
                questions.Add(question);
                return questions;
            }
            static List<int> AddAnswer(List<int> answers)
            {
                Console.WriteLine("Введите ответ ");
                int answer = int.Parse(Console.ReadLine());
                answers.Add(answer);
                return answers;
            }

        }
    }
}
