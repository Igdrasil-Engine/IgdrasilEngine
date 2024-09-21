using System.Globalization;
using IgdrasilEngine.Engine.Localization;

namespace EngineUnitTests;

[TestFixture]
public class LocalizationTest
{
    private LocalizationTable _table;

    [SetUp]
    public void Setup()
    {
        var en = CultureInfo.GetCultureInfo("en");
        var ru = CultureInfo.GetCultureInfo("ru");
        _table = new LocalizationTable
        {
            ["slime"] = new LocalizedString
            {
                [en] = "Slime",
                [ru] = "Слизь",
            },
            ["stone"] = new LocalizedString
            {
                [en] = "Stone",
                [ru] = "Камень",
            }
        };
    }
    
    [Test]
    public void TestLocalization()
    {
        Assert.Multiple(() =>
        {
            _table.AutoChangeLanguage();
            Assert.That(_table["slime"].Text, Is.EqualTo("Слизь"));
            Assert.That(_table["stone"].Text, Is.EqualTo("Камень"));
        });
    }
    [Test]
    public void TestLocalizationSwitch()
    {
        Assert.Multiple(() =>
        {
            _table.AutoChangeLanguage();
            Assert.That(_table["slime"].Text, Is.EqualTo("Слизь"));
            Assert.That(_table["stone"].Text, Is.EqualTo("Камень"));
            _table.ChangeLanguage(CultureInfo.GetCultureInfo("en"));
            Assert.That(_table["slime"].Text, Is.EqualTo("Slime"));
            Assert.That(_table["stone"].Text, Is.EqualTo("Stone"));
        });
    }
}