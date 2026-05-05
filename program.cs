

namespace ConsoleApptask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("p-print");
            Console.WriteLine("A-add");
            Console.WriteLine("M-mean");
            Console.WriteLine("S-smallnumber");
            Console.WriteLine("L-large-number");
            Console.WriteLine("F-findnumber");
            Console.WriteLine("Q-quite");


            int tist = 0;

            int[] numb = new int[100];

            while (true)
            {


                Console.WriteLine("Enter");

                string choic = Console.ReadLine();

                if (choic == "p")
                {
                    if (tist == 0)
                    {
                        Console.WriteLine("[]-list empty");
                    }
                    else
                    {
                        Console.WriteLine("[ ");
                        for (int i = 0; i < tist; i++) Console.WriteLine(numb[i] + " ");
                        Console.WriteLine("]");
                    }

                }

                if (choic == "A")
                {
                    Console.WriteLine("enter to add: ");
                    int ad = Convert.ToInt32(Console.ReadLine().ToLower());
                    numb[tist] = ad;
                    tist = tist + 1;
                    Console.WriteLine(ad + " add");
                }

                if (choic == "M")
                {
                    if (tist == 0)
                    {
                        Console.WriteLine("invald number");
                    }
                    else
                    {
                        int sum = 0;
                        for (int i = 0; i < tist; i++) sum = sum + numb[i];
                        Console.WriteLine("number is" + sum / tist);
                    }
                }

                if (choic == "S")
                {
                    if (tist == 0)
                    {
                        Console.WriteLine("invald number");
                    }
                    else
                    {
                        int min = numb[0];
                        for (int i = 0; i < tist; i++)
                            if (numb[i] < min) min = numb[i];
                        Console.WriteLine("the large number" + min);
                    }
                }

                if (choic == "L")
                {
                    if (tist == 0) Console.WriteLine("invald number");

                    else
                    {
                        int max = numb[0];
                        for (int i = 0; i < tist; i++)
                            if (numb[i] > max) max = numb[i];
                        Console.WriteLine("the small number" + max);
                    }
                }

                if (choic == "F")
                {

                    Console.WriteLine("the find number: ");
                    int nu = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < tist; i++)
                    {
                        if (numb[i] == nu)
                        {
                            Console.WriteLine(nu);

                        }
                        else if (numb[i] != nu)
                        {
                            Console.WriteLine(" not found ");
                        }
                    }
                }




                    if (choic == "Q")
                    {



                        Console.WriteLine("goodbaye");
                        break;

                    }




                    if (choic != "P" && choic != "A" && choic != "M" && choic != "S" && choic != "L")
                        Console.WriteLine(" try again");

                }



            }


        }

    } 


