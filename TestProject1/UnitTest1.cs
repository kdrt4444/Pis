using Pis;
using Xunit;

namespace TestProject1;

public class SingleFileTests
{
    [Fact]
    public void LoadAll_Reads_Fruits_And_Juices_From_One_File()
    {
        string path = Path.GetTempFileName();

        File.WriteAllLines(path, new[]
        {
            "Fruit;Apple;Gala;100;Serbia",
            "Juice;Orange;150",
            "Fruit;Pear;Conference;120;Netherlands",
            "Juice;Apple;80"
        });

        IProduct[] arr = ProductFileLoader.LoadAll(path);

        Assert.Equal(4, arr.Length);
        Assert.Contains(arr, x => x is Fruit);
        Assert.Contains(arr, x => x is Juice);
        Assert.Equal(450m, arr.Sum(x => x.Price));

        File.Delete(path);
    }

    [Fact]
    public void LoadAll_Bad_Line_Throws_Error()
    {
        string path = Path.GetTempFileName();

        File.WriteAllLines(path, new[]
        {
        "Fruit;Apple;Gala;100;Serbia",
        "BAD_LINE"
    });

        Assert.Throws<FormatException>(() =>
        {
            ProductFileLoader.LoadAll(path);
        });

        File.Delete(path);
    }

}
