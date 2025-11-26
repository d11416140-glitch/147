namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            hanoi(1, from: 'A', to: 'C', aux: 'B');
            hanoi(2, from: 'A', to: 'B', aux: 'C');
            hanoi(1, from: 'C', to: 'B', aux: 'A');
            hanoi(3, from: 'A', to: 'C', aux: 'B');
            hanoi(1, from: 'B', to: 'A', aux: 'C');
            hanoi(2, from: 'B', to: 'C', aux: 'A');
            hanoi(1, from: 'A', to: 'C', aux: 'B');

            void hanoi(int n , char from,char to ,char aux)
            {
                Console.WriteLine($"移動圓盤{n}從{from}到{to}");


            }
        }
    }
}
