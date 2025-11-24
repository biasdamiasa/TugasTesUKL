using Xunit;
using TesUKL;

namespace TesUKL.Tests
{
    public class GradeTests
    {
        [Theory]
        [InlineData(100, "A")]
        [InlineData(85, "A")]
        [InlineData(75, "B")]
        [InlineData(50, "D")]

        public void CekKonversiNilai(int nilaiInput, string ekspektasi)
        {
            // Arrange
            var converter = new GradeConverter();

            // Act
            var hasil = converter.KonversiKeHuruf(nilaiInput);

            // Assert
            Assert.Equal(ekspektasi, hasil);
        }
    }
}
