namespace MatrixSolver.Components.Services;

public sealed class MatrixCalculationResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public List<string> Steps { get; init; } = [];
    public int[,]? Result { get; init; }
    public int ResultRows { get; init; }
    public int ResultCols { get; init; }
}

public class MatrixCalculatorService
{
    public MatrixCalculationResult Calculate(int[,] firstMatrix, int firstRows, int firstCols, int[,] secondMatrix, int secondRows, int secondCols, string operation)
    {
        if (string.IsNullOrWhiteSpace(operation))
        {
            return new MatrixCalculationResult
            {
                Success = false,
                Message = "Please choose an operation."
            };
        }

        var normalizedOperation = operation.Trim().ToLowerInvariant();

        return normalizedOperation switch
        {
            "add" => AddMatrices(firstMatrix, firstRows, firstCols, secondMatrix, secondRows, secondCols),
            "subtract" => SubtractMatrices(firstMatrix, firstRows, firstCols, secondMatrix, secondRows, secondCols),
            "multiply" => MultiplyMatrices(firstMatrix, firstRows, firstCols, secondMatrix, secondRows, secondCols),
            "transpose" => TransposeMatrix(firstMatrix, firstRows, firstCols),
            _ => new MatrixCalculationResult { Success = false, Message = $"The operation '{operation}' is not supported." }
        };
    }

    private MatrixCalculationResult AddMatrices(int[,] first, int firstRows, int firstCols, int[,] second, int secondRows, int secondCols)
    {
        if (firstRows != secondRows || firstCols != secondCols)
        {
            return new MatrixCalculationResult
            {
                Success = false,
                Message = "Addition requires both matrices to have the same number of rows and columns."
            };
        }

        var result = new int[firstRows, firstCols];
        var steps = new List<string>();

        for (var row = 0; row < firstRows; row++)
        {
            for (var col = 0; col < firstCols; col++)
            {
                var value = first[row, col] + second[row, col];
                result[row, col] = value;
                steps.Add($"Cell ({row + 1},{col + 1}) = {first[row, col]} + {second[row, col]} = {value}");
            }
        }

        return new MatrixCalculationResult
        {
            Success = true,
            Message = "The matrices were added successfully.",
            Steps = steps,
            Result = result,
            ResultRows = firstRows,
            ResultCols = firstCols
        };
    }

    private MatrixCalculationResult SubtractMatrices(int[,] first, int firstRows, int firstCols, int[,] second, int secondRows, int secondCols)
    {
        if (firstRows != secondRows || firstCols != secondCols)
        {
            return new MatrixCalculationResult
            {
                Success = false,
                Message = "Subtraction requires both matrices to have the same number of rows and columns."
            };
        }

        var result = new int[firstRows, firstCols];
        var steps = new List<string>();

        for (var row = 0; row < firstRows; row++)
        {
            for (var col = 0; col < firstCols; col++)
            {
                var value = first[row, col] - second[row, col];
                result[row, col] = value;
                steps.Add($"Cell ({row + 1},{col + 1}) = {first[row, col]} - {second[row, col]} = {value}");
            }
        }

        return new MatrixCalculationResult
        {
            Success = true,
            Message = "The matrices were subtracted successfully.",
            Steps = steps,
            Result = result,
            ResultRows = firstRows,
            ResultCols = firstCols
        };
    }

    private MatrixCalculationResult MultiplyMatrices(int[,] first, int firstRows, int firstCols, int[,] second, int secondRows, int secondCols)
    {
        if (firstCols != secondRows)
        {
            return new MatrixCalculationResult
            {
                Success = false,
                Message = "Multiplication requires the number of columns in the first matrix to match the number of rows in the second matrix."
            };
        }

        var result = new int[firstRows, secondCols];
        var steps = new List<string>();

        for (var row = 0; row < firstRows; row++)
        {
            for (var col = 0; col < secondCols; col++)
            {
                var sum = 0;
                var expression = new List<string>();

                for (var inner = 0; inner < firstCols; inner++)
                {
                    var product = first[row, inner] * second[inner, col];
                    sum += product;
                    expression.Add($"{first[row, inner]} × {second[inner, col]}");
                }

                result[row, col] = sum;
                steps.Add($"Cell ({row + 1},{col + 1}) = {string.Join(" + ", expression)} = {sum}");
            }
        }

        return new MatrixCalculationResult
        {
            Success = true,
            Message = "The matrices were multiplied successfully.",
            Steps = steps,
            Result = result,
            ResultRows = firstRows,
            ResultCols = secondCols
        };
    }

    private MatrixCalculationResult TransposeMatrix(int[,] matrix, int rows, int cols)
    {
        var result = new int[cols, rows];
        var steps = new List<string>();

        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                result[col, row] = matrix[row, col];
                steps.Add($"Cell ({col + 1},{row + 1}) becomes the original cell ({row + 1},{col + 1}) = {matrix[row, col]}");
            }
        }

        return new MatrixCalculationResult
        {
            Success = true,
            Message = "The transpose was created successfully.",
            Steps = steps,
            Result = result,
            ResultRows = cols,
            ResultCols = rows
        };
    }
}
