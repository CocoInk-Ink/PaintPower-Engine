/*
    PaintPower-VM/VmPanel/VmPanel.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using Toolbox;
using Toolbox.Accessibility.Translation;
using Toolbox.Logging;

namespace PaintPower_VM.VMPanel;

public partial class VmPanel : TranslatableControl
{

    public VmPanel()
    {
        InitializeComponent();
    }

    public override void TranslateGUI()
    {
        Translator.LanguageChanged += () => { 
            if (VMPanelText != null) VMPanelText.Text = Translator.Map("VM Panel");
        };
    }
}