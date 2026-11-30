using IversTales.Core;
using Xunit;

namespace IversTales.Core.Tests
{
    public class UrlQueryTests
    {
        [Theory]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/?graphics=low", true)]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/index.html?lang=en&graphics=low", true)]
        [InlineData("http://127.0.0.1:8080/index.html?GRAPHICS=LOW#top", true)]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/", false)]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/?graphics=high", false)]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/?graphics=lowest", false)]
        [InlineData("https://miguelrg14.github.io/Ivers-Tales/#graphics=low", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void RequestsLowGraphics_ReadsTheQueryString(string url, bool expected)
        {
            Assert.Equal(expected, UrlQuery.RequestsLowGraphics(url));
        }
    }
}
