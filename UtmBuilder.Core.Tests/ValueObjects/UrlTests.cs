using UtmBuilder.Core.ValueObjects;
using UtmBuilder.Core.ValueObjects.Exceptions;

namespace UtmBuilder.Core.Tests.ValueObjects;

[TestClass]
public class UrlTests
{
    private const string InvalidUrl = "banana";
    private const string ValidUrl = "https://www.google.com";
    
    [TestMethod("Deve retornar uma excecao quando a URL for invalida")]
    [TestCategory("Testes da URL")]
    public void ShouldReturnExceptionWhenUrlIsInvalid()
    {
        try
        {
            new Url(InvalidUrl);
            Assert.Fail();
        }
        catch (InvalidUrlException)
        {
            Assert.IsTrue(true);
        }
    }

    [TestMethod]
    public void ShouldNotReturnExceptionWhenUrlIsValid()
    {
        new Url(ValidUrl);
        Assert.IsTrue(true);
    }
}