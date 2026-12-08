using Xunit;

namespace Battleship.Domain.Tests
{
    public class CiValidationTests
    {
        [Fact]
        public void IntentionalFailure_ShouldPreventMerge()
        {
            Assert.Fail("Intentional failure to validate CI branch protection.");
        }
    }
}
