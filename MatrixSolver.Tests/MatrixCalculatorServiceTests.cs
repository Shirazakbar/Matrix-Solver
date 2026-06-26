using MatrixSolver.Components.Services;

namespace MatrixSolver.Tests;

public class MatrixCalculatorServiceTests
{
    private readonly MatrixCalculatorService _service = new();

    [Fact]
    public void AddMatrices_ReturnsExpectedCellsAndSteps()
    {
        var first = new[,] { { 1, 2 }, { 3, 4 } };
        var second = new[,] { { 5, 6 }, { 7, 8 } };

        var result = _service.Calculate(first, 2, 2, second, 2, 2, "add");

        Assert.True(result.Success);
        Assert.Equal(6, result.Result![0, 0]);
        Assert.Equal(8, result.Result[0, 1]);
        Assert.Equal(10, result.Result[1, 0]);
        Assert.Equal(12, result.Result[1, 1]);
        Assert.Contains(result.Steps, step => step.Contains("Cell (1,1)"));
    }

    [Fact]
    public void MultiplyMatrices_ReturnsExpectedProduct()
    {
        var first = new[,] { { 1, 2 }, { 3, 4 } };
        var second = new[,] { { 5, 6 }, { 7, 8 } };

        var result = _service.Calculate(first, 2, 2, second, 2, 2, "multiply");

        Assert.True(result.Success);
        Assert.Equal(19, result.Result![0, 0]);
        Assert.Equal(22, result.Result[0, 1]);
        Assert.Equal(43, result.Result[1, 0]);
        Assert.Equal(50, result.Result[1, 1]);
        Assert.Contains(result.Steps, step => step.Contains("Cell (1,1)"));
    }

    [Fact]
    public void TransposeMatrix_SwapsRowsAndColumns()
    {
        var first = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var result = _service.Calculate(first, 2, 3, new int[1, 1], 1, 1, "transpose");

        Assert.True(result.Success);
        Assert.Equal(3, result.ResultRows);
        Assert.Equal(2, result.ResultCols);
        Assert.Equal(1, result.Result![0, 0]);
        Assert.Equal(4, result.Result[0, 1]);
        Assert.Equal(3, result.Result[2, 0]);
        Assert.Equal(6, result.Result[2, 1]);
    }

    [Fact]
    public void InvalidDimensions_ReturnsFailureMessage()
    {
        var first = new[,] { { 1, 2 }, { 3, 4 } };
        var second = new[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        var result = _service.Calculate(first, 2, 2, second, 2, 3, "add");

        Assert.False(result.Success);
        Assert.Contains("same number of rows", result.Message);
    }
}
