using System.IO;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using UI.SyntaxBox;
using TabControl = IgdrasilEditorLite.Models.TabControl;

namespace IgdrasilEditorLite.Views.Elements
{
    public partial class CodeEditor : TabControl
    {
        public static ICommand CommentCommand = new RoutedCommand();
        public static ICommand UncommentCommand = new RoutedCommand();
        const string LINE_COMMENT = "//";
        
        public CodeEditor(string path, ContentControl root) : base(path, root)
        {
            InitializeComponent();
            CodeTextBox.Text = File.ReadAllText(path);
        }

        private static int FindLineStart(TextLine Line)
        {
            for (int i = 0; i < Line.Text.Length; i++)
            {
                if (!char.IsWhiteSpace(Line.Text[i]))
                    return i;
                
            }
            if (Line.Text.EndsWith(Environment.NewLine))
                return Line.Text.Length - Environment.NewLine.Length;
            return Line.Text.Length;
        }
        
        private void OnCommentCommand(object sender, ExecutedRoutedEventArgs e)
        {
             int 
                 selStart = CodeTextBox.SelectionStart,
                selLength = CodeTextBox.SelectionLength,
                selEnd = selStart + selLength,
                firstLine = CodeTextBox.GetLineIndexFromCharacterIndex(selStart),
                lastLine = selLength > 0
                    ? CodeTextBox.GetLineIndexFromCharacterIndex(selStart + selLength - 1)
                    : firstLine;

            // Gets the currently selected lines
            var affectedLines = CodeTextBox.Text.GetLines(firstLine, lastLine, out int totalLines).ToList();

            // These are the offset of the selection start/end from the END
            // of the first/last affected lines. They are used to reset the
            // selection after the operation.
            int selStartOffset = affectedLines[0].EndIndex - selStart;
            int selEndOffset = affectedLines[affectedLines.Count - 1].EndIndex - selEnd;

            // Find the smallest line start among the affected lines.
            // This is where we'll throw in the line comments.
            int insPos = affectedLines
                .Select(FindLineStart)
                .Min();

            // Increase indent for the affected block.
            var indentedBlock = String.Join("", affectedLines
                .Select((line) => line.Text.Substring(0, insPos) 
                    + LINE_COMMENT 
                    + line.Text.Substring(insPos))
                .ToArray());

            // Update the text
            var sb = new StringBuilder();
            sb.Append(CodeTextBox.Text.Substring(0, affectedLines[0].StartIndex));
            sb.Append(indentedBlock);
            sb.Append(CodeTextBox.Text.Substring(affectedLines[affectedLines.Count - 1].StartIndex + affectedLines[affectedLines.Count - 1].Text.Length));
            CodeTextBox.Text = sb.ToString();

            // Reset the selection and caret
            var firstAffected = CodeTextBox.Text.GetLines(firstLine, firstLine, out totalLines).Single();
            var lastAffected = CodeTextBox.Text.GetLines(lastLine, lastLine, out totalLines).Single();
            selStart = firstAffected.EndIndex - selStartOffset;
            selEnd = lastAffected.EndIndex - selEndOffset;
            selLength = selEnd - selStart;
            CodeTextBox.Select(selStart, selLength);
        }

        private void OnUncommentCommand(object sender, ExecutedRoutedEventArgs e)
        {
             int
                selStart = CodeTextBox.SelectionStart,
                selLength = CodeTextBox.SelectionLength,
                selEnd = selStart + selLength,
                firstLine = CodeTextBox.GetLineIndexFromCharacterIndex(selStart),
                lastLine = selLength > 0
                    ? CodeTextBox.GetLineIndexFromCharacterIndex(selStart + selLength - 1)
                    : firstLine;

            var affectedLines = CodeTextBox.Text.GetLines(firstLine, lastLine, out int totalLines).ToList();

            // These are the offset of the selection start/end from the END
            // of the first/last affected lines. They are used to reset the
            // selection after the operation.
            int selStartOffset = affectedLines[0].EndIndex - selStart;
            int selEndOffset = affectedLines[affectedLines.Count - 1].EndIndex - selEnd;

            // Remove any comment prefix for the affected block.
            var unindentedBlock = String.Join("", affectedLines
                .Select((line) =>
                {
                    int start = FindLineStart(line);
                    if (line.Text.Substring(start).StartsWith(LINE_COMMENT))
                    {
                        return (line.Text.Substring(0, start)
                            + line.Text.Substring(start + LINE_COMMENT.Length));
                    }
                    return (line.Text);
                })
                .ToArray());

            // Update the text
            var sb = new StringBuilder();
            sb.Append(CodeTextBox.Text.Substring(0, affectedLines[0].StartIndex));
            sb.Append(unindentedBlock);
            sb.Append(CodeTextBox.Text.Substring(affectedLines[affectedLines.Count - 1].StartIndex + affectedLines[affectedLines.Count - 1].Text.Length));
            CodeTextBox.Text = sb.ToString();

            // Reset the selection and caret
            var firstAffected = CodeTextBox.Text.GetLines(firstLine, firstLine, out totalLines).Single();
            var lastAffected = CodeTextBox.Text.GetLines(lastLine, lastLine, out totalLines).Single();
            selStart = Math.Max(firstAffected.StartIndex, firstAffected.EndIndex - selStartOffset);
            selEnd = Math.Max(
                lastAffected.StartIndex,
                lastAffected.EndIndex - selEndOffset);
            selLength = selEnd - selStart;
            CodeTextBox.Select(selStart, selLength);
        }
    }
}
