
//Задание № 1
using System;

Console.WriteLine("\tЗадание № 1");
//Console.WriteLine("Введите число от 1 до 100 ");
//if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= 100)
//{
//    int remains3 = number % 3;
//    int remains5 = number % 5;
//    if (remains3 == 0 && remains5 == 0)
//    {
//        Console.WriteLine("Fizz Buzz");
//    }
//    else if (remains3 == 0 && remains5 != 0)
//    {
//        Console.WriteLine("Fizz");
//    }
//    else if (remains3 != 0 && remains5 == 0)
//    {
//        Console.WriteLine("Buzz");
//    }
//    else
//    {
//        Console.WriteLine("Вы ввели число " + number);
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных");
//}

//Задание № 2
Console.WriteLine("\tЗадание № 2");
//Console.Write("Введите первое число (значение): ");
//if (int.TryParse(Console.ReadLine(), out int number1))
//{
//    Console.Write("Введите второе число (процент): ");
//    if (int.TryParse(Console.ReadLine(), out int number2) && number2 >= 0)
//    {
//        Console.WriteLine(number2 + " процентов от " + number1 + " равно " + (double)number1*number2/100);
//    }
//    else
//    {
//        Console.WriteLine("Ошибка ввода данных");
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных");
//}

        //Задание № 3
Console.WriteLine("\tЗадание № 3");
//int number;
//Console.Write("Введите первое число: ");
//string number1=Console.ReadLine();
//if (int.TryParse(number1, out number))
//{
//    Console.Write("Введите второе число: ");
//    string number2 = Console.ReadLine();
//    if (int.TryParse(number2, out number))
//    {
//        Console.Write("Введите третье число: ");
//        string number3 = Console.ReadLine();
//        if (int.TryParse(number3, out number))
//        {
//            Console.Write("Введите четвертое число: ");
//            string number4 = Console.ReadLine();
//            if (int.TryParse(number4, out number))
//            {                
//                int result= int.Parse(number1 + number2 + number3 + number4);
//                Console.WriteLine("Число, содержащее введенные цифры: " + result);
//            }
//            else
//            {
//                Console.WriteLine("Ошибка ввода четвертого числа!");
//            }
//        }
//        else
//        {
//            Console.WriteLine("Ошибка ввода третьего числа!");
//        }
//    }
//    else
//    {
//        Console.WriteLine("Ошибка ввода второго числа!");
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода первого числа!");
//}

//Задание № 4
Console.WriteLine("\tЗадание № 4");
//int num;
//Console.Write("Введите шестизначное число: ");
//string value=Console.ReadLine();
//if (int.TryParse(value, out num)&& (value.Length == 6))
//{   
//    Console.Write("Введите первый номер разряда для обмена цифр: ");
//    if (int.TryParse(Console.ReadLine(), out int index1) && (index1 > 0) && (index1 < 7))
//    {
//        Console.Write("Введите второй номер разряда для обмена цифр: ");
//        if (int.TryParse(Console.ReadLine(), out int index2) && (index2 > 0) && (index2 < 7))
//        {
//            char[] numbers = value.ToCharArray();
//            char temp = numbers[index1 - 1];
//            numbers[index1 - 1] = numbers[index2 - 1];
//            numbers[index2 - 1] = temp;
//            string res = new string(numbers);
//            int result = int.Parse(res);
//            Console.WriteLine("Число после преобразования: " + result);
//        }
//        else
//        {
//            Console.WriteLine("Ошибка ввода индекса");
//        }
//    }
//    else
//    {
//        Console.WriteLine("Ошибка ввода индекса");
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных, число введено не правильно");
//}

        //Задание № 5
Console.WriteLine("\tЗадание № 5");
//Console.Write("Введите дату: ");
//string data=Console.ReadLine();
//if (DateTime.TryParse(data, out DateTime datе))
//{
//    string season=null;
//    switch (datе.ToString("MM"))
//    { 
//       case "12":
//       case "02":
//       case "01":
//            season = "Зима";
//            break;
//       case "03":
//       case "04":
//       case "05":
//            season = "Весна";
//            break;
//        case "06":
//        case "07":
//        case "08":
//            season = "Лето";
//            break;
//        case "09":
//        case "10":
//        case "11":
//            season = "Осень";
//            break;
//    }
//    Console.WriteLine( "Введенная дата: " + datе.ToString("dd.MMMM.yyyy") +  " относиться к сезону: " + season + ", день недели: " + datе.ToString("dddd"));
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных, дата введена не правильно!");
//}

        //Задание № 6
Console.WriteLine("\tЗадание № 6");
//Console.Write("Введите значение температуры: ");
//if (double.TryParse(Console.ReadLine(), out double temperatura))
//{    
//    Console.WriteLine("Выберите действие: ");
//    Console.WriteLine("1 - перевести введенную температуру из Фаренгейта в Цельсий;");
//    Console.WriteLine("2 - перевести введенную температуру из Цельсия в Фаренгейт;");
//    string format = Console.ReadLine();
//    double result;
//    switch (format)
//    {
//        case "1":       //Из Фаренгейта в Цельсий
//            result = (temperatura - 32) * 5 / 9;                      
//            Console.WriteLine(string.Format("Температура: {0:+#.0;-#.0;0}°F ", temperatura) + string.Format("соответствует температуре: {0:+#.0;-#.0;0}°C", result));
//            break;
//        case "2":       //Из Цельсия в Фаренгейт
//            result = temperatura * 9 / 5 + 32;
//            Console.WriteLine(string.Format("Температура: {0:+#.0;-#.0;0}°C ",  temperatura) + string.Format("соответствует температуре: {0:+#.0;-#.0;0}°F", result));
//            break;
//            default:
//            Console.WriteLine("Ошибка выбора действия");
//            break;
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных!");
//}

        //Задание № 7
Console.WriteLine("\tЗадание № 7");
//Console.Write("Введите начало диапозона: ");
//if (int.TryParse(Console.ReadLine(), out int begin))
//{
//    Console.Write("Введите конец диапозона: ");
//    if (int.TryParse(Console.ReadLine(), out int end))
//    {
//        if (begin>end)
//        {
//            begin += end;
//            end = begin-end;
//            begin -= end;
//        }
//        Console.WriteLine("Все четные числа диапозона от " + begin + " до " + end + ":");
//        for (int i = begin; i <= end; i++)
//        {
//            if (i%2==0)
//            {
//                Console.Write(i + " ");
//            }
//        }
//    }
//    else
//    {
//        Console.WriteLine("Ошибка ввода данных!");
//    }
//}
//else
//{
//    Console.WriteLine("Ошибка ввода данных!");
//}