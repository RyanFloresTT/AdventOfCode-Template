using AdventOfCode.DayTemplate;

namespace AdventUnitTests;

public class Tests
{
    [Test]
    public async Task Day1_Part1()
    {
        var res = await DayTemplate.PartOne("part_one_example.txt");
        Assert.That(res, Is.EqualTo(142));
    }

}