using Finance.Core;
namespace Finance.Tests;

public class MoneyHelperTest
{
    [Fact]
    public void Add_TwoPositiveAmounts_ReturnsSum()
    {
        MoneyHelper mh = new MoneyHelper();
        Assert.Equal(3.4m, mh.Add(1.3m, 2.1m));
    }
}