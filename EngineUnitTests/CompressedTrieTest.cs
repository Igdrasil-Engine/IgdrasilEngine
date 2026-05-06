using IgdrasilEngine.Engine.Utils.Structures;

namespace EngineUnitTests;

[TestFixture]
public class CompressedTrieTest
{
    [Test]
    public void TestTrie()
    {
        var trie = new CompressedTrie<string>();
        Assert.Multiple((Action)(() =>
        {
            Assert.That(trie.Add("test11", "value1"), Is.True, "Adding 'test11' should succeed");
            Assert.That(trie.Add("testing", "value2"), Is.True, "Adding 'testing' should succeed");
            Assert.That(trie.Add("test123", "value3"), Is.True, "Adding 'test123' should succeed");
            Assert.That(trie.Add("test", "value4"), Is.False, "Adding 'test' should fail, as it is a prefix of existing keys");
            
            Assert.That(trie.Contains("test11"), Is.True, "Trie should contain 'test11'");
            Assert.That(trie.Contains("testing"), Is.True, "Trie should contain 'testing'");
            Assert.That(trie.Contains("test123"), Is.True, "Trie should contain 'test123'");
            Assert.That(trie.Contains("tes"), Is.False, "Trie should not contain 'tes'");
            
            Assert.That(trie.TryGetValue("test11", out var res1), Is.True, "Should be able to get value for 'test11'");
            Assert.That(res1, Is.EqualTo("value1"), "Value for 'test11' should be 'value1'");
            
            Assert.That(trie.TryGetValue("testing", out var res2), Is.True, "Should be able to get value for 'testing'");
            Assert.That(res2, Is.EqualTo("value2"), "Value for 'testing' should be 'value2'");
            
            Assert.That(trie.TryGetValue("test123", out var res3), Is.True, "Should be able to get value for 'test123'");
            Assert.That(res3, Is.EqualTo("value3"), "Value for 'test123' should be 'value3'");
            
            trie.Remove("test11");
            Assert.That(trie.Contains("test11"), Is.False, "Trie should not contain 'test11' after removal");
            Assert.That(trie.Contains("testing"), Is.True, "Trie should still contain 'testing' after removing 'test11'");
        }));

    }
}