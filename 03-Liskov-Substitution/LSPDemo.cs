
using UnityEngine;
using System.Collections.Generic;

// Defines common behavior for all vehicles.
public abstract class Vehicle
{
    public string vehicleName;

    public abstract void Move();
}

// Only implemented by motorized vehicles.
public interface IMotorized
{
    void StartEngine();
}

public class Car : Vehicle, IMotorized
{
    public override void Move()
    {
        Debug.Log("Car is moving.");
    }

    public void StartEngine()
    {
        Debug.Log("Car engine started.");
    }
}

public class Motorcycle : Vehicle, IMotorized
{
    public override void Move()
    {
        Debug.Log("Motorcycle is moving.");
    }

    public void StartEngine()
    {
        Debug.Log("Motorcycle engine started.");
    }
}

// A bicycle can move without requiring an engine.
public class Bicycle : Vehicle
{
    public override void Move()
    {
        Debug.Log("Bicycle is moving.");
    }
}

public class VehicleManagementSystem
{
    public void MoveVehicle(Vehicle vehicle)
    {
        vehicle.Move();
    }

    public void StartEngine(IMotorized vehicle)
    {
        vehicle.StartEngine();
    }
}

public class LSPDemo : MonoBehaviour
{
    [ContextMenu("Run LSP Tests")]
    private void RunLSPTests()
    {
        Car car = new Car();
        Motorcycle motorcycle = new Motorcycle();
        Bicycle bicycle = new Bicycle();

        VehicleManagementSystem system =
            new VehicleManagementSystem();

        // Tests 1-3: All derived vehicles can replace
        // the base Vehicle type.
        List<Vehicle> vehicles = new List<Vehicle>()
        {
            car,
            motorcycle,
            bicycle
        };

        foreach (Vehicle vehicle in vehicles)
        {
            system.MoveVehicle(vehicle);
        }

        // Tests 4-5: Only motorized vehicles
        // support engine operations.
        List<IMotorized> motorizedVehicles =
            new List<IMotorized>()
        {
            car,
            motorcycle
        };

        foreach (IMotorized motor in motorizedVehicles)
        {
            system.StartEngine(motor);
        }
    }
}
