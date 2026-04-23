using System;

class Program
{
    static void Main()
    {
        int size = 20;
        Student[] students = new Student[size];

        FillStudentsUniqueByMissedHours(students);

        Console.WriteLine("Initial array (unsorted):");
        PrintStudents(students);

        SelectionSortByMissedHoursAscending(students);

        Console.WriteLine();
        Console.WriteLine("Sorted array by missedHours (ascending):");
        PrintStudents(students);

        int targetMissedHours = 100;

        Student found = BinarySearchByMissedHours(students, targetMissedHours);

        Console.WriteLine();
        if (found == null)
        {
            Console.WriteLine("Student with missedHours = " + targetMissedHours + " was not found.");
        }
        else
        {
            Console.WriteLine("Result for missedHours = " + targetMissedHours + ":");
            Console.WriteLine("Faculty: " + found.Faculty);
            Console.WriteLine("Course: " + found.Course);
            Console.WriteLine("Student: " + found.LastName);
        }
    }

    static void FillStudentsUniqueByMissedHours(Student[] students)
    {
        Random random = new Random();

        string[] lastNames = { "Ivanenko", "Petrenko", "Shevchenko", "Koval", "Bondar", "Melnyk", "Tkachenko", "Moroz",
                               "Kravchenko", "Polishchuk", "Rudenko", "Savchenko", "Kozak", "Hrytsenko", "Marchenko",
                               "Boyko", "Lysenko", "Sydorenko", "Klymenko", "Taran" };

        string[] faculties = { "FICT", "FME", "FEL", "FKNT", "FAE" };

        int[] usedMissedHours = new int[students.Length];
        int usedCount = 0;

        for (int i = 0; i < students.Length; i++)
        {
            int missedHours;
            do
            {
                
                missedHours = random.Next(0, 201); // 0..200
            }
            while (Contains(usedMissedHours, usedCount, missedHours) || (missedHours == 100 && i != 0));

            if (i == 0) missedHours = 100; 

            usedMissedHours[usedCount] = missedHours;
            usedCount++;

            string lastName = lastNames[i % lastNames.Length];
            int course = random.Next(1, 5); // 1..4
            string faculty = faculties[random.Next(0, faculties.Length)];

            students[i] = new Student(lastName, course, faculty, missedHours);
        }
    }

    static bool Contains(int[] array, int length, int value)
    {
        for (int i = 0; i < length; i++)
        {
            if (array[i] == value) return true;
        }
        return false;
    }

    static void PrintStudents(Student[] students)
    {
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine(students[i].ToLine());
        }
    }

    static void SelectionSortByMissedHoursAscending(Student[] students)
    {
        for (int startIndex = 0; startIndex < students.Length - 1; startIndex++)
        {
            int minIndex = startIndex;

            for (int j = startIndex + 1; j < students.Length; j++)
            {
                if (students[j].MissedHours < students[minIndex].MissedHours)
                {
                    minIndex = j;
                }
            }

            if (minIndex != startIndex)
            {
                Swap(students, startIndex, minIndex);
            }
        }
    }

    static Student BinarySearchByMissedHours(Student[] students, int targetMissedHours)
    {
        int left = 0;
        int right = students.Length - 1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            int middleValue = students[middle].MissedHours;

            if (middleValue == targetMissedHours)
                return students[middle];

            if (targetMissedHours < middleValue)
                right = middle - 1;
            else
                left = middle + 1;
        }

        return null;
    }

    static void Swap(Student[] students, int i, int j)
    {
        Student temp = students[i];
        students[i] = students[j];
        students[j] = temp;
    }
}