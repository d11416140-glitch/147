namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(factorial(5));

            static int factorial(int n ) 
            {
                if (n == 1)
                {
                    return 1;
                }
                else 
                {
                    return n*factorial(n-1);
                           //n*(n-1)!        
                }
            }
            























            
            
            
            
            
            /*
            Console.WriteLine("倒數!");
            countdown(5);

            static void countdown(int n) 
            {
                if (n == 0)
                { 
                    Console.WriteLine("火箭升空");
                }
                else
                {
                    Console.WriteLine(n);
                    countdown(n - 1);
                }                    
            }
          */
            
            /*
            int num = 10;
            changevalue(ref  num);
            Console.WriteLine($"函數外{num}");

            static void changevalue(ref int x)
            {
                x = 100;
                Console.WriteLine($"函數外{x}");
            }*/

            /*
            h('a','b','c');
            h(one :'1', two : '2', three : '3');

            void h (char one,char two , char three) 
            {
                Console.WriteLine($"{one}{two}{three}");
            }
            */


            
        }
    }
}
