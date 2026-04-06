                // homework


// int a = Convert.ToInt32(Console.ReadLine());

// double result;

// if (a < 100)
// {
//     result = a + a * 0.05;
// }
// else if (a <= 200)
// {
//     result = a + a * 0.07;
// }
// else
// {
//     result = a + a * 0.10;
// }

// Console.WriteLine(result);


                    // 2

//    int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int product = 1;

// for (int i = 0; i < n; i++)
// {
//     product *= a[i];
//     if (i == 0 && a[i] < 0)
//         Console.Write("(" + a[i] + ")");
//     else if (a[i] < 0)
//         Console.Write("*(" + a[i] + ")");
//     else if (i == 0)
//         Console.Write(a[i]);
//     else
//         Console.Write("*" + a[i]);
// }

// Console.WriteLine(" = " + product);


                        // 3

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int max = a[0];
// int index = 0;

// for (int i = 1; i < n; i++)
// {
//     if (a[i] > max)
//     {
//         max = a[i];
//         index = i;
//     }
// }

// Console.WriteLine(index);




                //    4


// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     int count = 0;

//     for (int j = 0; j < n; j++)
//     {
//         if (a[i] == a[j])
//         {
//             count++;
//         }
//     }

//     if (count == 1)
//     {
//         Console.Write(a[i] + " ");
//     }
// }

                //    5

    
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int min = a[0];
// int index = 0;

// for (int i = 1; i < n; i++)
// {
//     if (a[i] < min)
//     {
//         min = a[i];
//         index = i;
//     }
// }

// Console.WriteLine(index);



                //   6
            
    
// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int count = 0;

// for (int i = 1; i < n - 1; i++)
// {
//     if (a[i] > a[i - 1] && a[i] > a[i + 1])
//     {
//         count++;
//     }
// }

// Console.WriteLine(count);


            //    7


// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int x = 0, y = 0;
// bool found = false;

// for (int i = 0; i < n - 1; i++)
// {
//     if ((a[i] > 0 && a[i + 1] > 0) || (a[i] < 0 && a[i + 1] < 0))
//     {
//         x = a[i];
//         y = a[i + 1];
//         found = true;
//     }
// }

// if (found)
// {
//     Console.WriteLine(x + " " + y);
// }



                //    8


// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (a[i] % 2 != 0)
//     {
//         Console.Write(i + " ");
//     }
// }



                //  9


// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// int l = Convert.ToInt32(Console.ReadLine());
// int r = Convert.ToInt32(Console.ReadLine());

// for (int i = l; i <= r; i++)
// {
//     if (a[i] % 2 != 0)
//     {
//         Console.Write(a[i] + " ");
//     }
// }


                        //  10


// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for (int i = 0; i < n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < n; i++)
// {
//     if (a[i] % 2 != 0)
//     {
//         Console.Write(a[i] * a[i] + " ");
//     }
// }