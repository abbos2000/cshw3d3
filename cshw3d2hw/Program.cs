//TASK1
// List<int> numbers = new List<int> { 1, 2, 3, 2, 5 };
// int index = numbers.LastIndexOf(2);
// Console.WriteLine(index); 

//TASK2
// List<int> list1 = new List<int> { 1, 2, 3, 4 };
// List<int> list2 = new List<int> { 2, 3 };
// bool result = list2.All(x => list1.Contains(x));
// Console.WriteLine(result); 

//TASK3
// List<int> numbers = new List<int> { 1, 2, 3, 4 };
// numbers.Reverse();
// Console.WriteLine(string.Join(", ", numbers)); // 4,3,2,1


//TASK4
// List<int> numbers = new List<int>();
// if (numbers.Count == 0)
// {
//    Console.WriteLine("List is empty");   
// }
// else
// {
//     Console.WriteLine("List is not empty");    
// }


//TASK5
// List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
// List<int> sub = numbers.GetRange(1, 3);
// Console.WriteLine(string.Join(", ", sub)); 

//TASK6
// List<int> numbers = new List<int> { 5, 1, 4, 2, 3 };
// numbers.Sort();
// Console.WriteLine(string.Join(", ", numbers)); 

//TASK7
// List<int> numbers = new List<int> { 1, 2, 3 };
// numbers.Clear();
// Console.WriteLine(numbers.Count); 


//TASK8
// List<int> numbers = new List<int> { 5, 1, 9, 3 };
// int min = numbers.Min();
// int max = numbers.Max();
// Console.WriteLine($"Min={min}, Max={max}");

//TASK9
// List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
// numbers.RemoveAll(x => x % 2 == 0);
// Console.WriteLine(string.Join(", ", numbers));

//TASK10
// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// Random rnd = new Random();
// numbers = numbers.OrderBy(x => rnd.Next()).ToList();
// Console.WriteLine(string.Join(", ", numbers));
