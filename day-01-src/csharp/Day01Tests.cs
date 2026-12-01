using System.Text;
using Xunit;
using Xunit.Abstractions;

namespace Codadvent.Tests;

public class Day01Tests(ITestOutputHelper output)
{
    [Fact]
    public void Message_decodes_to_a_letter()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "day-01-src", "message");
        var octets = File.ReadAllText(path).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var bytes = octets.Select(octet => Convert.ToByte(octet, 2)).ToArray();
        var message = Encoding.UTF8.GetString(bytes);

        Assert.NotEmpty(octets);
        Assert.All(octets, octet => Assert.Matches("^[01]{8}$", octet));
        
        //NOTE: look at the output for the decoded message
        output.WriteLine(message);
    }
}
