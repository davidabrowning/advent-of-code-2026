using AdventOfCode2026.Elves;

CoordinatorElf coordinatorElf = new CoordinatorElf();
coordinatorElf.Go();

FileReaderElf fileReaderElf = new FileReaderElf();

// Day 01
IdSearchElf idSearchElf = new IdSearchElf();
List<int> input;
List<int> mostCommonIds;
List<int> leastCommondIds;
int product;

input = fileReaderElf.ReadFileAsIntegers("InputData/Day01Part0.txt");
mostCommonIds = idSearchElf.FindThreeMostCommonIds(input);
product = mostCommonIds[0] * mostCommonIds[1] * mostCommonIds[2];
Console.WriteLine(product);

input = fileReaderElf.ReadFileAsIntegers("InputData/Day01Part1.txt");
mostCommonIds = idSearchElf.FindThreeMostCommonIds(input);
product = mostCommonIds[0] * mostCommonIds[1] * mostCommonIds[2];
Console.WriteLine(product);

input = fileReaderElf.ReadFileAsIntegers("InputData/Day01Part1.txt");
leastCommondIds = idSearchElf.FindThreeLeastCommonIds(input);
product = leastCommondIds[0] * leastCommondIds[1] * leastCommondIds[2];
Console.WriteLine(product);