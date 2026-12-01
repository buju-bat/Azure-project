using TodoApp.Domain;

namespace TodoApp.Tests;

public class TodoTitleTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_blank_titles(string? title)
    {
        var error = Assert.Throws<ArgumentException>(() => TodoTitle.Normalize(title));
        Assert.StartsWith("Title is required.", error.Message);
    }

    [Fact]
    public void Trims_a_valid_title()
    {
        Assert.Equal("buy milk", TodoTitle.Normalize("  buy milk  "));
    }

    [Fact]
    public void Accepts_200_characters()
    {
        var title = new string('a', 200);
        Assert.Equal(title, TodoTitle.Normalize(title));
    }

    [Fact]
    public void Rejects_201_characters()
    {
        var error = Assert.Throws<ArgumentException>(() => TodoTitle.Normalize(new string('a', 201)));
        Assert.StartsWith("Title must be 200 characters or fewer.", error.Message);
    }
}
