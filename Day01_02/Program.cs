using System.Globalization;

internal class Program{
    private static void Main(string[] args){
        int[,] numbers = getNumbers();
        Console.WriteLine(getSimilarityScore(numbers));
    }

    static int[,] getNumbers(){
        string[] rawLines = File.ReadAllLines("input.txt");
        int[,] numbers = new int[2, rawLines.Length];
        string[] buffer;
        int counter = 0;
        foreach (string line in rawLines)
        {
            buffer = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            numbers[0, counter] = int.Parse(buffer[0]);
            numbers[1, counter] = int.Parse(buffer[1]);
            counter++;
        }
        return numbers;
    }

    static Dictionary<int,int> getOccurences(int[,] numbers){
        Dictionary<int,int> occurences = new Dictionary<int,int>();
        int size = numbers.GetLength(1);

        for(int i=0;i<size;i++){
            if(occurences.ContainsKey(numbers[1,i])){
                occurences[numbers[1,i]]++;
            }else{
                occurences.Add(numbers[1,i], 1);
            }
        }
        return occurences;
    }

    static int getSimilarityScore(int[,] numbers){
        int simScore = 0;
        int size = numbers.GetLength(1);
        Dictionary<int,int> occurences = getOccurences(numbers);

        for(int i=0;i<size;i++){
            int value = 0;
            if(occurences.TryGetValue(numbers[0,i], out value)){
                simScore += numbers[0,i]*value;
            }
        }

        return simScore;
    }
}