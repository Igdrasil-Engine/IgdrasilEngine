using System.Collections.Generic;

namespace UI.SyntaxBox
{
    public interface ISyntaxRule
    {
        int RuleId { get; set; }
        DriverOperation Op { get; set; }
        IEnumerable<FormatInstruction> Match(string Text);
    }
}