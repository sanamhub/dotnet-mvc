using App.Security;
using Xunit;

public class PasswordTests
{
    [Fact]
    public void Verifies_only_the_password_that_was_hashed()
    {
        var hash = Password.EnhancedHash("correct horse");

        Assert.NotEqual("correct horse", hash);
        Assert.True(Password.EnhancedVerify("correct horse", hash));
        Assert.False(Password.EnhancedVerify("Correct horse", hash));
    }

    [Fact]
    public void Salts_every_hash() =>
        Assert.NotEqual(Password.EnhancedHash("same"), Password.EnhancedHash("same"));

    [Fact]
    public void Counts_input_beyond_the_bcrypt_byte_limit()
    {
        var prefix = new string('a', 72);

        Assert.False(Password.EnhancedVerify(prefix + "2", Password.EnhancedHash(prefix + "1")));
    }
}
