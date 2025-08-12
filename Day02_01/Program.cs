internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(getSafeCount("input.txt"));
    }

    static int getSafeCount(string filename){
        int safeCount = 0;
        foreach(string line in File.ReadAllLines(filename)){
            string[] buffer = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int totalDiff = 0;
            int prevTotalDiff = 0;
            bool safe = true;
            if(buffer.Length<2) safe = false;
            for(int i=0;i<buffer.Length-1;i++){
                int currentNum = int.Parse(buffer[i]);
                int nextNum = int.Parse(buffer[i+1]);
                
                int diff = currentNum-nextNum;
                prevTotalDiff = totalDiff;
                totalDiff += diff;
                diff = Math.Abs(diff);

                if(Math.Abs(prevTotalDiff)>=Math.Abs(totalDiff)){
                    safe = false;
                    break;
                }
                if(diff>3 || diff<1){
                    safe = false;
                    break;
                }
            }
            if(safe) safeCount++;
        }
        return safeCount;
    }
}