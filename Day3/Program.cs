var data = await Input.InputCreator.GetPuzzleInput(3);
var lines = Input.InputCreator.GetLines(data).ToList();
var gridWidth = lines[0].Count();
var gridHeight = lines.Count();
var forest = new int[gridHeight, gridWidth];
int x = 0, y = 0;

try
{
    foreach (var line in lines)
    {
        foreach(var sign in line)
        {
            forest[x, y] = sign == '#' ? 1 : 0;
            y++;
        }
        y = 0;
        x++;
    }
}
catch (System.IndexOutOfRangeException)
{
    Console.WriteLine($"Index was outside the bounds of the array x:{1}, y:{2}", x, y);
    throw;
}

int squereCounter = 0;
int i = 0,j = 0,k = 0,l=0;

try
{
    for(i = 0; i < gridHeight - 1; i++)
    {
        for(j = 0; j < gridWidth -1 ; j++)
        {
            if(forest[i,j] == 1)
            {
                for(k = j+1; k < gridWidth; k++)
                {
                    if(forest[i, k] == 1)
                    {
                        l = i + k - j;
                        if((l < gridHeight) && (forest[l, j] == 1) && (forest[l, k] == 1))
                        {
                            squereCounter++;
                        }
                    }
                }
            }
        }
    }
}
catch (System.IndexOutOfRangeException)
{
    Console.WriteLine($"Index was outside the bounds of the array i:{1}, j:{2}, k:{3}", i, j, k);
    throw;
}

Console.WriteLine(squereCounter);


//+++++++++++++++++++++++++==================================++++++++++++++++++++++++++++++++++



try
{
    for(i = 0; i < gridHeight - 1; i++)
    {
        for(j = 0; j < gridWidth -1 ; j++)
        {
            if(forest[i,j] == 1)
            {
                for(k = j+1; k < gridWidth; k++)
                {
                    if(forest[i, k] == 1)
                    {
                        l = i + k - j;
                        if((l < gridHeight) && (forest[l, j] == 1) && (forest[l, k] == 1))
                        {
                            squereCounter++;
                        }
                    }
                }
            }
        }
    }
}
catch (System.IndexOutOfRangeException)
{
    Console.WriteLine($"Index was outside the bounds of the array i:{1}, j:{2}, k:{3}", i, j, k);
    throw;
}