internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(getSafeCount("input.txt"));
    }

    static int getSafeCount(string filename){
        int safeCount = 0;
        foreach(string line in File.ReadAllLines(filename)){
            List<int> buffer = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList().ConvertAll(int.Parse);
            if(isSafeDampener(buffer)){
                safeCount++;
            }
        }
        return safeCount;
    }

    static bool isSafe(List<int> numbers){
        bool increasing = numbers[0] < numbers[1];

        if(increasing){
            for(int i=0;i<numbers.Count-1;i++){
                int difference = numbers[i]-numbers[i+1];
                if(difference<-3 || difference>-1){
                    return false;
                }
            }
        }else{
            for(int i=0;i<numbers.Count-1;i++){
                int difference = numbers[i]-numbers[i+1];
                if(difference>3 || difference<1){
                    return false;
                }
            }
        }
        return true;
    }

    static bool isSafeDampener(List<int> numbers){
        if(isSafe(numbers))
            return true;
        for(int i=0;i<numbers.Count;i++){
            List<int> numbersDampened = new List<int>(numbers);
            numbersDampened.RemoveAt(i);
            if(isSafe(numbersDampened)){
                return true;
            }
        }
        return false;
    }
}