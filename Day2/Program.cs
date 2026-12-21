using Move = (int Instruction, int Distance);

var data = await Input.InputCreator.GetPuzzleInput(2);
var input = data.Trim();
var result = 0;
var actualPosition = (int)'r';
var r = new List<Move>{(114, 6), (111, 1), (121, 2), (103, 3), (98, 4), (118, 5)};
var o = new List<Move>{(114, 5), (111, 6), (121, 1), (103, 2), (98, 3), (118, 4)};
var y = new List<Move>{(114, 4), (111, 5), (121, 6), (103, 1), (98, 2), (118, 3)};
var g = new List<Move>{(114, 3), (111, 4), (121, 5), (103, 6), (98, 1), (118, 2)};
var b = new List<Move>{(114, 2), (111, 3), (121, 4), (103, 5), (98, 6), (118, 1)};
var v = new List<Move>{(114, 1), (111, 2), (121, 3), (103, 4), (98, 5), (118, 6)};
var code = new List<(int Position, List<Move> List)> {(114, r), (111, o), (121, y), (103, g), (98, b), (118, v)};

foreach (var instruction in input)
{
    result += code.First(p => p.Position == actualPosition).List.First(i => i.Instruction == (int)instruction).Distance;
    actualPosition = (int)instruction;
}

Console.WriteLine(result);

var red = "";
var orange = "";
var yellow = "";
var green = "";
var blue = "";
var violet = "";

foreach (var instruction in input)
{
    switch ((int)instruction)
    {
        case 114:
            red += instruction;
            break;
        case 111:
            orange += instruction;
            break;
        case 121:
            yellow += instruction;
            break;
        case 103:
            green += instruction;
            break;
        case 98:
            blue += instruction;
            break;
        case 118:
            violet += instruction;
            break;
    }
}

var newInput = red + violet + blue + green + yellow + orange;
actualPosition = (int)'r';
var newResult = 0;

Console.WriteLine(newInput);

foreach (var instruction in newInput)
{
    newResult += code.First(p => p.Position == actualPosition).List.First(i => i.Instruction == (int)instruction).Distance;
    // Console.WriteLine(newResult);
    actualPosition = (int)instruction;
}

Console.WriteLine(newResult);

