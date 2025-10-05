namespace A2_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem1
            //Person[] personArray = new Person[3]
            //    {
            //        new Person("Alice",30),
            //        new Person("Bob",25),
            //        new Person("Charlie",35)
            //    };

            //foreach (Person person in personArray)
            //{
            //    Console.WriteLine(person.ToString());
            //}
            #endregion

            #region Problem2
            //Point p1 = new Point();
            //Point p2 = new Point();
            //Console.WriteLine("For the first point, enter its coordinates.");
            //Console.Write("X: ");
            //p1.X = int.Parse(Console.ReadLine());
            //Console.Write("Y: ");
            //p1.Y = int.Parse(Console.ReadLine());
            //Console.WriteLine("For the second point, enter its coordinates.");
            //Console.Write("X: ");
            //p2.X = int.Parse(Console.ReadLine());
            //Console.Write("Y: ");
            //p2.Y = int.Parse(Console.ReadLine());
            //Console.Clear();
            //double distance = Math.Sqrt(Math.Pow((p2.X - p1.X), 2) + Math.Pow((p2.Y - p1.Y), 2));
            //Console.WriteLine($"The distance between these two points = {distance}");
            #endregion

            #region Problem3
            //List<Person> personList = new List<Person>();
            //Console.WriteLine("Enter the data of 3 persons.");
            //for (int i = 1; i <= 3; i++)
            //{
            //    Person person = new Person();
            //    Console.Write($"Enter the name of person number {i}: ");
            //    person.Name = Console.ReadLine();
            //    Console.Write($"Enter the age of person number {i}: ");
            //    person.Age = int.Parse(Console.ReadLine());
            //    personList.Add(person);
            //}
            //personList.Sort((p1, p2) => p1.Age.CompareTo(p2.Age));
            //Console.WriteLine(personList.Last().ToString());
            #endregion

            #region Problem4
            //Rectangle R = new Rectangle();
            //R.Width = 4;
            //R.Height = 8;
            //Console.WriteLine(R.Area);
            //Console.WriteLine("============================");
            //Console.WriteLine(R.DisplayInfo());
            #endregion
        }
    }
}
