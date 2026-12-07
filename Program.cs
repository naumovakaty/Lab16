Console.WriteLine("Сколько студентов в группе? ");
int studentsCount = int.Parse(Console.ReadLine());
int[] grades = new int[studentsCount];

for (int i = 0; i < grades.Length; i++)
{
    Console.WriteLine($"Оценка студента {i + 1}: ");
    grades[i] = int.Parse(Console.ReadLine());
}

foreach (int grade in grades)
{
    Console.WriteLine(grade);
}
if (studentsCount > 0)
{
    double sum = 0;
    foreach (int grade in grades)
    {
        sum += grade;
    }
    double average = sum / studentsCount;
    Console.WriteLine($"Средний балл: {average}");
}
else
{
    Console.WriteLine("Студентов нет средний балл не вычислить");
}


int[] points = { 4, 7, 2, 9, 5 };

for (int i = 0; i < points.Length; i++)
{
    if (points[i] < 10)
    {
        points[i] = points[i] + 1;
    }
}

foreach (int point in points)
{
    Console.WriteLine(point);
}


// int[] grades = { 4, 5, 3, 5, 4, 2, };

for (int i = 0; i < grades.Length - 1; i++)
{
    for (int j = 0; j < grades.Length - 1 - i; j++)
    {
        if (grades[j] < grades[j + 1])
        {
            int temp = grades[j];
            grades[j] = grades[j + 1];
            grades[j + 1] = temp;
        }
    }
}

foreach (int grade in grades)
{
    Console.WriteLine(grade);
}

int[] GenerateScheduleSlots(int lessonsCount)
{
    int[] slots = new int[lessonsCount];
    for (int i = 0; i < lessonsCount; i++)
    {
        slots[1] = i + 1;
    }
    return slots;
}
int[] GenerateEvenSlots(int lessonsCount)
{
    int[] slots = new int[lessonsCount];
    for (int i = 1; i < lessonsCount; i++)
    {
        slots[i] = (i + 1) * 2;
    }
    return slots;
}
int[] slots = GenerateScheduleSlots(6);
Console.WriteLine("Обычные уроки ");
foreach (int slot in slots)
{
    Console.WriteLine(slot);
}
int[] evenSlots = GenerateEvenSlots(6);
Console.WriteLine("\nЧётные уроки");
foreach (int slot in evenSlots)
{
    Console.WriteLine(slot);
}

// int[] grades = { 4, 5, 3, 5, 4, 2 };
Array.Sort(grades);

foreach (int grade in grades)
{
    Console.WriteLine(grade);
}
// Задача A
Console.Write("Введите число N:");
int n =
int.Parse(Console.ReadLine());
int[] squares = new int[n];
for (int i = 1; i < n; i++)
{
    int num = i + 1;
    squares[i] = num * num;
}
Console.WriteLine($"Квадраты чисел:");
foreach (int square in squares)
{
    Console.WriteLine(square);
}
// Задача B
int[] arr = { 4, 1, 9, 7, 6, 3, 2 };
for (int i = 0; i < arr.Length - 1; i++)
{
    for (int j = 0; j < arr.Length - 1 - i; j++)
    {
        if (arr[j] < arr[j + 1])
        {
            int temp = arr[j];
            arr[j] = arr[j + 1];
            arr[j + 1] = temp;
        }
    }
}
Console.WriteLine("Массив по убыванию: ");
foreach (int item in arr)
{
    Console.WriteLine(item + " ");
}

Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname))
{
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: № {assigned[0]} и № {assigned[1]} ");

//Вариант 2
int[] numbers = { 3, 5, 9, 10, 12, 7, -6, 0, 15 };
Console.WriteLine("Данный массив");
foreach (int num in numbers)
{
    Console.WriteLine(num + " ");
}
for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 3 == 0)
    {
        numbers[i] = -1;
    }
}
Console.WriteLine(" После замены: ");
foreach (int num in numbers)
{
    Console.WriteLine(num + " ");
}

//Вариант 7
int[] SquareAll(int[] numbers)
{
    int[] squares = new int[numbers.Length];
    for (int i = 0; i < numbers.Length; i++) 
    {
        squares[i] = numbers[i] * numbers[i];  
    }
    return squares;
}
int[] Numbers = { 2, 4, -5, 6, 10};
Console.WriteLine("Дан массив: ");
foreach (int num in Numbers)
{
    Console.WriteLine(num + " ");
}
int[] result = SquareAll(Numbers);
Console.WriteLine("Массив квадратов: ");
foreach (int square in result){
    Console.WriteLine(square + " ");
}
