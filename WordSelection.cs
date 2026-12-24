using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace RescueDesk;

/// <summary>
/// Double-clicking a word in any text box selects the whole word, underscores included: double-clicking "site" in
/// <c>wp_site</c> selects <c>wp_site</c> (WPF stops at the underscore). Double-clicking anything else (spaces,
/// punctuation) keeps the normal behaviour.
/// </summary>
public static class WordSelection
{
    public static void Register() =>
        EventManager.RegisterClassHandler(typeof(TextBox), UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(OnMouseDown));

    private static void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount != 2 || sender is not TextBox box)
            return;
        var index = box.GetCharacterIndexFromPoint(e.GetPosition(box), snapToText: true);
        if (WordAt(box.Text, index) is not { } word)
            return;
        box.Focus();
        box.Select(word.Start, word.Length);
        e.Handled = true;
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';

    /// <summary>The start and length of the word at <paramref name="index"/>, or null when there is no word there.
    /// A position just after a word (a click on the right half of its last character) counts as inside it.</summary>
    public static (int Start, int Length)? WordAt(string text, int index)
    {
        if (index < 0 || index > text.Length)
            return null;
        if (index == text.Length || !IsWordChar(text[index]))
        {
            if (index > 0 && IsWordChar(text[index - 1]))
                index--;
            else
                return null;
        }

        var start = index;
        while (start > 0 && IsWordChar(text[start - 1]))
            start--;
        var end = index;
        while (end < text.Length && IsWordChar(text[end]))
            end++;
        return (start, end - start);
    }
}
