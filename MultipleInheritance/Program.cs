// What is the multiple inheritance
// In multiple inheritance class can be inherited from more than one parent class.
// In C# a class can't be inherited by mutilple calss but it can be inherited from mutiple interface.
using System;
namespace MultpleInheritanceDemo
{
    interface IFlyable
    {
        void Fly();
    }
    public interface IRunnable
    {
        void Run();
    }

    class World : IFlyable, IRunnable
    {
        public void Fly()
        {
            Console.WriteLine("World can Fly");
        }

        public void Run()
        {
            Console.WriteLine("World can Run");
        }

    }

    class Program
    {
        static void Main()
        {
            World objWorld = new World();

            objWorld.Fly();
            objWorld.Run();

        }
    }
}