var input = await Input.InputCreator.GetPuzzleInput(1);
var records = Input.InputCreator.GetNumbers(input).ToList();

Console.WriteLine(records.Count());
var count = records.Count();
var array = new int[count];

foreach (var number in records)
{
    array[number]++;
}

var index = array.Select((value, i) => new { i, value }).ToArray();

Array.Sort(index, (a, b) => b.value.CompareTo(a.value));

var mostCommon = index[0].i * index[1].i * index[2].i;

Console.WriteLine(mostCommon.ToString());

Array.Sort(index, (a, b) => a.value.CompareTo(b.value));

index = [.. index.Where(i => i.value > 0)];

var leastCommon = index[0].i * index[1].i * index[2].i;

Console.WriteLine(leastCommon.ToString());

return;
