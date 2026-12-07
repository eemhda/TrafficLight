namespace TrafficLight
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TrafficLight a = "Red";
            //TrafficLight b = TrafficLight.Blue;
            //TrafficLight c = Red;

            Console.WriteLine();

            TrafficLight current = TrafficLight.Red;

            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine(current);
                Thread.Sleep(3000);
                current = GetNext(current);
            }
        }

        static TrafficLight GetNext(TrafficLight tLight)
        { 
            switch (tLight)
            {
                case TrafficLight.Red:
                    return TrafficLight.Green;
                case TrafficLight.Green:
                    return TrafficLight.Yellow;
                default:
                    return TrafficLight.Red;
            }
        }
    }
}
