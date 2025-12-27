using task1;

Car car1 = new Car(0);
car1.Drive();


Console.Write("How much petrol you want to buy? ");
int petrol = Convert.ToInt32(Console.ReadLine());

car1.Refuel(petrol);

car1.Drive();




