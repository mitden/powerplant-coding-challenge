using System;
using System.Collections.Generic;
using System.Text;
namespace PowerplantPlan.Domain.Exceptions;

public class InsufficientCapacityException : Exception
{
    public InsufficientCapacityException(double load, double capacity)
        : base($"Cannot meet the required load of {load}MW. Maximum available capacity is {capacity}MW.") { }
}