
int count = CountWords("There are two small leftovers you can skip if you like: max could be renamed to right, and the output still prints a bare True  67               r ty ef fr        ");
Console.WriteLine(count);

int CountWords(string text){
    int count = 0;
    string[] words = text.Split(" ");
    foreach(string x in words){
        if (x.Length == 0 ) continue;
        count++;
    }
    return count;
}