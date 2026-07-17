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



int engMarks, mathMarks;
Console.WriteLine("enter english marks");
engMarks = int.Parse(Console.ReadLine());
Console.WriteLine("enter math marks");
mathMarks = int.Parse(Console.ReadLine());
if (engMarks > 90 && mathMarks > 90)
{
    Console.WriteLine("scholarship granted");
}
else
{
    Console.WriteLine("no scholarship");
}

