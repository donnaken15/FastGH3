using System.Windows.Forms;

public partial class unkpass : Form
{
	public string inp {
		get { return text.Text; }
	}
	public unkpass() { InitializeComponent(); hint.Text = Launcher.T[224]; text.Focus(); ActiveControl = text; }
	public unkpass(string p) : this() { text.Text = p; }

	private void enter(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
		if (e.KeyCode != Keys.Enter)
			return;
		e.Handled = e.SuppressKeyPress = true;
		DialogResult = DialogResult.OK;
		Close();
	}

	private void spt(object sender, System.EventArgs e)
	{
		text.UseSystemPasswordChar = !shp.Checked;
	}
	// SHOULD MERGE THIS AND unkname AS A GENERAL PURPOSE TEXT INPUT THING
}
