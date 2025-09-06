using Practices;

public class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("TEST MENÜSÜ");
            Console.WriteLine("1 - MaxIncreasingSubArray");
            Console.WriteLine("2 - LongestVowelSubsequence");
            Console.WriteLine("3 - PeopleFromXml");
            Console.WriteLine("4 - EmployeeFilter");
            Console.WriteLine("0 - Çıkış");
            Console.WriteLine("====================================");
            Console.Write("Seçiminiz: ");
            var key = Console.ReadLine();

            switch (key)
            {
                case "1":
                    RunMaxIncreasingSubArrayTests();
                    break;
                case "2":
                    RunLongestVowelTests();
                    break;
                case "3":
                    RunPeopleFromXmlTests();
                    break;
                case "4":
                    RunEmployeeFilterTests();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Devam etmek için bir tuşa basın...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    // ------------------ MaxIncreasingSubArray ------------------
    private static void RunMaxIncreasingSubArrayTests()
    {
        Console.WriteLine("MaxIncreasingSubArray Test Sonuçları:");
        Console.WriteLine("====================================");

        var test1 = new List<int> { 1, 2, 3, 1, 2 };
        var test2 = new List<int> { 2, 5, 4, 3, 2, 1 };
        var test3 = new List<int> { 1, 2, 2, 3 };
        var test4 = new List<int> { 1, 3, 5, 4, 7, 8, 2 };
        var test5 = new List<int> { };

        Console.WriteLine("Test 1: " + MaxIncreasingSubArray.MaxIncreasingSubArrayAsJson(test1));
        Console.WriteLine("Test 2: " + MaxIncreasingSubArray.MaxIncreasingSubArrayAsJson(test2));
        Console.WriteLine("Test 3: " + MaxIncreasingSubArray.MaxIncreasingSubArrayAsJson(test3));
        Console.WriteLine("Test 4: " + MaxIncreasingSubArray.MaxIncreasingSubArrayAsJson(test4));
        Console.WriteLine("Test 5: " + MaxIncreasingSubArray.MaxIncreasingSubArrayAsJson(test5));
    }

    // ------------------ LongestVowelSubsequence ------------------
    private static void RunLongestVowelTests()
    {
        Console.WriteLine("LongestVowelSubsequence Test Sonuçları:");
        Console.WriteLine("======================================");

        var input1 = new List<string> { "aeiou", "bcd", "aaa" };
        Console.WriteLine("TEST 1 -> " + LongestVowelSubsequence.LongestVowelSubsequenceAsJson(input1));

        var input2 = new List<string> { "miscellaneous", "queue", "sky", "cooperative" };
        Console.WriteLine("TEST 2 -> " + LongestVowelSubsequence.LongestVowelSubsequenceAsJson(input2));

        var input3 = new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" };
        Console.WriteLine("TEST 3 -> " + LongestVowelSubsequence.LongestVowelSubsequenceAsJson(input3));

        var input4 = new List<string> { "algorithm", "education", "idea", "strength" };
        Console.WriteLine("TEST 4 -> " + LongestVowelSubsequence.LongestVowelSubsequenceAsJson(input4));

        var input5 = new List<string>();
        Console.WriteLine("TEST 5 -> " + LongestVowelSubsequence.LongestVowelSubsequenceAsJson(input5));
    }

    // ------------------ PeopleFromXml ------------------
    private static void RunPeopleFromXmlTests()
    {
        Console.WriteLine("PeopleFromXml Test Sonuçları:");
        Console.WriteLine("============================");

        string xml1 = @"<Root>
    <Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate></Person>
    <Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person>
</Root>";
        Console.WriteLine("TEST 1 -> " + PeopleFromXml.FilterPeopleFromXml(xml1));

        string xml2 = @"<Root>
    <Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person>
</Root>";
        Console.WriteLine("TEST 2 -> " + PeopleFromXml.FilterPeopleFromXml(xml2));

        string xml3 = @"<Root>
    <Person><Name>Zeynep</Name><Age>45</Age><Department>IT</Department><Salary>9000</Salary><HireDate>2010-01-10</HireDate></Person>
    <Person><Name>Ahmet</Name><Age>50</Age><Department>IT</Department><Salary>8000</Salary><HireDate>2015-05-20</HireDate></Person>
</Root>";
        Console.WriteLine("TEST 3 -> " + PeopleFromXml.FilterPeopleFromXml(xml3));

        string xml4 = @"<Root>
    <Person><Name>Fatma</Name><Age>33</Age><Department>Finance</Department><Salary>6000</Salary><HireDate>2018-11-01</HireDate></Person>
</Root>";
        Console.WriteLine("TEST 4 -> " + PeopleFromXml.FilterPeopleFromXml(xml4));

        string xml5 = @"<Root>
    <Person><Name>Selim</Name><Age>32</Age><Department>IT</Department><Salary>5500</Salary><HireDate>2018-08-05</HireDate></Person>
</Root>";
        Console.WriteLine("TEST 5 -> " + PeopleFromXml.FilterPeopleFromXml(xml5));
    }

    // ------------------ EmployeeFilter ------------------
    private static void RunEmployeeFilterTests()
    {
        Console.WriteLine("EmployeeFilter Test Sonuçları:");
        Console.WriteLine("=============================");

        var employees1 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };
        Console.WriteLine("TEST 1 -> " + FilterEmployee.FilterEmployees(employees1));

        var employees2 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Mehmet", 26, "Finance", 5000m, new DateTime(2021, 7, 1)),
            ("Zeynep", 39, "IT", 9000m, new DateTime(2018, 11, 20))
        };
        Console.WriteLine("TEST 2 -> " + FilterEmployee.FilterEmployees(employees2));

        var employees3 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Burak", 41, "IT", 6000m, new DateTime(2018, 6, 1))
        };
        Console.WriteLine("TEST 3 -> " + FilterEmployee.FilterEmployees(employees3));

        var employees4 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Canan", 29, "Finance", 8000m, new DateTime(2019, 9, 1)),
            ("Okan", 35, "IT", 7500m, new DateTime(2020, 5, 10))
        };
        Console.WriteLine("TEST 4 -> " + FilterEmployee.FilterEmployees(employees4));

        var employees5 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Elif", 27, "Finance", 6500m, new DateTime(2017, 12, 31))
        };
        Console.WriteLine("TEST 5 -> " + FilterEmployee.FilterEmployees(employees5));
    }
}
