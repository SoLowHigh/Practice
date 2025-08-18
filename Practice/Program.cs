internal class Program
{
    private static void Main(string[] args)
    {
        // получаем на вход строку
        Console.WriteLine("Введите количество фишек через запятую:");
        string[] input = Console.ReadLine().Split(','); // входные данные (1,  2,  3 )
                                                        // разделяем входные данные запятыми (1  2  3 )
        int[] nums = new int[input.Length]; // начальная расстановка фишек [1, 2, 3]

        // делаем из строки массив с кол-вом фишек у каждого места
        for (int i = 0; i < input.Length; i++)
        {
            nums[i] = int.Parse(input[i].Trim()); // вырезаем пробелы между элементами и парсим оттуда числа
            // пробелы между числами пока не убрал
        }

        // чекаем входные данные на корректность
        Console.Write("Вход: ");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write("{0} ", nums[i]);
        }

        // проверяем, что задача решаема
        int sum = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            sum += nums[i]; // считаем сумму всех фишек
        }
        if (sum % nums.Length != 0) // нет делимости суммы фишек на количество мест -- распределения поровну не выйдет
        {
            // Console.WriteLine("");
            // Console.WriteLine("Задача нерешаема: невозможно распределить фишки поровну");
            return;
        }
        else
        //     Console.WriteLine("");
        // Console.WriteLine("Задача решаема, дём дальш");


        // вычисляем подходящее место для старта фасовки (int nums[])
        // 1. вычисляем баланс фишек (так мы узнаем, где перевес больше всего)
        // 2. ищем место, с которого баланс будет минимален (указывает на нужное место, откуда вести распределение)
        // 3. ответ -- модуль суммы балансов из вычисленной точки

        // 2
        // адаптировал с кода из StackOverflow (https://ru.stackoverflow.com/questions/464364/)
        int numsTmp;
        int balanceSum = 0;
        for (int numsShift = 1; numsShift < nums.Length; numsShift++)
        {
            numsTmp = nums[nums.Length - 1];
            // Console.WriteLine(numsTmp);
            for (int i = nums.Length - 1; i != 0; i--)
            {
                nums[i] = nums[i - 1];
                balanceSum += nums[i];
            }
            nums[0] = numsTmp; // спасибо нейронке, подсобила с арифметикой

            
            // debug
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write("numsAlt[{0}] = {1}; ", i, nums[i]);
            }
            Console.Write("\n");

        }

        //

    }
    // 1
    // немного костыльный инпут для функции, но да ладно
    private static int[] BalanceCalc(int sum, int[] nums)
    {
        int perSeet = sum / nums.Length; // столько фишек должно оказаться у каждого
        int[] balance = new int[nums.Length]; // разница между исходным кол-вом фишек и конечным
        for (int i = 0; i < nums.Length; i++)
        {
            balance[i] = nums[i] - perSeet;
        }
        Console.Write("Баланс: ");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write("{0} ", balance[i]);
        }
        Console.Write("\n");
        return (balance);
    }
    // осталось сделать цикл вычисления балансов со всеми сдвигами в массиве, (сдвиги готовы)
    //          просуммировать модули массивов балансов и найти наименьший модуль  
        
}