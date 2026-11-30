namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu meetod välja");

            //tee meetod SayHello ja SayGoodbye
            //mõlema meetodi sees on teskt, mis ütleb vastaval
            //Hello ja Goodbye
            //peale seda tuleb meetodi välja kutsuda
            SayHello();
            SayGoodbye();
        }
        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye");
        }
    }
}
