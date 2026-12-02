//1. Store the names in a string.
Console.Write("Enter the name of employees (seperated by space): ");
string employees = Console.ReadLine();

//2. Separate the names.
string[] seperatedEmployees = employees.Split(' ');

//3. Count how many employees there are.
int numberOfEmployees = seperatedEmployees.Length;

//4. Display each employee with their position number.
foreach (string employee in seperatedEmployees){
    Console.WriteLine($"Employee: {employee, 10}    Position: {seperatedEmployees.IndexOf(employee), 2}");
}
//5. Combine the names into a single string again.
string combinedEmployees = string.Join(' ', seperatedEmployees);

// *************************Debugging functions**********************************
void Log(string x){
    Console.WriteLine(x);
}

void ArrayLog(string[] x){
    foreach (string i in x){
        Log(i);
    }
}
