namespace task1;

public class Car : IVehicle
{
    private int _patrolRefuel;

    public Car(int patrolRafuel)
    {
        _patrolRefuel = patrolRafuel;
    }

    public void Drive()
    {
        if(_patrolRefuel >15)
        {
            Console.WriteLine("You can drive");
        }else if(_patrolRefuel>0 && _patrolRefuel<=15)
        {
            Console.WriteLine("The petrol is not anought");
        }
        else
        {
            Console.WriteLine("You can not drive");
        }
        
    }
    public bool Refuel(int patrol)
    {
        _patrolRefuel += patrol;
        return true;
    }
}
