using ICT.BusinessLogic;

namespace ICT.Tests;

public class PasswordHasherTests
{
    private readonly byte[] _salt1 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
    private readonly byte[] _salt2 = { 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 };

    [Fact]
    public void Hash_SamePasswordAndSalt_GivesSameHash()
    {
        byte[] first = PasswordHasher.Hash("Anne1234", _salt1);
        byte[] second = PasswordHasher.Hash("Anne1234", _salt1);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Hash_SamePasswordWithOtherSalt_GivesOtherHash()
    {
        byte[] first = PasswordHasher.Hash("Anne1234", _salt1);
        byte[] second = PasswordHasher.Hash("Anne1234", _salt2);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void IsCorrect_WithRightPassword_IsTrue()
    {
        byte[] savedHash = PasswordHasher.Hash("Anne1234", _salt1);

        Assert.True(PasswordHasher.IsCorrect("Anne1234", _salt1, savedHash));
    }

    [Fact]
    public void IsCorrect_WithWrongPassword_IsFalse()
    {
        byte[] savedHash = PasswordHasher.Hash("Anne1234", _salt1);

        Assert.False(PasswordHasher.IsCorrect("anne1234", _salt1, savedHash));
    }
}
