//Console.WriteLine("Hello, World!");
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

//int num1 = 2;
//int num2 = 3;
//int sum = num1 + num2;


//string myName = "sahil";`
//{
//    Console.WriteLine(myName);
//}
//string name;

//name = Console.ReadLine();

//Console.WriteLine("Name Is");
//Console.WriteLine(name);

//Console.WriteLine("Name Is "+name);

//Console.WriteLine($"name is {name} ");


// 2 numbers sum result
//int value1, value2, result;
//Console.WriteLine("Please enter Value 1");

//value1 = int.Parse(Console.ReadLine());
//// int   = string int.Prase use for convert 
//// any data type to int
//Console.WriteLine("Please enter Value 2");
//value2 = int.Parse(Console.ReadLine());

//result = value1 + value2;

//Console.WriteLine($"result is {result}");



//string name, age;
//Console.WriteLine("Please enter your name");
//name = Console.ReadLine();
//age = Console.ReadLine();
//Console.WriteLine($"hello {name}");
//Console.WriteLine($"your age is {age}");

//int rollnumber;
//string section;
//Console.WriteLine("Please enter your roll number");
//rollnumber = Console.ReadLine();
//Console.WriteLine('Please enter your section');
//section = Console.ReadLine();
//Console.WriteLine($"your roll number is {rollnumber}");
//Console.WriteLine($"your section is {section}");


//question - Ask for student name, roll number, and age — print an ID-card style output (3 lines).

//string name, age;
//int rollnumber;
//Console.WriteLine("Please enter your name");
//Console.WriteLine("please enter your roll number");
//Console.WriteLine("please enter your age");
//name = Console.ReadLine();
//rollnumber = int.Parse(Console.ReadLine()); 
//age = Console.ReadLine();
//Console.WriteLine($"Your name is {name}");
//Console.WriteLine($"Your roll number is {rollnumber}");
//Console.WriteLine($"Your age is {age}");


//question - Take product name(string) and price(int), print<product> costs<price> rupees.

//string productName;
//int productPrice;
//Console.WriteLine("Please enter product name");
//productName = Console.ReadLine();
//Console.WriteLine("Please enter product price");
//productPrice = int.Parse(Console.ReadLine());
//Console.WriteLine($"product name is {productName}");
//Console.WriteLine($"product price is {productPrice} rupees");

//question Take book title (string) and number of pages (int), print both.

//string bookTitle;
//int numberOfPages;
//Console.WriteLine("Please enter book title");
//bookTitle = Console.ReadLine();
//Console.WriteLine("Please enter number of pages");
//numberOfPages = int.Parse(Console.ReadLine());
//Console.WriteLine($"Book title is {bookTitle}");
//Console.WriteLine($"Number of pages is {numberOfPages}");

//question Ask name, age, and city — print in this order: city, name, age.

//string name, age, city;
//Console.WriteLine("please enter city name");
//city = Console.ReadLine();
//Console.WriteLine("please enter your name");
//name = Console.ReadLine();
//Console.WriteLine("please enter your age");
//age = Console.ReadLine();

//Console.WriteLine($"Your city is {city}");
//Console.WriteLine($"Your name is {name}");
////Console.WriteLine($"Your age is {age}");
///
//Console.WriteLine($"Your city is {city}, your name is {name}, and your age is {age}");


//question Ask for day, month, year (three ints), print as <day>-<month>-<year>.

//int day, month, year;
//Console.WriteLine("Please enter day");
//day = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter month");
//month = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter year");
//year = int.Parse(Console.ReadLine());

//Console.WriteLine($"Date is {day}-{month}-{year}");

//Console.WriteLine($"Day is {day}");
//Console.Write($"Month is {month}");
//Console.Write($"Year is {year}");


//question Ask for a username (string) and a PIN (int), print a login confirmation line.

//string username;
//int PIN;
//Console.WriteLine("Please enter your username");
//username = Console.ReadLine();
//Console.WriteLine("please enter your PIN");
//PIN = int.Parse(Console.ReadLine());
//Console.WriteLine($"Login confirmation: Username");
//Console.WriteLine($"Login confirmation: PIN");


//question Take school name (string), total students (int), total teachers (int) — print a 3-line summary.

//string schoolName;
//int students, teachers;
//Console.WriteLine("Please enter school name");
//schoolName = Console.ReadLine();
//Console.WriteLine("Please enter total number of students");
//students = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter total number of teachers");
//teachers = int.Parse(Console.ReadLine());
//Console.WriteLine($"School name is {schoolName}");
//Console.WriteLine($"Total number of students is {students}");
//Console.WriteLine($"Total number of teachers is {teachers}");


//part - B

//question Take two numbers and print their sum.

//int num1, num2, sum;
//Console.WriteLine("Please enter num 1");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter num 2");
//num2 = int.Parse(Console.ReadLine());
//sum = num1 + num2;
//Console.WriteLine($"sum is {sum}");

//question Take two numbers and print their difference (first minus second).

//int num1, num2, difference;
//Console.WriteLine("Please enter num 1");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter num 2");
//num2 = int.Parse(Console.ReadLine());
//difference = num1 - num2;
//Console.WriteLine($"difference is {difference}");


//question Take two numbers and print their product (multiplication).

//int num1, num2, product;
//Console.WriteLine("Please enter num 1");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter num 2");
//num2 = int.Parse(Console.ReadLine());
//product = num1 * num2;
//Console.WriteLine($"product is {product}");


//question Take two numbers and print the result of division (first divided by second).


//int num1, num2 ,division;
//Console.WriteLine("Please enter num 2");
//num2 = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter num 1");
//num1 = int.Parse(Console.ReadLine());
//division = num2 / num1;
//Console.WriteLine($"division is {division}");


//question Take two numbers and print the remainder using %.

//int num1, num2, remainder;
//Console.WriteLine("Please enter num 1");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter num 2");
//num2 = int.Parse(Console.ReadLine());
//remainder = num1 % num2;
//Console.WriteLine($"remainder is {remainder}");


//Question Take a student's name and two subject marks, print the name and the total marks.


//string studentName;
//int subject1Marks, subject2Marks, totalMarks;
//Console.WriteLine("Please enter student's name");
//studentName = Console.ReadLine();
//Console.WriteLine("Please enter marks for subject 1");
//subject1Marks = int.Parse(Console.ReadLine());  
//Console.WriteLine("Please enter marks for subject 2");
//subject2Marks = int.Parse(Console.ReadLine());
//totalMarks = subject1Marks + subject2Marks;
//Console.WriteLine($"Student's name is {studentName}");
//Console.WriteLine($"Total marks are {totalMarks}");


//Question Take three subject marks and print their sum.



//int subject1Marks, subject2Marks, subject3Marks, totalMarks;
//Console.WriteLine("Please enter marks for subject 1");
//subject1Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 2");
//subject2Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 3");
//subject3Marks = int.Parse(Console.ReadLine());
//totalMarks = subject1Marks + subject2Marks + subject3Marks;
//Console.WriteLine($"Total marks are {totalMarks}");



//Question Take a price (int) and a quantity (int), print the total cost (price × quantity).


//int price, quantity, totalCost;
//Console.WriteLine("Please enter price");
//price = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter quantity");
//quantity = int.Parse(Console.ReadLine());
//totalCost = price * quantity;
//Console.WriteLine($"Total cost is {totalCost}");



//Question  Take the current year and a birth year, print the age (subtraction).


//int currentYear, birthYear, age;
//Console.WriteLine("Please enter current year");
//currentYear = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter birth year");
//birthYear = int.Parse(Console.ReadLine());
//age = currentYear - birthYear;
//Console.WriteLine($"Your age is {age}");



//Question Take five subject marks, print the total, then print the average (total ÷ 5).


//int subject1Marks,subject2Marks ,subject3Marks,subject4Marks,subject5Marks,totalMarks,average;
//Console.WriteLine("please enter subject1Marks");
//subject1Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter subject2Marks");
//subject2Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter subject3Marks");
//subject3Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter subject4Marks");
//subject4Marks = int.Parse(Console.ReadLine());
//Console.WriteLine("please enter subject5Marks");
//subject5Marks = int.Parse(Console.ReadLine());
//totalMarks = subject1Marks +subject2Marks + subject3Marks +subject4Marks + subject5Marks;
//Console.WriteLine($"totalMarks is {totalMarks}");
//average = totalMarks / 5;
//Console.WriteLine($"average is {average}");


//int v1, v2;
//v1 = 400;
//v2 = 500;
////v1 = v2;
//v1 = 100;
//Console.WriteLine(v1 + v2);


//PART I

//question 1. Ask the user's height in feet (double) and print Your height is <height> feet.

//double height;
//Console.WriteLine("Please enter your height in feet");
//height = int.Parse(Console.ReadLine());
//Console.WriteLine($"Your height is {height} feet");


//Question 2.Ask name (string), age (int), and weight (double) — print all three lines.

//string name;
//int age;
//double weight;
//Console.WriteLine("Please enter your name");
//name = Console.ReadLine();
//Console.WriteLine("Please enter your age");
//age = int.Parse(Console.ReadLine());
//Console.WriteLine("Please enter your weight");
//weight = int.Parse(Console.ReadLine());
//Console.WriteLine($"Your name is {name}");
//Console.WriteLine($"Your age is {age}");
//Console.WriteLine($"Your weight is {weight}");


//Question 3 Ask for a grade letter (char) and print Your grade is <grade>.

//char grade;
//Console.WriteLine("Please enter your grade letter");
//grade = char.Parse(Console.ReadLine());
//Console.WriteLine($"your grade is {grade}");


//Question 4 Ask a yes-question stored in a bool (e.g. "Do you play cricket? type true or false") and print it back.


//Console.WriteLine("Do you play cricket? type true or false");
//bool playingCricket = Convert.ToBoolean(Console.ReadLine());
//Console.WriteLine($"Your answer is {playingCricket}");


//Question 5  Ask for the price of a pen (decimal) and print A pen costs <price> rupees.

//decimal penprice;
//Console.WriteLine("Please enter the price of a pen");
//penprice = decimal.Parse(Console.ReadLine());
//Console.WriteLine($"A pen costs {penprice} rupees");


//Question 6  Store your country's population in a long (in code, no input) and print it.

//long population = 1500000000;
//Console.WriteLine($"population of my country is {population}");


//Question 7   Ask student name (string), grade (char), percentage (double) — print a 3-line report card.


//string name;
//Console.WriteLine("Please enter student's name");
//name = Console.ReadLine();
//char grade;
//Console.WriteLine("Please enter grade");
//grade = char.Parse(Console.ReadLine());
//double percentage;
//Console.WriteLine("Please enter percentage(%)");
//percentage = double.Parse(Console.ReadLine());
//Console.WriteLine($"Student name is {name}");
//Console.WriteLine($"Student grade is {grade}");
//Console.WriteLine($"Student percentage is {percentage}%");


//Question 8  Ask for two double numbers and print their division result (check: is the decimal kept?).

//double num1, num2, division;
//Console.WriteLine("please enter num 1");
//num1 = double.Parse(Console.ReadLine());
//Console .WriteLine("please enter num 2");
//num2 = double.Parse(Console.ReadLine());
//division = num1 / num2;
//Console.WriteLine($"division is {division}");


//Question 9  Ask temperature (double) and print Today it is <temp> degrees.


//double temperature;
//Console.WriteLine("Please enter temperature");
//temperature = double.Parse(Console.ReadLine());
//Console.WriteLine($"Today it is {temperature} degrees");


//Question 10 Make an ID card: name(string), roll no(int), section(char), fee paid(bool) — print 4 lines.

//string name; 
//Console.WriteLine("Please enter your name");
//name = Console.ReadLine();
//int rollNo;
//Console.WriteLine("Please enter your roll number");
//rollNo = int.Parse(Console.ReadLine());
//char section;
//Console.WriteLine("Please enter your section");
//section = char.Parse(Console.ReadLine());
//bool feePaid;
//Console.WriteLine("fees paid krdi kya ?  true or false me btao");
//feePaid = Convert.ToBoolean(Console.ReadLine());
//Console.WriteLine($"Student name is {name}");
//Console.WriteLine($"Student roll number is {rollNo}");
//Console.WriteLine($"Student section is {section}");
//Console.WriteLine($"Student fee status is {feePaid}");



//PART II

//Question 11  Take marks of 3 subjects (double) — print total and average (average must keep decimals).

//double subject1Marks, subject2Marks, subject3Marks, totalMarks, average;
//Console.WriteLine("Please enter marks for subject 1");
//subject1Marks = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 2");
//subject2Marks = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 3");
//subject3Marks = double.Parse(Console.ReadLine());
//totalMarks = subject1Marks + subject2Marks + subject3Marks;
//Console.WriteLine($"Total marks are {totalMarks}");
//average = totalMarks / 3;
//Console.WriteLine($"Average marks are {average}"); 


//Qustion 12 Take Celsius temperature (double) — convert to Fahrenheit: (c * 9 / 5) + 32.

//double celsius, fahrenheit;
//Console.WriteLine("Please enter temperature in Celsius");
//celsius = double.Parse(Console.ReadLine());
//fahrenheit = (celsius * 9 / 5) + 32;
//Console.WriteLine($"Temperature in Fahrenheit is {fahrenheit}");


//Question 13 Take radius of a circle (double) — print area: 3.14 * radius * radius.


//double radius, area;
//Console.WriteLine("Please enter radius of a circle");
//radius = double.Parse(Console.ReadLine());
//area = 3.14 * radius * radius;
//Console.WriteLine($"Area of the circle is {area}");


//Question 14 Take length and width of a room (double) — print the area.


//double length, width, area;
//Console.WriteLine("Please enter length of the room");
//length = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter width of the room");
//width = double.Parse(Console.ReadLine());
//area = length * width;
//Console.WriteLine($"Area of the room is {area}");


//Question 15  Take a price (decimal) and quantity (int) — print a small bill

//decimal price, total;
//int quantity;
//Console.WriteLine("Please enter price");
//price = decimal.Parse(Console.ReadLine());
//Console.WriteLine("Please enter quantity ");
//quantity = int.Parse(Console.ReadLine());
//total = price * quantity;
//Console.WriteLine($"Total bill is {total}");


//Question 16   Take a 2-digit number (int) — print the tens digit and ones digit using / and %.


//int number, tensDigit, onesDigit;
//Console.WriteLine("Please enter a 2-digit number");
//number = int.Parse(Console.ReadLine());
//tensDigit = number / 10;
//Console.WriteLine($"Tens digit is {tensDigit}");
//onesDigit = number % 10;
//Console.WriteLine($"Ones digit is {onesDigit}");





//Question 17     Take total minutes (int) — print as hours and minutes (130 → 2 hours 10 minutes). Hint: / 60 and % 60.

//int totalMinutes, hours, otherMinutes ;
//Console.WriteLine("Please enter total minutes");
//totalMinutes = int.Parse(Console.ReadLine());
//hours = totalMinutes / 60;
//Console.WriteLine($"Hours are {hours}");
//otherMinutes = totalMinutes % 60;
//Console .WriteLine($"Minutes are {otherMinutes}");



//Question 18  Take an amount in rupees (int) — print how many 100-rupee notes and how much is left over.



//int amount, notes, left;
//Console.WriteLine("Please enter amount in rupees");
//amount = int.Parse(Console.ReadLine());
//notes = amount / 100;
//Console.WriteLine($"Number of 100-rupee notes are {notes}");
//left = amount % 100;
//Console.WriteLine($"Amount left over is {left} rupees");


//Question 19   Take principal, rate, and years (double) — print simple interest: (p * r * t) / 100.


//double principal, rate, years, simpleInterest;
//Console.WriteLine("Please enter principal amount");
//principal = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter rate of interest");
//rate = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter number of years");
//years = double.Parse(Console.ReadLine());
//simpleInterest = (principal * rate * years) / 100;
//Console.WriteLine($"Simple interest is {simpleInterest}");



//Question 20  Take marks of 5 subjects (double) — print total, average, and percentage (out of 500).


//double subject1, subject2, subject3, subject4, subject5, totalMarks, average, percentage;
//Console.WriteLine("Please enter marks for subject 1");
//subject1 = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 2");
//subject2 = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 3");
//subject3 = double.Parse(Console.ReadLine());
//Console.WriteLine("Please enter marks for subject 4");
//subject4 = double.Parse(Console.ReadLine());
//Console.WriteLine("please enter marks for subject 5");
//subject5 = double.Parse(Console.ReadLine());
//totalMarks = subject1 + subject2 + subject3 + subject4 + subject5;
//Console.WriteLine($"Total marks are {totalMarks}");
//average = totalMarks / 5;
//Console.WriteLine($"Average marks are {average}");
//percentage = (totalMarks / 500) * 100;
//Console.WriteLine($"Percentage is {percentage}%");



//Part 1 

//1.  Check if a number is positive  
//Input: 5
//Output: Positive number


//int num1;
//Console.WriteLine("Please enter a number");
//num1 = int.Parse(Console.ReadLine());
//if(num1 == 5)
//{
//    Console.WriteLine("num1 is positive");
//}
//else
//{
//    Console.WriteLine("num1 is negative");
//}



//2.Check if a number is negative
//Input: -3
//Output: Negative number  


//int num;
//Console.WriteLine("Please enter a number");
//num = int.Parse(Console.ReadLine());
//if (num < 0)
//{
//    Console.WriteLine("num1 is negative");
//}
//else
//{
//    Console.WriteLine("num1 is positive");
//}


//3.Check if a number is even
//Input: 8
//Output: Even number


//int num ;
//Console.WriteLine("Please enter a number");
//num = int.Parse(Console.ReadLine());
//if(num %2 == 0)
//{
//    Console.WriteLine("num is even");
//}
//else
//{
//    Console.WriteLine("num is not even");
//}


//4..Check if a number is odd
//Input: 9
//Output: Odd number


//int num;
//Console.WriteLine("Please enter a number");
//num = int.Parse(Console.ReadLine());
//if(num %2 != 0)
//{
//    Console.WriteLine("num is odd");
//}
//else
//{
//    Console.WriteLine("num is not odd");
//}


//5.   Check if a number is zero  
//Input: 0 
//Output: Number is Zero  



//int num;
//Console.WriteLine("Please enter a number");
//num = int.Parse(Console.ReadLine());
//if (num == 0)
//{
//    Console.WriteLine("num is zero");

//}
//else
//{
//    Console.WriteLine("num is not zero");
//}


//6.Check if a string is empty
//Input: ""
//Output: String is empty  


//string str;
//Console.WriteLine("Please enter a string");
//str = Console.ReadLine();
//if (str == "")
//{
//    Console.WriteLine("string is empty");
//}
//else
//{
//    Console.WriteLine("string is not empty");
//}


//7.Check if an entered password is correct
//Input: "admin123"
//Output: Access Granted  


//string password;
//Console.WriteLine("Please enter your password");
//password = Console.ReadLine();
//if (password == "admin123")
//{
//    Console.WriteLine("Access Granted");
//}
//else
//{
//    Console.WriteLine("password is wrong");
//}


//8.Check if a student passed(minimum 40 marks)  
//Input: 35
//Output: Failed  


//int marks;
//Console.WriteLine("please enter students marks");
//marks = int.Parse(Console.ReadLine());
//if(marks < 40)
//{
//    Console.WriteLine("students is failed");
//}
//else
//{
//    Console.WriteLine("student is pass");
//}


//9.Check if an employee worked overtime(more than 60 hours)
//Input: 45
//Output: Overtime not Done  


//int employehours;
//Console.WriteLine("please enter emplyehours");
//employehours = int.Parse(Console.ReadLine());
//if(employehours > 60)
//{
//    Console.WriteLine("overtime kr lia");
//}
//else
//{
//    Console.WriteLine("overtime not done");
//}


//10.Check if a customer is eligible for a discount (amount greater than 500)  
//Input: 1500
//Output: Eligible for Discount


//int amount;
//Console.WriteLine("please enter amount ");
//amount = int.Parse(Console.ReadLine());
//if (amount > 500)
//{
//    Console.WriteLine("customer is eligible for discount");
//}
//else
//{
//    Console.WriteLine("not eligible for discount");
//}


//part 2

//11. Check if a number is greater than 100
//Input: 120
//Output: Number is greater than 100  


//int num;
//Console.WriteLine("please enter a number");
//num = int.Parse(Console.ReadLine());
//if(num > 100)
//{
//    Console.WriteLine("number is greater than 100");
//}
//else
//{
//    Console.WriteLine("number is not greater than 100");
//}



//12. Check if a number is less than 50  
//Input: 30
//Output: Number is less than 50  


//int num;
//Console.WriteLine("please enter a number");
//num = int.Parse(Console.ReadLine());
//if(num < 50)
//{
//    Console.WriteLine("number is less than 50");
//}
//else
//{
//    Console.WriteLine("number is not less than 50");
//}


//13.Check if a person is eligible to vote(age 18 or above)
//Input: 20
//Output: Eligible to Vote


//int age;
//Console.WriteLine("please enter the age of person");
//age = int.Parse(Console.ReadLine());
//if(age >= 18)
//{
//    Console.WriteLine(" eligible to vote");
//}
//else
//{
//    Console.WriteLine("not eligible for vote");
//}


//14.Check if a person is a minor (age below 18)  
//Input: 15
//Output: Minor  


//int age;
//Console.WriteLine("please enter age ");
//age = int.Parse(Console.ReadLine());
//if(age < 18)
//{
//    Console.WriteLine("person is minor");
//}
//else
//{
//    Console.WriteLine("person is not minor");
//}


//15.Check if a number is a multiple of 7  
//Input: 21
//Output: Multiple of 7  


//int num;
//Console.WriteLine("please enter number");
//num = int.Parse(Console.ReadLine());
//if (num % 7 == 0)
//{
//    Console.WriteLine("multiple of 7");
//}
//else
//{
//    Console.WriteLine("not multiple of 7");
//}


//16.Check if a username is correct
//Input: "student"
//Output: Valid Username  


//string username;
//Console.WriteLine("please enter username");
//username = Console.ReadLine();
//if(username == "student")
//{
//    Console.WriteLine("valid username");
//}
//else
//{
//    Console.WriteLine("invalid username");
//}


//17.Check if a temperature is above 37°C
//Input: 39
//Output: High Temperature



//int temp;
//Console.WriteLine("please enter the temperature");
//temp = int.Parse(Console.ReadLine());
//if(temp >= 37)
//{
//    Console.WriteLine("temp is high temperature");
//}
//else
//{
//    Console.WriteLine("temp is low");
//}


//18.Check if a shopping cart has at least one item  
//Input: 3
//Output: Cart is not Empty  


//int item;
//Console.WriteLine("please enter number of item");
//item = int.Parse(Console.ReadLine());
//if(item >= 1)
//{
//    Console.WriteLine("cart is not empty");
//}
//else
//{
//    Console.WriteLine("cart is empty");
//}



//19.Check if a person's height is at least 150 cm  
//Input: 160
//Output: Eligible  


//int height;
//Console.WriteLine("please enter height of person");
//height = int.Parse(Console.ReadLine());
//if(height >= 150)
//{
//    Console.WriteLine("eligble");
//}
//else
//{
//    Console.WriteLine("not eligible");
//}


//20.Check if a number is a single - digit number
//Input: 7
//Output: Single - digit number


//int num;
//Console.WriteLine("please enter no. of digit");
//num = int.Parse(Console.ReadLine());
//if(num < 9)
//{
//    Console.WriteLine("number is single digit");
//}
//else
//{
//    Console.WriteLine("not single digit number");
//}


//&&  //nested if wale questions


//Q1- Nested If Assignments 


//✅ 1. Check if a person is eligible to vote. 
//Write a C# program to check if a person is eligible to vote. A person is eligible to vote if their age is 18 or above and they have a valid voter ID (hasID = true). 
//Example 1: Input → age = 20, hasID = true → Output: "Eligible to vote."
//Example 2: Input → age = 22, hasID = no → Output: "Not eligible to vote."


//int age;
//bool hasID;
//Console.WriteLine("enter the age");
//age = int.Parse(Console.ReadLine());
//Console.WriteLine("have voter id type kro true or false");
//hasID = bool.Parse(Console.ReadLine());
//if (age >= 18)
//{
//    //Console.WriteLine("eligible to vote");
//    if (age >= 18 && hasID == true)
//    {
//        Console.WriteLine("person eligible for vote");
//    }
//    if (age >= 18 && hasID == false)
//    {
//        Console.WriteLine("person not eligible for vote");
//    }
//}
//else
//{
//   Console.WriteLine("person cant vote");
//    }


//Q2.
//    ✅ 2.Verify login credentials. 
//Write a C# program to verify login credentials. The user is granted access only if the username is "admin" and the password is "1234". 
//Example 1: Input → username = "admin", password = "1234" → Output: "Access granted."
//Example 2: Input → username = "admin", password = "admin@123" → Output: "Invalid password." 



//string username, password;
//Console.WriteLine("Enter Username");
//username = Console.ReadLine();
//Console.WriteLine("Enter Password");
//password = Console.ReadLine();
//if (username == "admin" && password == "1234")
//{
//    Console.WriteLine("Access granted.");
//}
//else
//{
//    Console.WriteLine("Invalid cradients");
//}


//string username , password ;
//Console.WriteLine("enter username");
//username = Console.ReadLine();
//Console.WriteLine("please enter password");
//password = Console.ReadLine();
//if(username == "admin")
//{
//    if(password == "1234")
//    {
//        Console.WriteLine("Access Granted");
//    }
//    else
//    {
//        Console.WriteLine("wrong password");
//    }
//}
//else
//{
//    Console.WriteLine("Invalid cradients");
//}




//3.Check if a number is positive and even.
//Write a C# program to check if a number is both positive and even. 
//Example 1: Input → number = 6 → Output: "Number is positive and even."
//Example 2: Input → number = -4 → Output: "Number is not positive." 



//int num;
//Console.WriteLine("enter the number ");
//num = int.Parse(Console.ReadLine());
//if (num >= 0)
//{
//    if (num % 2 == 0)
//    {
//        Console.WriteLine("the number is positive and even");
//    }
//    else
//    {
//        Console.WriteLine("number not even");
//    }
//}
//else
//{
//    Console.WriteLine("not  positive");
//}



//4.Check if a student passed with excellence. 
//Write a C# program to check if a student has passed and scored above 90 marks. 
//Example 1: Input → passed = true, marks = 95 → Output: "Excellent result."   
//Example 2: Input → passed = true, marks = 70 → Output: "Passed, but not excellent." 


//int marks;
//bool passed;
//Console.WriteLine("enter the number of marks");
//marks = int.Parse(Console.ReadLine());
//Console.WriteLine("enter true false for student passed ");
//passed = bool.Parse(Console.ReadLine());
//if(passed == true)
//{
//    if (marks > 90)
//    {
//        Console.WriteLine("Excellent result");
//    }
//    else
//    {
//        Console.WriteLine("passed, but not excellent");
//    }
//}
//else
//{
//    Console.WriteLine("student is failed");
//}



//5.Check for government job eligibility.
//Write a C# program to check if a person is eligible for a government job. The person must be a citizen (isCitizen = true) and at least 18 years old. 
//Example 1: Input → isCitizen = true, age = 20 → Output: "Eligible for government job."
//Example 2: Input → isCitizen = false, age = 25 → Output: "Not eligible due to citizenship." 



//int age;
//bool isCitizen;
//Console.WriteLine("enter the age of person");
//age = int.Parse(Console.ReadLine());
//Console.WriteLine("enter by true or false is person have citizenship or not");
//isCitizen = bool.Parse(Console.ReadLine());
//if(isCitizen == true)
//{
//    if(age >= 18)
//    {
//        Console.WriteLine("eligible for goverment job");
//    }
//    else
//    {
//        Console.WriteLine("age is not under rules");
//    }
//}
//else
//{
//    Console.WriteLine("not eligible for citizenship");
//}




//6.Check divisibility by 3 and 5. 
//Write a C# program to check if a number is divisible by both 3 and 5. 
//Example 1: Input → number = 15 → Output: "Divisible by both 3 and 5."
//Example 2: Input → number = 9 → Output: "Not divisible by both 3 and 5." 



//int num;
//Console.WriteLine("enter the numbers");
//num = int.Parse(Console.ReadLine());
//if(num %3 == 0)
//{
//    if(num %5  == 0)
//    {
//        Console.WriteLine("divisible by both 3 and 5");
//    }
//    else
//    {
//        Console.WriteLine("not divisible by 5");
//    }
//}
//else
//{
//    Console.WriteLine("not divisible by both 3 and 5");
//}



//7.Check admin delete permissions. 
//Write a C# program to check if a user is an admin and has permission to delete records. 
//Example 1: Input → role = "admin", canDelete = true → Output: "You can delete records."
//Example 2: Input → role = "admin", canDelete = false → Output: "You are admin, but deletion is not allowed."



//string user;
//bool permission;
//Console.WriteLine("enter user is admin or not");
//user = Console.ReadLine();
//Console.WriteLine(" tell permission have to delete records by true or false ");
//permission = bool.Parse(Console.ReadLine());
//if (user == "admin")
//{
//    if(permission == true)
//    {
//        Console.WriteLine("he can delete records");
//    }   
//    else
//    {
//        Console.WriteLine("admin , but can not delete records");
//    }
//}
//else
//{
//    Console.WriteLine("you are not admin");
//}



//8.Check subscription access. 
//Write a C# program to check if a user is registered and has a paid subscription. Access is granted only if both conditions are true.  
//Example 1: Input → isRegistered = true, hasPaid = true → Output: "Access granted to premium content."
//Example 2: Input → isRegistered = true, hasPaid = false → Output: 1 "Please complete your subscription." 


//bool isregistered , hasPaid;
//Console.WriteLine("enter the user is registered by true or false");
//isregistered = bool.Parse(Console.ReadLine());
//Console.WriteLine("enter the user have paid subcription or not"); 
//hasPaid = bool.Parse(Console.ReadLine());
//if(isregistered == true)
//{
//    if(hasPaid == true)
//    {
//        Console.WriteLine("Acces granted to premium content");
//    }
//    else
//    {
//        Console.WriteLine("please complete your subsription");
//    }
//}
//else
//{
//    Console.WriteLine("please register first");
//}



//9.Find the largest of three numbers. 
//Write a C# program to find the largest number among four given numbers. 
//Example 1: Input → a = 10, b = 25, c = 15, d = 5 → Output: "Largest number is 25."
//Example 2: Input → a = 40, b = 12, c = 8, d = 18 → Output: "Largest number is 40." 



//int  a, b, c, d;
//Console.WriteLine("enter a");
//a = int.Parse(Console.ReadLine());
//Console.WriteLine("enter b");
//b = int.Parse(Console.ReadLine());
//Console.WriteLine("enter c");
//c = int.Parse(Console.ReadLine());
//Console.WriteLine("enter d");
//d = int.Parse(Console.ReadLine());
//if (a > b)
//{
//    if (a > c)
//    {
//        if (a > d)
//        {
//            Console.WriteLine($"largest number is {a}");
//        }
//        else
//        {
//            Console.WriteLine($"largest number is {d}");
//        }
//    }
//    else
//    {
//        if (c > d)
//        {
//            Console.WriteLine($"largest number is {c}");
//        }
//        else
//        {
//            Console.WriteLine($"largest number is {d}");
//        }
//    }
//}
//else
//{
//    if (b > c)
//    {
//        if (b > d)
//        {
//            Console.WriteLine($"largest number is {b}");
//        }
//        else
//        {
//            Console.WriteLine($"largest number is {d}");
//        }
//    }
//    else
//    {
//        if (c > d)
//        {
//            Console.WriteLine($"largest number is {c}");
//        }
//        else
//        {
//            Console.WriteLine($"largest number is {d}");
//        }
//    }
//}




//0.Check if a year is a leap year and divisible by 400. 
//Write a C# program to check if a year is a leap year and also divisible by 400. 
//Example 1: Input → year = 2000 → Output: "Leap year and divisible by 400."
//Example 2: Input → year = 2020 → Output: "Leap year but not divisible by 400." 


//int year;
//Console.WriteLine("enter a leap year");
//year = int.Parse(Console.ReadLine());
//if(year %4 == 0)
//{
//    if(year %400 == 0)
//    {
//        Console.WriteLine("leap year and divisible by 400");
//    }
//    else
//    {
//        Console.WriteLine("leap year but not divisible by 400");
//    }
//}
//else
//{
//    Console.WriteLine("not a leap year ");
//}



//11.Check if a person can apply for a driver's license. 
//A person can apply if they are 18 or older and have passed the learner’s test. 
//Example 1: Input → age = 19, passedTest = true → Output: "You can apply for a license."
//Example 2: Input → age = 17, passedTest = true → Output: "You are not old enough." 



//int age;
//bool passedtest;
//Console.WriteLine("enter the age of person");
//age = int.Parse(Console.ReadLine());
//Console.WriteLine("is person passed the learner test");
//passedtest = bool.Parse(Console.ReadLine());
//if(age >= 18)
//{
//    if(passedtest == true)
//    {
//        Console.WriteLine("u can apply for license");
//    }
//    else
//    {
//        Console.WriteLine("no capability to get lisence");
//    }
//}
//else
//{
//    Console.WriteLine("u are not old enough");
//}



//12.Check if a triangle is equilateral.
//Write a program that checks if all three sides of a triangle are equal. 
//Example 1: Input → a = 5, b = 5, c = 5 → Output: "Equilateral triangle."
//Example 2: Input → a = 5, b = 5, c = 6 → Output: "Not an equilateral triangle." 


//int a, b, c;
//Console.WriteLine("enter a");
//a = int.Parse(Console.ReadLine());
//Console.WriteLine("enter b");
//b = int.Parse(Console.ReadLine());
//Console.WriteLine("enter c");
//c = int.Parse(Console.ReadLine());
//if(a == b)
//{
//    if(b  == c)
//    {
//        Console.WriteLine("equilateral triangle");
//    }
//    else
//    {
//        Console.WriteLine("not equilateral triangle");
//    }
//}
//else
//{
//    Console.WriteLine("not equilateral triangle");
//}



//13.Check if a person qualifies for a scholarship. 
//A person qualifies if their percentage is 85 or more and they come from a rural area.
//Example 1: Input → percentage = 90, isRural = true → Output: "Scholarship granted." 
//Example 2: Input → percentage = 90, isRural = false → Output: "No scholarship due to location.



//int percentage;
//bool isRural;
//Console.WriteLine("enter the percentage of person");
//percentage = int.Parse(Console.ReadLine());
//Console.WriteLine("person come for rural area or not");
//isRural = bool.Parse(Console.ReadLine());
//if(percentage >= 85)
//{
//    if(isRural == true)
//    {
//        Console.WriteLine("Schoolership Granted");
//    }
//    else
//    {
//        Console.WriteLine("no scholership due to location");
//    }
//}
//else
//{
//    Console.WriteLine("percentage is not enough");
//}





//14.Check if a number is a three - digit even number. 
//Write a program that checks if a number is three digits and even. 
//Example 1: Input → num = 128 → Output: "Three-digit even number."
//Example 2: Input → num = 12 → Output: "not three-digit and not even."
//Example 3: Input à num = 1237 → Output: "Not Three-digit and not even."




//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if(num >= 100 && num <= 999)
//{
//    if(num %2  == 0)
//    {
//        Console.WriteLine("three digit even number ");
//    }
//    else
//    {
//        Console.WriteLine("three digit but not even");
//    }
//}
//else
//{
//    Console.WriteLine("not three digit and not even");
//}


//Part A — Simple if-else (10 problems)

//Q 1 --  Elevator Overload — Read the number of people and total weight (kg). If weight > 680, print "Overload! Please step out.", otherwise "Doors closing."


//int num;
//float weight;
//Console.WriteLine("enter the number of people");
//num = int.Parse(Console.ReadLine());
//Console.WriteLine("enter the weight of people");
//weight = float.Parse(Console.ReadLine());
//if (weight > 680)
//{
//    Console.WriteLine("Overload! Please step out.");
//}
//else
//{
//    Console.WriteLine("Doors closing");
//}


//Q 2 -- Parking Fee — Read minutes parked. First 30 minutes are free; anything beyond that costs a flat ₹50. Print the amount to pay.


//Q  3 -- Battery Warning — Read battery percentage. If it's below 20, print "Enable power saving mode", else print "Battery OK".

//int batterypercentage;
//Console.WriteLine("enter the battery percentage");
//batterypercentage = int.Parse(Console.ReadLine());
//if(batterypercentage < 20)
//{
//    Console.WriteLine("enable power saving mode");
//}
//else
//{
//    Console.WriteLine("battery OK");
//}


//Q 4 -- Typing Speed — Read words typed and minutes taken. If speed (words/minutes) is 40 or more, print "Fast typist", else "Keep practicing".

//int typingspeed;
//Console.WriteLine("please enter the typing speed");
//typingspeed = int.Parse(Console.ReadLine());
//if (typingspeed >= 40)
//{
//    Console.WriteLine("Fast typist");
//}
//else
//{
//    Console.WriteLine("keep practicing");
//}


//Q 5 -- Pizza Delivery Zone — Read the delivery distance in km. Delivery is free within 5 km; beyond that, the charge is ₹10 per extra km. Print the delivery charge.


//int distance;
//Console.WriteLine("enter the distances in km");
//distance = int.Parse(Console.ReadLine());

//Q 6 -- Password Space Check — Read a password string. If it contains a space character, print "Invalid: spaces not allowed", else "Password accepted". (Hint: password.Contains(' '))


//string password;
//Console.WriteLine("enter a password");
//password = Console.ReadLine();
//if (password.Contains(' '))
//{
//    Console.WriteLine("Invalid space not allowed");
//}
//else
//{
//    Console.WriteLine("password accepted");
//}


//Q 7 -- Water Tank Alert — Read tank capacity and current water level in litres. If the level is below 10% of capacity, print "Pump ON", else "Pump OFF"


//double capacity;
//Console.WriteLine("enter walter level in litres");
//capacity = double.Parse(Console.ReadLine());
//if(capacity < 10 %)
//{
//    Console.WriteLine("Pump On");
//}
//else
//{
//    Console.WriteLine("Pump off")
//}


//Q 8 -- Screen Time — Read today's screen time in minutes. If it exceeds 360, print "Take a break!" along with how many minutes over the limit, else print "Healthy usage".


//int minutes;
//Console.WriteLine("enter a screen in  minutes");
//minutes = int.Parse(Console.ReadLine());
//if(minutes > 360)
//{
//    Console.WriteLine("take a break");
//}
//else
//{
//    Console.WriteLine("Healthy usage");
//}



//Q 9 -- Train Waiting List — Read a waiting-list number. If it is 10 or less, print "High chance of confirmation", else "Consider another train".


//int waitlistnumber;
//Console.WriteLine("enter a waitslistnumber");
//waitlistnumber = int.Parse(Console.ReadLine());
//if(waitlistnumber <= 10)
//{
//    Console.WriteLine("high chance of confirmation");
//}
//else
//{
//    Console.WriteLine("consider another train");
//}


//Q 10 -- Refund Window — Read the number of days since purchase. Refund is allowed only within 7 days. Print "Refund approved" or "Refund window closed".


//int numdays;
//Console.WriteLine("enter the number of days");
//numdays = int.Parse(Console.ReadLine());
//if (numdays <= 7)
//{
//    Console.WriteLine("refund approved");
//}
//else
//{
//    Console.WriteLine("refund window closed");
//}



//Set 1

//1. Number Sign
//Take a number from the user. Print "Positive" if it is greater than zero, "Negative" if it is less than zero, and "Zero" if it is zero.



//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if(num > 0)
//{
//    Console.WriteLine("positive number");
//}else if(num < 0)
//{

//    Console.WriteLine("negative number");
//}
//else
//{
//    Console.WriteLine("number is zero");
//}



//2.Pass or Fail
//Take marks (0 to 100). If marks are 40 or more, print "Pass".If marks are between 33 and 39, print "Just Pass".Below 33, print "Fail".


//int marks;
//Console.WriteLine("enter a marks");
//marks = int.Parse(Console.ReadLine());
//if(marks >= 40)
//{
//    Console.WriteLine("pass");
//}else if(marks >33 && marks < 39)
//{
//    Console.WriteLine("just pass");
//}
//else
//{
//    Console.WriteLine("fail");
//}


//3.Age Group
//Take the age of a person. Print "Child" for below 13, "Teenager" for 13 to 19, "Adult" for 20 to 59, and "Senior" for 60 and above.


//int age;
//Console.WriteLine("enter age of person");
//age = int.Parse(Console.ReadLine());
//if (age < 13)
//{
//    Console.WriteLine("child");
//}
//else if (age > 13 && age < 19)
//{
//    Console.WriteLine("teenager");
//}
//else if (age > 20 && age < 59)
//{
//    Console.WriteLine("Adult");
//}
//else
//{
//    Console.WriteLine("senior");
//}



//4.Day Name
//Take a number from 1 to 7. Print the day name (1 = Monday, 2 = Tuesday ... 7 = Sunday). For any other number, print "Invalid".


//int dayname;
//Console.WriteLine("enter a dayname");
//dayname = int.Parse(Console.ReadLine());
//if(dayname == 1)
//{
//    Console.WriteLine("monday");
//}else if (dayname == 2)
//{
//    Console.WriteLine("tuesday");
//}else if(dayname == 3)
//{
//    Console.WriteLine("wednesday");
//}else if(dayname == 4)
//{
//    Console.WriteLine("thrusday");
//}else if (dayname == 5)
//{
//    Console.WriteLine("friday");
//}else if (dayname == 6)
//{
//    Console.WriteLine("saturday");
//}else if(dayname == 7)
//{
//    Console.WriteLine("Sunday");
//}
//else
//{
//    Console.WriteLine("invalid");
//}



//5.Vowel or Consonant
//Take one letter from the user. If it is a, e, i, o, or u, print "Vowel".Otherwise print "Consonant".


//char letter;
//Console.WriteLine("enter a letter ");
//letter = char.Parse(Console.ReadLine());
//if(letter == 'a' && letter == 'e' && letter == 'i' && letter == 'o' && letter == 'u')
//{
//    Console.WriteLine("vowel");
//}
//else
//{
//    Console.WriteLine("consonant");
//}



//6.Biggest of Three
//Take three numbers. Find and print the biggest one using ladder if.


//int num1,num2,num3;
//Console.WriteLine("enter num1");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter num2");
//num2 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter num3");
//num3 = int.Parse(Console.ReadLine());
//if (num1 > num2 && num1 > num3)
//{
//    Console.WriteLine("num1 is greater");
//}
//else if (num2 > num1 && num2 > num3)
//{
//    Console.WriteLine("num2 is greater");
//}
//else
//{
//    Console.WriteLine("num3 is greater");
//}




//7.Temperature Report
//Take temperature in Celsius. Print "Cold" for below 15, "Pleasant" for 15 to 25, "Warm" for 26 to 35, and "Hot" for above 35.




//int temp;
//Console.WriteLine("enter a temperature");
//temp = int.Parse(Console.ReadLine());
//if(temp < 15)
//{
//    Console.WriteLine("cold temperature");
//}else if(temp > 15 && temp < 25)
//{
//    Console.WriteLine("pleasent");
//}else if(temp > 26 && temp < 35)
//{
//    Console.WriteLine("warm temperature");
//}
//else
//{
//    Console.WriteLine("Hot temperature");
//}



//8.Sign and Even or Odd
//Take a number. First check if it is zero, positive, or negative. If it is not zero, also print whether it is even or odd.



//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if (num > 0)
//{
//    if (num % 2 == 0)
//    {
//        Console.WriteLine("num is positive and even");
//    }
//    else
//    {
//        Console.WriteLine("num is odd");
//    }
//}
//else if (num < 0)
//{
//    Console.WriteLine("num is negative");
//    if (num % 2 == 0)
//    {
//        Console.WriteLine("even number");
//    }
//    else
//    {
//        Console.WriteLine("num is odd");
//    }
//}
//else
//{
//    Console.WriteLine("num is zero");
//}


//SET 2

//1.Grade from Five Subjects -- Take the marks of 5 subjects. Find the average. Then print the grade
//: A(90 and above), B(80 to 89), C(70 to 79), D(60 to 69), and F(below 60). If any mark is below 0 or above 100, print "Invalid Input".


//int subj1, subj2, subj3, subj4, subj5, sum,average;
//Console.WriteLine("enter subject1 marks");
//subj1= int.Parse(Console.ReadLine());
//Console.WriteLine("enter subject2 marks");
//subj2 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter a subject3 marks");
//subj3= int.Parse(Console.ReadLine());
//Console.WriteLine("enter a subjct4 marks");
//subj4 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter a subject5 marks");
//subj5 = int.Parse(Console.ReadLine());

//sum = subj1 + subj2 + subj3 + subj4 + subj5;
//Console.WriteLine($"sum of 5 subject is {sum}");
//average = sum / 5;
//Console.WriteLine($"average is {average}");
//if(average > 90)
//{
//    Console.WriteLine("grade A");
//}else if(average < 80 && average < 89)
//{
//    Console.WriteLine("grade B");
//}else if(average >70 && average < 79)
//{
//    Console.WriteLine("grade c");
//}
//else if(average >60 && average < 69)
//{
//    Console.WriteLine("grade d");
//}else if(average < 60)
//{
//    Console.WriteLine("grade F");
//}
//else if(average <0 && average > 100)
//{
//    Console.WriteLine("Invalid output");
//}
//else
//{
//    Console.WriteLine("invalid output");
//}


//2.Electricity Bill
//Take the number of units used
//
//. The first 100 units cost 5 rupees each, the next 100 units cost 7 rupees each, and units above 200 cost 10 rupees each. Calculate and print the total bill.

//int num,result;
//Console.WriteLine("enter the number of units");
//num = int.Parse(Console.ReadLine());


//3.Income Tax
//Take yearly income. Tax rules: up to 2,50,000 no tax; 2,50,001 to 5,00,000 is 5%; 5,00,001 to 10,00,000 is 20%; above 10,00,000 is 30%. Calculate the tax slab by slab and print the total tax.

//int tax,result;
//Console.WriteLine("enter a income tax");
//tax = int.Parse(Console.ReadLine());
//if (tax <= 250000)
//{
//    Console.WriteLine("No tax");
//}


//4.Triangle Type
//Take the three sides of a triangle. First check if a triangle is possible (the sum of any two sides must be greater than the third side). If possible, print "Equilateral" (all sides equal), "Isosceles" (two sides equal), or "Scalene" (all sides different). If not possible, print "Not a Triangle".


//int side1, side2, side3;
//Console.WriteLine("enter side1 of triangle");
//side1 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter side2 of triangle ");
//side2 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter side3 of traingle");
//side3 = int.Parse(Console.ReadLine());
//if (side1 + side2 > side3 && side1 + side3 > side2 && side2 + side3 > side1)
//{
//    if (side1 == side2 && side2 == side3)
//    {
//        Console.WriteLine("equilateral triangle");
//    }
//    else if (side1 == side2 || side2 == side3 || side3 == side1)
//    {
//        Console.WriteLine("Isoscles triangle");
//    }
//    else
//    {
//        Console.WriteLine("scalene triangle");
//    }
//}
//else
//{
//    Console.WriteLine("No triangle");
//}



//5.Login Check with Attempts
//Take a username and password. If both are correct, print "Welcome".If the username is correct but the password is wrong, print "Wrong Password".If the username is wrong, print "User Not Found".Allow only 3 tries, and after 3 wrong tries print "Account Locked".

//string user, password;
//Console.WriteLine("enter username ");
//user = Console.ReadLine();
//Console.WriteLine("enter password");
//password = Console.ReadLine();
//if (user == "sahil" && password == "123")
//{
//    Console.WriteLine("welcome");
//}else if(user == "sahil" && password == "333")
//{
//    Console.WriteLine("wrong password");
//}else if(user == "sumit" && password == "123")
//{
//    Console.WriteLine("user not found");
//}   






//6.Calculator Menu
//Show a menu: 1 Add, 2 Subtract, 3 Multiply, 4 Divide. Take the user's choice and two numbers. Use ladder if to do the correct operation. For divide, also check that the second number is not zero, else print "Cannot divide by zero".


//int choice, num1, num2, result;

//Console.WriteLine("Add");
//Console.WriteLine("Subtract");
//Console.WriteLine("Multiply");
//Console.WriteLine("Divide");
//Console.Write("Enter choice: ");
//choice = int.Parse(Console.ReadLine());
//Console.Write("Enter first number: ");
//num1 = int.Parse(Console.ReadLine());
//Console.Write("Enter second number: ");
//num2 = int.Parse(Console.ReadLine());
//if (choice == 1)
//{
//    result = num1 + num2;
//    Console.WriteLine($"Answer is {result}");
//}
//else if (choice == 2)
//{
//    result = num1 - num2;
//    Console.WriteLine($"Answer is {result}");
//}
//else if (choice == 3)
//{
//    result = num1 * num2;
//    Console.WriteLine($"Answer is {result}";
//}
//else if (choice == 4)
//{
//    if (num2 == 0)
//    {
//        Console.WriteLine("Cannot divide by zero");
//    }
//    else
//    {
//        result = num1 / num2;
//        Console.WriteLine($"Answer is {result}");
//    }
//}
//else
//{
//    Console.WriteLine("Invalid choice");
//}



//7.Water Bill by Slab
//Take water units used. First 10 units are free, 11 to 30 units cost 2 rupees each, 31 to 60 units cost 4 rupees each, and above 60 units cost 6 rupees each. Also add a fixed line charge of 50 rupees. Print the total bill.


//int units, result;
//Console.WriteLine("enter units of waterbill");
//units = int.Parse(Console.ReadLine());
//if (units <= 10)
//{
//    Console.WriteLine("units are free");
//}
//else if (units <= 30)
//{
//    result = ((units-10) * 2) + 50;
//    Console.WriteLine($"units is {result}");
//}
//else if (units <= 60)
//{
//    result = ((units-10) * 4) + 50;
//    Console.WriteLine($"units is {result}");
//}
//else
//{
//    result = ((units-10) * 6) + 50;
//    Console.WriteLine($"units is {result}");
//}







//operator and (&&) / or (||)  type questions


//1.
//Write a program to check if a number lies between 10 and 20. 
//Example: Input → 15 → Output: "Number is between 10 and 20"


//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if (num >= 10 && num <= 20)
//{
//    Console.WriteLine("number is lies between 10 and 20 ");
//}
//else
//{
//    Console.WriteLine("number not lies b/w 10 and 20 ");
//}



//2.Write a program to take two numbers and print "Valid" only if both are even. 
//Example: Input → 4 and 6 → Output: "Valid" 

//int num1, num2;
//Console.WriteLine("enter number 1 ");
//num1 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter number 2");
//num2 = int.Parse(Console.ReadLine());
//if(num1 %2 == 0 &&  num2 %2 == 0)
//{
//    Console.WriteLine("valid ");
//}
//else
//{
//    Console.WriteLine("not valid");
//}


//3 .Write a program to check if a character is a vowel (a, e, i, o, u). 
//Example: Input → 'i' → Output: "Vowel" 

//char ch;
//Console.WriteLine("enter a character");
//ch = char.Parse(Console.ReadLine());
//if(ch == 'a' ||  ch =='e' || ch =='i' || ch =='o' || ch =='u')
//{
//    Console.WriteLine("vowel");
//}
//else
//{
//    Console.WriteLine("consonant");
//}



//4.Write a program to check if the age is more than 18 and less than 60. 
//Example: Input → 25 → Output: "Eligible" 


//int age;
//Console.WriteLine("enter the age");
//age = int.Parse(Console.ReadLine());
//if (age > 18 && age < 60)
//{
//    Console.WriteLine("Eligible");
//}
//else
//{
//    Console.WriteLine("not eligible");
//}



//Write a program that takes three subject marks and prints "Pass" only if all are above 33. 
//Example: Input → 45, 67, 89 → Output: "Pass" 


//int subj1, subj2, subj3;
//Console.WriteLine("enter subject1 marks");
//subj1 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter subject2 markss");
//subj2 = int.Parse(Console.ReadLine());
//Console.WriteLine("enter subj3 marks");
//subj3 = int.Parse(Console.ReadLine());
//if( subj1 >= 33 && subj2 >=33 && subj3 >= 33)
//{
//    Console.WriteLine("pass");
//}
//else
//{
//    Console.WriteLine("fail");
//}



//Write a program to check if a number is either divisible by 3 or divisible by 5. 
//Example: Input → 15 → Output: "Divisible"
//


//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if(num %3 == 0 && num%5 == 0)
//{
//    Console.WriteLine("Divisible");
//}
//else
//{
//    Console.WriteLine("not divisible");
//}


//Write a program to check if a number is less than 0 or greater than 100. 
//Example: Input → -5 → Output: "Number is out of range" 


//int num;
//Console.WriteLine("enter a number");
//num = int.Parse(Console.ReadLine());
//if(num < 0 || num > 100)
//{
//    Console.WriteLine("number iss out of range");
//}
//else
//{
//    Console.WriteLine("number is in range");
//}



//Write a program to check if a person is allowed entry only if their age is between 21 and 60. 
//Example: Input → 30 → Output: "Entry allowed" 

//int age;
//Console.WriteLine("enter the age of person");
//age = int.Parse(Console.ReadLine());
//if(age >= 21 && age <= 60)
//{
//    Console.WriteLine("Entry allowed");
//}
//else
//{
//    Console.WriteLine("no entry");
//}



//Write a program to check if a person is eligible for a senior citizen scheme (age should be 60 or income less than 2 lakhs). 
//Example: Input → Age 65, Income 5 lakhs → Output: "Eligible" 


//int age, income;
//Console.WriteLine("enter the age of person");
//age = int.Parse(Console.ReadLine());
//Console.WriteLine("enter the income of perosn");
//income = int.Parse(Console.ReadLine());
//if(age >= 60 || income < 200000)
//{
//    Console.WriteLine("Eligible for senior citizen");
//}
//else
//{
//    Console.WriteLine("not eligible");
//}



//Write a program to accept marks in English and Math and print "Scholarship Granted" if both are above 90. 
//Example: Input → English 92, Math 95 → Output: "Scholarship Granted" 



//int engMarks, mathMarks;
//Console.WriteLine("enter english marks");
//engMarks = int.Parse(Console.ReadLine());
//Console.WriteLine("enter math marks");
//mathMarks = int.Parse(Console.ReadLine());
//if(engMarks > 90 && mathMarks > 90)
//{
//    Console.WriteLine("scholarship granted");
//}
//else
//{
//    Console.WriteLine("no scholarship");
//}


