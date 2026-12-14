using UtmBuilder.Core.ValueObjects;

namespace UtmBuilder.Core.Tests.ValueObjects;

[TestClass]
public class UtmTests
{
    [TestMethod]
    public void ShouldReturnUrlFromUtm()
    {
        var url = new Url("https://www.google.com/");
        var campaign = new Campaign(
            "src",
            "mdm",
            "name",
            "id",
            "term",
            "content");
        var utm = new Utm(url, campaign);
        var result = "https://www.google.com/?utm_source=src&utm_medium=mdm&utm_campaign=name&utm_id=id&utm_term=term&utm_content=content";
        Assert.AreEqual(result, utm.ToString());
        Assert.AreEqual<string>(result, utm);
    }
}