using Microsoft.EntityFrameworkCore;
using Milestone10Practice4MixedPractice3.Data;
using Milestone10Practice4MixedPractice3.Models;

namespace Milestone10Practice4MixedPractice3.Services;

public class EmployeeService
{
    // store the database context
    private readonly AppDbContext _context; // declaring a field, not creating an instance
    // DI creates and provides the configured instance through the constructor
    
    // receive the database context from DI
    
    public EmployeeService(AppDbContext context)
    {
        // stores the received instance in our field
        _context = context;
    }

    public async Task<Employee> CreateAsync(Employee employee)
    {
        // track the employee as a new entity
        _context.Employees.Add(employee);
        
        // save the employee to the database (SQL INSERT)
        await _context.SaveChangesAsync();
        
        // return employee, including its generated Id
        return employee;
    }
    
    // get all employees
    public async Task<List<Employee>> GetAllAsync()
    {
        
        // Task<List<Employee>> -> async operation that eventually returns a list.
        // await -> wait for the operation and obtain the actual List<Employee>.
        return await _context.Employees.ToListAsync();
    }
    
    // get an employee by id
    public async Task<Employee?> GetByIdAsync(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

        return employee;
    }
    
    // get active employees
    public async Task<List<Employee>> GetActiveAsync()
    {
        return await _context.Employees.Where(e => e.IsActive).ToListAsync();
    }
    
    // update an employee
    public async Task<Employee?> UpdateAsync(int id, Employee updatedEmployee)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return null;
        }
        
        // _context.Employees.Update(employee) 
        employee.IsActive = updatedEmployee.IsActive;
        employee.Department = updatedEmployee.Department;
        employee.Name = updatedEmployee.Name;
        employee.Salary = updatedEmployee.Salary;
        await _context.SaveChangesAsync();
        return employee;
        
        // EF Core tracks entities retrieved from the database by default.
        // When we modify their properties, EF Core detects the changes.
        // Therefore, we don't need to explicitly call Update().
        //
        // Add() tells EF Core that an entity needs to be inserted.
        // Remove() tells EF Core that an entity needs to be deleted.
        //
        // SaveChangesAsync() persists all these tracked changes
        // to the database.

    }
    
    // delete an employee
    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee is null)
        {
            return false;
        }

        _context.Employees.Remove(employee); // we do not need async, await for removing??
        await _context.SaveChangesAsync();
        return true;
    }
    
    
}