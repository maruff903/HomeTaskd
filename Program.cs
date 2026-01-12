//Task 1


// int EvenCount(int n)
// {
//     int cnt = 0;
//     for (; n > 0; n /= 10)
//     {
//         int d = n % 10;
//         if (d != 0 && d % 2 == 0)
//             cnt++;
//     }
//     return cnt;
// }

// int OddCount(int n)
// {
//     int cnt = 0;
//    
//     for (; n > 0; n /= 10)
//     {
//         int d = n % 10;
//         if (d % 2 != 0)
//             cnt++;
//     }
//     return cnt;
// }

// int ZeroCount(int n)
// {
//     int cnt = 0;
//     
//     if (n == 0) return 1;

//     for (; n > 0; n /= 10)
//     {
//         if (n % 10 == 0)
//             cnt++;
//     }
//     return cnt;
// }

// int DigitCount(int n)
// {
//    
//     if (n == 0) return 1;
//     int cnt = 0;
//     for (; n > 0; n /= 10)
//         cnt++;
//     return cnt;
// }

// int MinDigit(int n)
// {
//    
//     int min = 9;
//     for (; n > 0; n /= 10)
//     {
//         int d = n % 10;
//         if (d < min) min = d;
//     }
//     return min;
// }

// int MaxDigit(int n)
// {
//     
//     int max = 0;
//     for (; n > 0; n /= 10)
//     {
//         int d = n % 10;
//         if (d > max) max = d;
//     }
//     return max;
// }

// int SumDigit(int n)
// {
//     int sum = 0;
//    
//     for (; n > 0; n /= 10)
//         sum += n % 10;

//     return sum;
// }


// int n = int.Parse(Console.ReadLine());

// Console.WriteLine("Even : " + EvenCount(n));
// Console.WriteLine("Odd : " + OddCount(n));
// Console.WriteLine("Zeros : " + ZeroCount(n));
// Console.WriteLine("Digits : " + DigitCount(n));
// Console.WriteLine("Min : " + MinDigit(n));
// Console.WriteLine("Max : " + MaxDigit(n));
// Console.WriteLine("Sum of Digits: " + SumDigit(n));



//Task2

// char Grade(int n)
// {
//     if(n >= 90 && n <= 100)
//     {
//         return 'A';
//     }
//     else if(n < 90 && n >= 80)
//     {
//         return 'B';
//     }
//     else if(n < 80 && n >= 70)
//     {
//         return 'C';
//     }
//     else if(n < 70 && n >= 60)
//     {
//         return 'C';
//     }
//     else
//     {
//         return 'F';
//     }
// }

// int n = int.Parse(Console.ReadLine());
// Console.Write(Grade(n));


// Task 3


// int n = int.Parse(Console.ReadLine());

// int pos = 0;
// int neg = 0;
// int zer = 0;
// int even = 0;
// int odd = 0;
// int sum = 0;

// int max = int.MinValue;
// int min = int.MaxValue;

// for (int i = 0; i < n; i++)
// {
//     int x = int.Parse(Console.ReadLine());

//     if (x > 0) pos++;
//     else if (x < 0) neg++;
//     else zer++;


//     if (x % 2 == 0) even++;
//     else odd++;


//     if (x > max) max = x;
//     if (x < min) min = x;


//     sum += x;
// }

// Console.WriteLine("Negative = " + neg);
// Console.WriteLine("Positive = " + pos);
// Console.WriteLine("Zeros = " + zer);
// Console.WriteLine("Even = " + even);
// Console.WriteLine("Odd = " + odd);
// Console.WriteLine("Max = " + max);
// Console.WriteLine("Min = " + min);
// Console.WriteLine("Sum of Digits = " + sum);



//Task4


// int n = int.Parse(Console.ReadLine());

// string[] parts = Console.ReadLine().Split();
// int[] arr = new int[n];

// for (int i = 0; i < n; i++)
//     arr[i] = int.Parse(parts[i]);

// for (int i = 0; i < n; i += 2) 
//     Console.Write(arr[i] + " ");



// Task 5

// int n = int.Parse(Console.ReadLine());
// int[]arr = new int[n];
// int cnt = 0;

// for (int i = 1; i < n; i++)
// {
//     if (arr[i] > arr[i - 1])
//         cnt++;
// }

// Console.WriteLine(cnt);


//Task 6
// int n = int.Parse(Console.ReadLine());
// int[] arr = new int[n];


// for (int i = 0; i < n; i++)
// {
//     arr[i] = int.Parse(Console.ReadLine());
// }


// for (int i = 0; i < n; i++)
// {
//     int cnt = 0;
//     for (int j = 0; j < n; j++)
//     {
//         if (arr[i] == arr[j])
//             cnt++;
//     }

//     if (cnt > 1)
//         Console.Write(arr[i] + " ");
// }

//Task 7


// int x = int.Parse(Console.ReadLine());
// int y = int.Parse(Console.ReadLine());

// for (int i = x; i <= y; i++) 
// {
    
//     for (int j = 1; j <= 10; j++) 
//     {
//         Console.WriteLine($"{i}x{j}= {i * j}");
//     }
// }

// Task 8

// int Sum(int a, int b)
// {
//     return a + b;
// }
// int Sub(int a, int b)
// {
//     return a - b;

// }
// int Mul(int a, int b)
// {
//     return a * b;

// }
// int Div(int a, int b)
// {
//     return a / b;
// }


// Console.Write("The first number is: ");
// int a = int.Parse( Console.ReadLine());

// Console.Write("The operation is: ");
// char c = Convert.ToChar(Console.ReadLine());

// Console.Write("The first number is: ");
// int b = int.Parse(Console.ReadLine());

// if(c == '+')
// {
//     Console.Write($"{a} + {b} = {Sum(a,b)}");
// }

// else if(c == '-')
// {
//      Console.Write($"{a} - {b} = {Sub(a,b)}");
// }
// else if(c == '*')
// {
//      Console.Write($"{a} * {b} = {Mul(a,b)}");
// }
// else if(c == '/')
// {
//      Console.Write($"{a} / {b} = {Div(a,b)}");
// }


// Task 9

// double Pow(int a ,int b)
// {
//     if (b == 0)
//     {
//         return 1;
//     }
//     return a*Pow(a,b-1);

// }
// Console.Write("Input the base value : ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.Write("Input the exponent : ");
// int b = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"The value of {a} to the power of {b} is : {Pow(a,b)}" );


