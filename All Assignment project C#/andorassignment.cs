using System;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;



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

