using System;
using System.Collections.Generic;

namespace InterviewSolutions
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n=== Max Increasing Test  ===");
            var input1 = new List<int> { 1, 2, 3, 1, 2 };
            Console.WriteLine(MaxIncreasingSubArraySolver.MaxIncreasingSubArrayAsJson(input1));

            var input2 = new List<int> { 2, 5, 4, 3, 2, 1 };
            Console.WriteLine(MaxIncreasingSubArraySolver.MaxIncreasingSubArrayAsJson(input2));

            var input3 = new List<int> { 1, 2, 2, 3 };
            Console.WriteLine(MaxIncreasingSubArraySolver.MaxIncreasingSubArrayAsJson(input3));

            var input4 = new List<int> { 1, 3, 5, 4, 7, 8, 2 };
            Console.WriteLine(MaxIncreasingSubArraySolver.MaxIncreasingSubArrayAsJson(input4));

            var input5 = new List<int> { };
            Console.WriteLine(MaxIncreasingSubArraySolver.MaxIncreasingSubArrayAsJson(input5));


         
            Console.WriteLine("\n=== Longest Vowel Subsequence Test ===");
            var words1 = new List<string> { "aeiou", "bcd", "aaa" };
            Console.WriteLine(LongestVowelSubsequenceSolver.LongestVowelSubsequenceAsJson(words1));

            var words2 = new List<string> { "miscellaneous", "queue", "sky", "cooperative" };
            Console.WriteLine(LongestVowelSubsequenceSolver.LongestVowelSubsequenceAsJson(words2));

            var words3 = new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" };
            Console.WriteLine(LongestVowelSubsequenceSolver.LongestVowelSubsequenceAsJson(words3));

            var words4 = new List<string> { "algorithm", "education", "idea", "strength" };
            Console.WriteLine(LongestVowelSubsequenceSolver.LongestVowelSubsequenceAsJson(words4));

            var words5 = new List<string> {  };
            Console.WriteLine(LongestVowelSubsequenceSolver.LongestVowelSubsequenceAsJson(words5));

            
            Console.WriteLine("\n=== Filter People From XML Test kısmı ===");
            string xml1 = "<People><Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate>" +
                "</Person><Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person></People>";
            Console.WriteLine(FilterPeopleFromXmlSolver.FilterPeopleFromXml(xml1));

            string xml2 = "<People><Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person></People>";
            Console.WriteLine(FilterPeopleFromXmlSolver.FilterPeopleFromXml(xml2));

            string xml3 = "<People><Person><Name>Zeynep</Name><Age>45</Age><Department>IT</Department><Salary>9000</Salary><HireDate>2010-01-10</HireDate>" +
                "</Person><Person><Name>Ahmet</Name><Age>50</Age><Department>IT</Department><Salary>8000</Salary><HireDate>2015-05-20</HireDate></Person></People>";
            Console.WriteLine(FilterPeopleFromXmlSolver.FilterPeopleFromXml(xml3));

            string xml4 = "<People><Person><Name>Fatma</Name><Age>33</Age><Department>Finance</Department><Salary>6000</Salary><HireDate>2018-11-01</HireDate></Person></People>";
            Console.WriteLine(FilterPeopleFromXmlSolver.FilterPeopleFromXml(xml4));

            string xml5 = "<People><Person><Name>Selim</Name><Age>32</Age><Department>IT</Department><Salary>5500</Salary><HireDate>2018-08-05</HireDate></Person></People>";
            Console.WriteLine(FilterPeopleFromXmlSolver.FilterPeopleFromXml(xml5));



            Console.WriteLine("\n=== Last Question Test  ===");

           
            var employees1 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayse", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };
            Console.WriteLine(EmployeeAnalysis.FilterEmployees(employees1));

          
            var employees2 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Mehmet", 26, "Finance", 5000m, new DateTime(2021, 7, 1)),
            ("Zeynep", 39, "IT", 9000m, new DateTime(2018, 11, 20))
        };
            Console.WriteLine(EmployeeAnalysis.FilterEmployees(employees2));

           
            var employees3 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Burak", 41, "IT", 6000m, new DateTime(2018, 06, 01))
        };
            Console.WriteLine(EmployeeAnalysis.FilterEmployees(employees3));

           
            var employees4 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Canan", 29, "Finance", 8000m, new DateTime(2019, 9, 1)),
            ("Okan", 35, "IT", 7500m, new DateTime(2020, 5, 10))
        };
            Console.WriteLine(EmployeeAnalysis.FilterEmployees(employees4));

           
            var employees5 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Elif", 27, "Finance", 6500m, new DateTime(2017, 12, 31))
        };
            Console.WriteLine(EmployeeAnalysis.FilterEmployees(employees5));
        }
    }
}
