using task2;

Console.Write("Enter the dog name: ");
string name = Console.ReadLine();

Dog dog1 = new Dog();

dog1.SetName(name);

dog1.Eat();
