
using UnityEngine;
using System.Collections.Generic;

// Separate interfaces for individual capabilities.
public interface IWorkable
{
    void Work();
}

public interface IEatable
{
    void Eat();
}

public interface IManageable
{
    void ManageEmployees();
}

// Regular employees can work and eat.
public class RegularEmployee : IWorkable, IEatable
{
    public void Work()
    {
        Debug.Log("Regular employee is working.");
    }

    public void Eat()
    {
        Debug.Log("Regular employee is eating.");
    }
}

// Managers can work, eat, and manage employees.
public class Manager : IWorkable, IEatable, IManageable
{
    public void Work()
    {
        Debug.Log("Manager is working.");
    }

    public void Eat()
    {
        Debug.Log("Manager is eating.");
    }

    public void ManageEmployees()
    {
        Debug.Log("Manager is managing employees.");
    }
}

// Robot employees only implement work-related behavior.
public class RobotEmployee : IWorkable
{
    public void Work()
    {
        Debug.Log("Robot employee is working.");
    }
}

// Each operation depends only on the required interface.
public class EmployeeManagementSystem
{
    public void AssignWork(IWorkable employee)
    {
        employee.Work();
    }

    public void GiveMealBreak(IEatable employee)
    {
        employee.Eat();
    }

    public void AssignManagementTask(IManageable employee)
    {
        employee.ManageEmployees();
    }
}

public class ISPDemo : MonoBehaviour
{
    [ContextMenu("Run ISP Tests")]
    private void RunISPTests()
    {
        RegularEmployee regular = new RegularEmployee();
        Manager manager = new Manager();
        RobotEmployee robot = new RobotEmployee();

        EmployeeManagementSystem system =
            new EmployeeManagementSystem();

        // Tests 1-3: All employees can work.
        List<IWorkable> workableEmployees =
            new List<IWorkable>()
        {
            regular,
            manager,
            robot
        };

        foreach (IWorkable employee in workableEmployees)
        {
            system.AssignWork(employee);
        }

        // Tests 4-5: Only human employees can eat.
        List<IEatable> eatingEmployees =
            new List<IEatable>()
        {
            regular,
            manager
        };

        foreach (IEatable employee in eatingEmployees)
        {
            system.GiveMealBreak(employee);
        }

        // Test 6: Only managers can manage employees.
        List<IManageable> managingEmployees =
            new List<IManageable>()
        {
            manager
        };

        foreach (IManageable employee in managingEmployees)
        {
            system.AssignManagementTask(employee);
        }
    }
}
