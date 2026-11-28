long number = GetNumber();
bool isPrime = IsPrime(number);
Console.WriteLine(isPrime ? $"{number} is a prime number" : $"{number} is not a prime number");

bool IsPrime(long number){
    if (number < 2) return false;
    for (long i = 2; i * i <= number; i++){
        if (number % i == 0){
            return false;
        }
    }
    return true;
}

// Returns a valid number from user
int GetNumber(){
    Console.Write("Enter a positive number : ");
    while (true){
        bool isValid = int.TryParse(Console.ReadLine(), out int number);
        // Check if number is valid
        if (isValid && number >= 0){
            return number;
        }else{
            Console.Write("Please enter a valid positive number: ");
        }
    }
}