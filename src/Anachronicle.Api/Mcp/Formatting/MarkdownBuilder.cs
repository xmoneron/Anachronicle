using System.Text;

namespace Anachronicle.Api.Mcp.Formatting;

internal sealed class MarkdownBuilder(int initialCapacity = 256)
{
    private readonly StringBuilder _sb = new(Math.Clamp(initialCapacity, 16, 8_000));

    public MarkdownBuilder Heading(int level, string text)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 6);

        _sb.Append('#', level);
        _sb.Append(' ');
        _sb.Append(text);
        _sb.Append('\n');
        return this;
    }

    public MarkdownBuilder Section(string title) => BlankLine().Heading(2, title);

    public MarkdownBuilder Line(string text)
    {
        _sb.Append(text);
        _sb.Append('\n');
        return this;
    }

    public MarkdownBuilder Bullet(string text)
    {
        _sb.Append("- ");
        _sb.Append(text);
        _sb.Append('\n');
        return this;
    }

    public MarkdownBuilder Bullets<T>(IEnumerable<T> items, Func<T, string> selector)
    {
        foreach (var item in items)
        {
            Bullet(selector(item));
        }

        return this;
    }

    public MarkdownBuilder Checkbox(bool isChecked, string text)
    {
        _sb.Append(isChecked ? "- [x] " : "- [ ] ");
        _sb.Append(text);
        _sb.Append('\n');
        return this;
    }

    public MarkdownBuilder Checkboxes<T>(IEnumerable<T> items, Func<T, bool> isChecked, Func<T, string> selector)
    {
        foreach (var item in items)
        {
            Checkbox(isChecked(item), selector(item));
        }

        return this;
    }

    public MarkdownBuilder BlankLine()
    {
        _sb.Append('\n');
        return this;
    }

    public string Build()
    {
        while (_sb.Length > 0 && _sb[^1] == '\n')
        {
            _sb.Length--;
        }

        return _sb.ToString();
    }
}
