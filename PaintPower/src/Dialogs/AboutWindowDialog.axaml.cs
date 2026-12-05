using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PaintPower.Dialogs;

public partial class AboutWindowDialog : Window
{
	public AboutWindowDialog()
	{
		InitializeComponent();
	}

	private void OnOk(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}