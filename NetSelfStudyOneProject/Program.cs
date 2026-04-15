/*
 
Создать двумерный массив и заполнить его по спирали

 1   2   3   4   5   6   7
20  21  22  23  24  25   8
19  32  33  34  35  26   9
18  31  30  29  28  27  10
17  16  15  14  13  12  11

*/

int rows = 7;
int columns = 11;

int[][] matrix = new int[rows][];
for(int i = 0; i < rows; i++)
    matrix[i] = new int[columns];

MatrixPrint(matrix);
MatrixSpiralInit(matrix);
MatrixPrint(matrix);

void MatrixPrint(int[][] matrix)
{
    foreach(var row in matrix)
    {
        foreach(var item in row)
            Console.Write($"{item}\t");
        Console.WriteLine();
    }
    Console.WriteLine();
}
void MatrixSpiralInit(int[][] matrix)
{
    int top = 0;
    int left = 0;
    int bottom = matrix.Length - 1;
    int right = matrix[0].Length - 1;
    
    int count = 1;
    int finalCount = matrix.Length * matrix[0].Length;

    while(count <= finalCount)
    {
        for (int column = left; column <= right && count <= finalCount; column++)
            matrix[top][column] = count++;
        top++;
        for (int row = top; row <= bottom && count <= finalCount; row++)
            matrix[row][right] = count++;
        right--;
        for (int column = right; column >= left && count <= finalCount; column--)
            matrix[bottom][column] = count++;
        bottom--;
        for (int row = bottom; row >= top && count <= finalCount; row--)
            matrix[row][left] = count++;
        left++;
    }
    
}