//task1

// System.Console.WriteLine("Enter your FirstName: ");
// string FirstName =Console.ReadLine();
// System.Console.WriteLine("Enter your LastName: ");
// string LastName =Console.ReadLine();

// System.Console.WriteLine("Enter your Age: ");
// int Age =Convert.ToInt32(Console.ReadLine());


// var person1 = new Person()
// {
//     FirstName = FirstName,
//     LastName = LastName,
//     Age = Age
// };
// person1.GetInfo();

// class Person
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;
//     public void GetInfo()
//     {
//         System.Console.WriteLine($"FirstName: {FirstName}");
//         System.Console.WriteLine($"LastName: {LastName}");
//         System.Console.WriteLine($"Age: {Age}");
//     }
// }


//task2


// System.Console.WriteLine("Text = ");
// string text = Console.ReadLine();

// System.Console.WriteLine("Likes : ");
// int likes = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine("Comments :");
// string comment = Console.ReadLine();

// var post1 = new Post();

// post1.SetPost(text);
// post1.Likes = likes;
// post1.AddComment(comment);

// post1.GetInfo();


// class Post
// {
//     public string Text;
//     public int Likes;
//     public List<string> Commets = new List<string>();

//     public void SetPost(string text)
//     {
//         Text = text;
//     }

//     public void AddLike()
//     {
//         Likes++;
//     }

//     public void AddComment(string comment)
//     {
//         Commets.Add(comment);
//     }

//     public void GetInfo()
//     {
//         System.Console.WriteLine($"Text = {Text}");
//         System.Console.WriteLine($"Likes : {Likes}");
//         System.Console.WriteLine();
//         System.Console.WriteLine("Comments :");

//         foreach (var c in Commets)
//         {
//             System.Console.WriteLine(c);
//         }
//     }
// }


//task3

// System.Console.Write("Enter player's name: ");
// string name = Console.ReadLine();

// System.Console.Write("Enter player's number: ");
// int number = Convert.ToInt32(Console.ReadLine());

// System.Console.Write("Enter player's position: ");
// string position = Console.ReadLine();

// System.Console.Write("Enter player's team: ");
// string team = Console.ReadLine();

// var player = new Player()
// {
//     Name = name,
//     Number = number,
//     Position = position,
//     Team = team
// };

// System.Console.WriteLine(player.GetInfo());

// player.ScoreGoal();
// player.AssistGoal("Neymar");


// class Player
// {
//     public string Name;
//     public int Number;
//     public string Position;
//     public string Team;

//     public void ScoreGoal()
//     {
//         System.Console.WriteLine($"{Name} scores a goal!");
//     }

//     public void AssistGoal(string playerName)
//     {
//         System.Console.WriteLine($"{Name} assists a goal for {playerName}.");
//     }

//     public string GetInfo()
//     {
//         return $"Name: {Name}\nNumber: {Number}\nPosition: {Position}\nTeam: {Team}";
//     }
// }


       
                 
                
                 
                 //HomeTask

//task1

// System.Console.Write("Your First Name :");
// string firstname = Console.ReadLine();

// System.Console.Write("Your Last Name : ");

// string lastname = Console.ReadLine();
// System.Console.Write("Your Age : ");

// int age = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine();

// Person person1 = new Person()
// {
//     FirstName = firstname,
//     LastName = lastname,
//     Age = age
// };

// person1.GetFullName();
// person1.GetBirthYear();
// class Person()
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;

//     public void GetFullName()
//     {
//         System.Console.WriteLine($"My name is {FirstName} {LastName}");
//     }
//     public void GetBirthYear()
//     {
//         System.Console.WriteLine($"My birth year is {2025-Age}");
//     }
// }


//task2

// System.Console.Write("width = ");
// int width = Convert.ToInt32(Console.ReadLine());
// System.Console.Write("height = ");
// int height = Convert.ToInt32(Console.ReadLine());

// Rectangle area = new Rectangle()
// {
//     width = width,
//     height = height
// };
// area.Area();
// class Rectangle
// {
//     public int width;
//     public int height;
//     public void Area()
//     {
//         System.Console.WriteLine($"Area = {width*height}");
//     }
// }

//task3


// System.Console.WriteLine();
// Student student1 = new Student()
// {
//   Name = "Shahrom Sharipov",
//   GradeLevel = 10,
//   TestScore = new int[] {80,95,100} 
// };

// System.Console.WriteLine(@$"Congratulations {student1.Name} on achieving above average scores {student1.Avarage()} in grade {student1.GradeLevel}! 
// Keep up the good work!");
// System.Console.WriteLine();

// Student student2 = new Student()
// {
//   Name = "Abdulloh Abdulloev",
//   GradeLevel = 8,
//   TestScore = new int[] {80,90,40} 
// };

// System.Console.WriteLine(@$"{student2.Name}, if you're having difficulties with your studies, don't hesitate to
// seek help. Your current average score is {student2.Avarage()} in grade {student2.GradeLevel}!");
// System.Console.WriteLine();


// Student student3 = new Student()
// {
//   Name = "Nurullo Sulaymonov",
//   GradeLevel = 11,
//   TestScore = new int[] {80,97,88} 
// };

// System.Console.WriteLine(@$"Congratulations {student3.Name} on achieving above average scores {student3.Avarage()} in grade {student3.GradeLevel}! 
// Keep up the good work!");
// System.Console.WriteLine();

// Student student4 = new Student()
// {
//   Name = "Alijoni Zabiri",
//   GradeLevel = 8,
//   TestScore = new int[] {70,90,100} 
// };

// System.Console.WriteLine(@$"Congratulations {student4.Name} on achieving above average scores {student4.Avarage()} in grade {student4.GradeLevel}! 
// Keep up the good work!");
// System.Console.WriteLine();

// Student student5 = new Student()
// {
//   Name = "Olimjon Tojiev",
//   GradeLevel = 9,
//   TestScore = new int[] {100,100,60} 
// };

// System.Console.WriteLine(@$"Congratulations {student5.Name} on achieving above average scores {student5.Avarage()} in grade {student5.GradeLevel}! 
// Keep up the good work!");
// System.Console.WriteLine();
// class Student
// {
//     public string Name;
//     public int GradeLevel;
//     public int [] TestScore;
    
//     public double Avarage()
//     {
//         int summa = 0;
//         for(int i=0; i < TestScore.Length; i++)
//         {
//             summa += TestScore[i];
//         }
//         return summa / TestScore.Length;

//     }
// }


//task4


// using System;

// public class Car
// {
//     public string Make { get; set; }
//     public string Model { get; set; }
//     public int Year { get; set; }
//     public double Mileage { get; set; }
//     public double Fuel { get; set; }

//     public Car(string make, string model, int year)
//     {
//         Make = make;
//         Model = model;
//         Year = year;
//         Mileage = 0;
//         Fuel = 0;
//     }

//     public void Drive(double miles)
//     {
//         if (Fuel < miles)
//         {
//             Console.WriteLine("Сӯзишворӣ кофӣ нест. Лутфан бакро пур кунед.");
//             return;
//         }

//         Fuel -= miles;
//         Mileage += miles;
//     }

//     public void AddFuel(double gallons)
//     {
//         if (gallons <= 0)
//             return;

//         Fuel += gallons;
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         // Creating a Car object
//         Car myCar = new Car("Toyota", "Camry", 2022);

//         // Printing initial information
//         Console.WriteLine($"Make: {myCar.Make}");
//         Console.WriteLine($"Model: {myCar.Model}");
//         Console.WriteLine($"Year: {myCar.Year}");
//         Console.WriteLine($"Mileage: {myCar.Mileage} miles");
//         Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

//         // Adding fuel first
//         myCar.AddFuel(100);

//         // Driving the car
//         myCar.Drive(100);

//         // Printing updated information
//         Console.WriteLine("\nAfter the trip and refueling:");
//         Console.WriteLine($"Mileage: {myCar.Mileage} miles");
//         Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");
//     }
// }



