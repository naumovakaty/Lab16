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

