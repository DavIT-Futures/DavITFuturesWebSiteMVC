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

        [Fact]
        public void NavigationAndFooterConstants_MatchExpectedRoutesAndBrandSuffix()
        {
            Assert.Equal("Home", CompanyTexts.Controller);
            Assert.Equal("Index", CompanyTexts.IndexAction);
            Assert.Equal("Futures", CompanyTexts.FuturesAction);
            Assert.Equal("About", CompanyTexts.AboutAction);
            Assert.Equal("Contact", CompanyTexts.ContactAction);
            Assert.EndsWith(" - " + CompanyTexts.NameConst, CompanyTexts.Footer);
        }
    }
}
