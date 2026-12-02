// One-Dimensional Array
int[] numbers = {1,2,3,4,5,4,3,2,5};

foreach(int x in numbers){
    // Console.WriteLine(x)
}

// Multi Dimension array
int[,] array = { {1,2,3,4,5,6},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7},
                 {4,6,7,5,4,7}
               };

// foreach (int x in array){
//     Console.WriteLine(x);
// }
for (int i = 0; i < array.GetLength(0); i++){
    Console.Write("[ ");
    for (int j = 0; j < array.GetLength(1); j++){
        Console.Write($"{array[i, j]}, ");
    }
    Console.WriteLine("]");
}

string data = "kho, chiso, hrllo.world, yurhj, ygygggggggyr, oor";
char[] seperators = {',', '.'};
string[] names = data.Split(seperators);
foreach(string x in names){
    Console.WriteLine(x);
}

string sentence = "I love Java Programming";
Console.WriteLine("*************************BEFORE**********************");
Console.WriteLine(sentence);

string[] splittedSentence = sentence.Split(' ');

int index = splittedSentence.IndexOf("Java");

splittedSentence[index] = "C#";

string joinedSentence = string.Join(" ", splittedSentence);

Console.WriteLine("*************************AFTER**********************");
Console.WriteLine(joinedSentence);

