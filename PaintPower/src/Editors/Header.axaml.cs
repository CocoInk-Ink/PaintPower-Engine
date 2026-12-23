/*
    PaintPower/src/Editors/Header.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Toolbox;

namespace PaintPower.Editors;

public partial class Header : TranslatableControl
{

    public static Header? header;
    public Header()
    {
        InitializeComponent();
        header = this;
    }

    // ------------------------------------------------------------
    // Version + Status
    // ------------------------------------------------------------
    public void SetVersion(string version)
    {
        //VersionInfoTextBlock.Text = version;
    }

    // ------------------------------------------------------------
    // Load menu definition from Editor
    // ------------------------------------------------------------
    public void LoadDefinition(HeaderDefinition def)
    {
        MenuHost.Items.Clear();

        foreach (var menu in def.Menus)
        {
            var menuItem = new MenuItem { Header = menu.Key };

            foreach (var item in menu.Value)
            {
                if (item.IsSeparator)
                {
                    menuItem.Items.Add(new Separator());
                    continue;
                }

                var sub = new MenuItem { Header = item.Label };

                if (item.Command != null)
                    sub.Click += (_, _) => item.Command();

                menuItem.Items.Add(sub);
            }

            MenuHost.Items.Add(menuItem);
        }
    }
}
