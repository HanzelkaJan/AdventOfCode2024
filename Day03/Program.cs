using System.Globalization;
using System.Text.RegularExpressions;

internal class Program{
    private static void Main(string[] args){
        int sumOfMults = 0;
        MatchCollection instructions = getInstructions("input.txt");
        bool multiply = true;
        foreach(Match instruction in instructions){
            if(instruction.Value.Equals("don't()")){
                multiply = false;
                continue;
            }
            if(instruction.Value.Equals("do()")){
                multiply = true;
                continue;
            }
            if(multiply){
                int[] numbers = getNumbers(instruction.Value);
                sumOfMults += numbers[0] * numbers[1];
            }
        }

        Console.WriteLine(sumOfMults);
    }

    static MatchCollection getInstructions(string inputFilename){
        string input = "";
        foreach(string line in File.ReadAllLines(inputFilename))
            input += line;


        //Find do(), don't() and mult()
        string strRegex = "mul\\(\\d+,\\d+\\)|do\\(\\)|don't\\(\\)";
        Regex re = new Regex(strRegex);

        MatchCollection matches = re.Matches(input);
        
        return matches;
    }

    static int[] getNumbers(string instruction){
        int[] numbers = new int[2];
        string[] buffer = {"",""};

        int numberPos = 0;
        foreach(char symbol in instruction){
            if(char.IsAsciiDigit(symbol)){
                buffer[numberPos] += symbol;
            }
            if(symbol==',')
                numberPos++;
                
        }

        numbers[0] = int.Parse(buffer[0]);
        numbers[1] = int.Parse(buffer[1]);

        return numbers;
    }
}