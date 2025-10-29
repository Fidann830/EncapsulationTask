namespace Task
{
    internal class Program
    {
        static void Main()
        {
            User[] users = new User[3];

            for (int i = 0; i <users.Length; i++)
            {
                Console.WriteLine($"{i+1}. User");
                Console.Write($"Full name:");
                string fullName = Console.ReadLine();

                Console.Write($"Email:");
                string email = Console.ReadLine();

                Console.Write($"Password:");
                string password = Console.ReadLine();

                User user = new User(email,password);
                user.FullName = fullName;
                Console.Write("Age:");
                user.Age = int.Parse(Console.ReadLine());

                users [i] = user;
            }
            int choice;
            do
            {
                Console.WriteLine("CHoices");
                Console.WriteLine("Show all users:1");
                Console.WriteLine("Get info by id:2");
                Console.WriteLine("Quit:0");
                Console.WriteLine("Which choice do you want?");
                choice = int.Parse(Console.ReadLine());
                switch(choice)
                {
                    case 1:
                        foreach (var user in users)
                        {
                            Console.WriteLine(user.GetInfo());  
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        bool found = false;
                        foreach (var user in users)
                        {
                            if( user.Id == id)
                            {
                                Console.WriteLine(user.GetInfo());
                                found = true;
                                break;
                            } 
                        }
                        if(!found)
                            Console.WriteLine("No user found with this ID");
                        break;
                    case 0:
                        Console.WriteLine("Program finished");
                        break;
                    default:
                        Console.WriteLine("Uncorrect choice");
                        break;
                }
                
            }
            while (choice != 0);

        }
    }
}
