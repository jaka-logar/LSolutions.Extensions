using System.Collections.Generic;
using System.Linq;
using LSolutions.Extensions;
using Xunit;

// Deliberately outside the LSolutions.Extensions namespace. Inside it, the library's own extension methods are
// found first and hide a clash with System.Linq; a consumer's code has no such luck.
namespace ConsumerScenario
{
    public class LinqCompatibilityTests
    {
        /// <summary>
        ///     On .NET 6+ this only compiles when the library does not ship its own DistinctBy next to
        ///     Enumerable.DistinctBy (otherwise: CS0121, ambiguous call).
        /// </summary>
        [Fact]
        public void DistinctBy_compiles_with_System_Linq_and_LSolutions_Extensions_imported()
        {
            List<string> words = new List<string> { "apple", "avocado", "banana", "blueberry", "cherry" };

            List<string> firstPerLetter = words.DistinctBy(word => word[0]).ToList();

            Assert.Equal(new[] { "apple", "banana", "cherry" }, firstPerLetter);

            // The library is really imported here: Batch and this IsNullOrEmpty come from it.
            Assert.Equal(3, words.Batch(2).Count());
            Assert.False(firstPerLetter.IsNullOrEmpty());
        }
    }
}
