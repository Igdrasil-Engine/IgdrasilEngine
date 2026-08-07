using System.Globalization;
using IgdrasilEngine.Engine.Localization;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class LocalizationTest
{
    private LocalizationTable<string> _table;

    [SetUp]
    public void Setup()
    {
        var en = CultureInfo.GetCultureInfo("en");
        var ru = CultureInfo.GetCultureInfo("ru");
        _table = new LocalizationTable<string>
        {
            ["slime"] = new LocalizedAsset<string>
            {
                [en] = "Slime",
                [ru] = "Слизь",
            },
            ["stone"] = new LocalizedAsset<string>
            {
                [en] = "Stone",
                [ru] = "Камень",
            }
        };
    }

    [Test]
    public void TestLocalization()
    {
        _table.AutoChangeLanguage();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_table["slime"].Value, Is.EqualTo("Слизь"));
            Assert.That(_table["stone"].Value, Is.EqualTo("Камень"));
        }

    }

    [Test]
    public void TestLocalizationSwitch()
    {
        using (Assert.EnterMultipleScope())
        {
            _table.AutoChangeLanguage();
            Assert.That(_table["slime"].Value, Is.EqualTo("Слизь"));
            Assert.That(_table["stone"].Value, Is.EqualTo("Камень"));
            _table.ChangeLanguage(CultureInfo.GetCultureInfo("en"));
            Assert.That(_table["slime"].Value, Is.EqualTo("Slime"));
            Assert.That(_table["stone"].Value, Is.EqualTo("Stone"));
        }
    }
}