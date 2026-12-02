
bool isPalindrome = IsPalindrome("Madam");
Console.WriteLine(isPalindrome);

bool IsPalindrome(string text){
    text = text.ToLower().Replace(" ", "");
    int max = text.Length - 1;
    for (int i = 0; i < text.Length / 2; i++){
        if (text[i] != text[max]){
            return false;
        }
        max--;
    }
    return true;
}