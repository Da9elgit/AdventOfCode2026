string path = @"C:\Programming\AdventOfCode2026\Day1\input.txt";
string[] input = File.ReadAllLines(path);

Dictionary<int,int> inputList = new(); 
foreach(string item in input)
{
    int currentLine = int.Parse(item);
    if(!inputList.ContainsKey(currentLine))
    {
        inputList.Add(currentLine, 1);
    }
    else
    {
        inputList[currentLine]++;
    }
}
KeyValuePair<int,int>[] sortedList = inputList.OrderByDescending(item => item.Value).Take(3).ToArray();

int result = sortedList[0].Key*sortedList[1].Key*sortedList[2].Key;

foreach(var item in sortedList)
{
    Console.WriteLine(item);
}

Console.WriteLine($"Result is: {result}");
