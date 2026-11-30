using davIT.Models;
using Xunit;

namespace davIT.Tests
{
    public class CompanyTextsTests
    {
        [Fact]
        public void PageTitleHelpers_FormatBrandAndSectionNamesConsistently()
        {
            Assert.Equal("DavIT Futures", CompanyTexts.GetIndexName());
            Assert.Equal("DavIT Futures", CompanyTexts.GetFuturesName());
            Assert.Equal("DavIT Futures - O nas", CompanyTexts.GetAboutName());
            Assert.Equal("DavIT Futures - Contact", CompanyTexts.GetContactName());
            Assert.Equal("mailto:" + CompanyTexts.ContactEmailValue, CompanyTexts.ContactEmailHref);
        }
    }
}
