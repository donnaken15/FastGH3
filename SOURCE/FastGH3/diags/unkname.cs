using System;
using System.Windows.Forms;

public partial class unkname : Form
{
	public string inp
	{
		get
		{
			return text.Text;
		}
	}
	public unkname()
	{
		InitializeComponent();
		this.hint.Text = Launcher.T[97];
	}

	private void enter(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.Enter)
			return;
		e.Handled = e.SuppressKeyPress = true;
		DialogResult = DialogResult.OK;
		Close();
	}
}
