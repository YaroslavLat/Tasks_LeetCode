#include <iostream>
#include <string>
#include <algorithm>
using namespace std;

void BubbleSort(string& s) 
{
    
    for (size_t i = 0; i < s.size() - 1; i++) 
    {
        for (size_t j = 0; j < s.size() - 1 - i; j++) 
        {
            
            if (s[j] < s[j + 1]) {
                char t = s[j];
                s[j] = s[j + 1];
                s[j + 1] = t;
            }
        }
    }
}

int main() {
    string s; 
    //timed
    cin >> s; 
    //
    BubbleSort(s);
    //cout << s << endl;

    char symbol = '0';
    char firstDigit = 0; 

    for (int i = 0; i < s.size(); i++) 
    {
        
        if (s[i] >= '0' && s[i] <= '9') 
        {
            if (firstDigit == 0) 
            {
                firstDigit = s[i]; 
            }
            else if (firstDigit != s[i])
            {
                symbol = s[i]; 
                cout << "FINDED! " << s[i] << endl;
                break;
            }
        }
        if (i == s.size() - 1)
        {
            return -1;
        }
    }

    int a = symbol - '0';
    return a;
}
