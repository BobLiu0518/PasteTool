namespace PasteTool.Services;

public class PatternGenerator
{
    private readonly string _pattern;
    private readonly List<int> _positions = [];
    private readonly List<char> _types = [];
    private int[] _values = [];
    private int _pasteCount;

    public int IncrementEvery { get; set; } = 1;

    public PatternGenerator(string pattern, string? startValue = null)
    {
        _pattern = pattern;
        ParsePattern();
        if (!string.IsNullOrEmpty(startValue))
            SetStartValue(startValue);
    }

    private void ParsePattern()
    {
        _positions.Clear();
        _types.Clear();

        for (int i = 0; i < _pattern.Length; i++)
        {
            if (_pattern[i] == '#' || _pattern[i] == '@')
            {
                _positions.Add(i);
                _types.Add(_pattern[i]);
            }
        }

        _values = new int[_positions.Count];
        _pasteCount = 0;
    }

    public void SetStartValue(string startValue)
    {
        if (startValue.Length != _pattern.Length)
            throw new ArgumentException("Start value length must match pattern length");

        for (int i = 0; i < _positions.Count; i++)
        {
            int pos = _positions[i];
            char c = startValue[pos];

            if (_types[i] == '#')
            {
                if (!char.IsDigit(c))
                    throw new ArgumentException($"Expected digit at position {pos}");
                _values[i] = c - '0';
            }
            else
            {
                if (!char.IsLetter(c))
                    throw new ArgumentException($"Expected letter at position {pos}");
                _values[i] = char.ToUpper(c) - 'A';
            }
        }
    }

    public string GetCurrentValue()
    {
        var result = _pattern.ToCharArray();

        for (int i = 0; i < _positions.Count; i++)
        {
            int pos = _positions[i];
            result[pos] = _types[i] == '#'
                ? (char)('0' + _values[i])
                : (char)('A' + _values[i]);
        }

        return new string(result);
    }

    public string GetNextValue()
    {
        string current = GetCurrentValue();
        _pasteCount++;

        if (_pasteCount >= IncrementEvery)
        {
            _pasteCount = 0;
            Increment();
        }

        return current;
    }

    private void Increment()
    {
        for (int i = _positions.Count - 1; i >= 0; i--)
        {
            int max = _types[i] == '#' ? 10 : 26;
            _values[i]++;

            if (_values[i] < max)
                return;

            _values[i] = 0;
        }
    }

    public void Reset()
    {
        _values = new int[_positions.Count];
        _pasteCount = 0;
    }

    public static bool ValidatePattern(string pattern)
    {
        return !string.IsNullOrEmpty(pattern) &&
               (pattern.Contains('#') || pattern.Contains('@'));
    }

    public static bool ValidateStartValue(string pattern, string startValue)
    {
        if (pattern.Length != startValue.Length)
            return false;

        for (int i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] == '#' && !char.IsDigit(startValue[i]))
                return false;
            if (pattern[i] == '@' && !char.IsUpper(startValue[i]))
                return false;
            if (pattern[i] != '#' && pattern[i] != '@' && pattern[i] != startValue[i])
                return false;
        }

        return true;
    }
}
