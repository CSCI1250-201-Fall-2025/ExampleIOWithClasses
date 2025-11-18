namespace ExampleIOWithClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Writing

            //string path = "C:\\Users\\desjardinsm\\Documents\\NewCsv.csv";


            //File.WriteAllText(path, "101,MyBook,.50,True");

            //Reading

            string path = "C:\\Users\\desjardinsm\\Documents\\NewCsv.csv";

            string[] linesFromText = File.ReadAllLines(path);

            List<Dog> dogs = new List<Dog>();

            foreach (var item in linesFromText)
            {
                var split = item.Split(',');
                dogs.Add(new Dog(int.Parse(split[0]), split[1], int.Parse(split[2])));
               
            }

            foreach (var item in dogs)
            {
                Console.WriteLine(item.DogInfo());
            }

            Dog dog8 = new Dog(8, "Jay", 5);

            File.AppendAllText(path, dog8.ToCSV());

            Dog dog9 = new Dog(9, "Kay", 5);
            File.AppendAllText(path, dog9.ToCSV());

            Dog dog10 = new Dog(10, "May", 5);
            File.AppendAllText(path, dog10.ToCSV());


        }
    }
}
